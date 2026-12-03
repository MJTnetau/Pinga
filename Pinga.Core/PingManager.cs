namespace Pinga.Core;

public sealed class PingManager : IDisposable
{
    private readonly object _targetsLock = new();
    private readonly List<Target> _targets = new();
    private int _nextId;

    private CancellationTokenSource? _cts;
    private Task? _runTask;
    private long _roundIndex;
    private bool _disposed;

    public const int TickResolutionMs = 50;

    public int PingTimeoutMs { get; set; } = 1000;
    public int MaxInFlightPerTarget { get; set; } = 8;
    public long CurrentRound => Interlocked.Read(ref _roundIndex);
    public bool IsRunning => _runTask is { IsCompleted: false };

    /// <summary>
    /// Raised whenever a round ticks or new ping data is recorded.
    /// Subscribers on UI threads should marshal via BeginInvoke/Invoke.
    /// </summary>
    public event Action? DataUpdated;

    public int AllocateId() => Interlocked.Increment(ref _nextId);

    public Target AddTarget(string name, string hostname, string colour, int intervalMs = 500, int historyCapacity = 400)
    {
        var target = new Target(AllocateId(), name, hostname, colour, intervalMs, historyCapacity);
        AddTarget(target);
        return target;
    }

    public void AddTarget(Target target)
    {
        ArgumentNullException.ThrowIfNull(target);

        lock (_targetsLock)
        {
            // Keep _nextId ahead of any manually supplied IDs
            if (target.Id > _nextId)
            {
                _nextId = target.Id;
            }
            _targets.Add(target);
        }

        // Resolve asynchronously without blocking or changing list order
        var token = _cts?.Token ?? CancellationToken.None;
        _ = Task.Run(async () =>
        {
            try
            {
                await target.ResolveAsync(token).ConfigureAwait(false);
                DataUpdated?.Invoke();
            }
            catch (OperationCanceledException)
            {
                // Shutting down
            }
        }, token);
    }

    public bool RemoveTargetById(int id)
    {
        lock (_targetsLock)
        {
            int idx = _targets.FindIndex(t => t.Id == id);
            if (idx >= 0)
            {
                _targets.RemoveAt(idx);
                DataUpdated?.Invoke();
                return true;
            }
            return false;
        }
    }

    public Target? GetTargetById(int id)
    {
        lock (_targetsLock)
        {
            return _targets.Find(t => t.Id == id);
        }
    }

    public bool UpdateTarget(int id, string? name = null, string? hostname = null, string? colour = null, int? intervalMs = null)
    {
        Target? target;
        bool hostnameChanged = false;

        lock (_targetsLock)
        {
            target = _targets.Find(t => t.Id == id);
            if (target is null)
            {
                return false;
            }

            if (name is not null)
            {
                target.Name = name;
            }

            if (colour is not null)
            {
                target.Colour = Target.NormalizeHexColour(colour);
            }

            if (intervalMs.HasValue)
            {
                target.IntervalMs = Math.Clamp(intervalMs.Value, TickResolutionMs, 60_000);
            }

            if (hostname is not null && !string.Equals(target.Hostname, hostname.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                target.Hostname = hostname.Trim();
                target.ResetHistory();
                hostnameChanged = true;
            }
        }

        if (hostnameChanged)
        {
            var token = _cts?.Token ?? CancellationToken.None;
            _ = Task.Run(async () =>
            {
                try
                {
                    await target.ResolveAsync(token).ConfigureAwait(false);
                    DataUpdated?.Invoke();
                }
                catch (OperationCanceledException)
                {
                }
            }, token);
        }
        else
        {
            DataUpdated?.Invoke();
        }

        return true;
    }

    public IReadOnlyList<Target> GetTargets()
    {
        lock (_targetsLock)
        {
            return _targets.ToArray();
        }
    }

    public void Start()
    {
        if (IsRunning)
        {
            return;
        }

        _cts = new CancellationTokenSource();
        _runTask = RunLoopAsync(_cts.Token);
    }

    public async Task StopAsync()
    {
        var cts = _cts;
        var runTask = _runTask;
        if (cts is null)
        {
            return;
        }

        await cts.CancelAsync().ConfigureAwait(false);

        if (runTask is not null)
        {
            try
            {
                await runTask.ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
        }

        cts.Dispose();
        _cts = null;
        _runTask = null;
    }

    private async Task RunLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(TickResolutionMs));

        // Fire first round immediately instead of waiting one tick
        DispatchRound(ct);

        while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
        {
            DispatchRound(ct);
        }
    }

    private void DispatchRound(CancellationToken ct)
    {
        long round = Interlocked.Increment(ref _roundIndex);
        var snapshot = GetTargets();
        var roundTimestamp = DateTime.UtcNow;

        foreach (var target in snapshot)
        {
            int ticksBetweenPings = Math.Max(1, (int)Math.Round((double)target.IntervalMs / TickResolutionMs));
            if ((round - 1) % ticksBetweenPings != 0)
            {
                continue;
            }

            // Allow overlapping pings in flight (capped) so all hosts stay time-aligned even when RTT > interval
            if (!target.TryBeginPing(MaxInFlightPerTarget))
            {
                continue;
            }

            // Immediately reserve a slot for this exact ping so out-of-order/late replies fill their own space
            long seq = target.AddPending(round, roundTimestamp);
            _ = PingTargetAsync(target, seq, ct);
        }

        // Advance the UI clock smoothly every tick
        DataUpdated?.Invoke();
    }

    private async Task PingTargetAsync(Target target, long seq, CancellationToken ct)
    {
        try
        {
            if (!target.Resolved)
            {
                bool resolved = await target.ResolveAsync(ct).ConfigureAwait(false);
                if (!resolved)
                {
                    target.CompletePing(seq, PingStatus.Unreachable, -1);
                    DataUpdated?.Invoke();
                    return;
                }
            }

            string hostToPing = target.IP?.ToString() ?? target.Hostname;
            var (status, rtt) = await PingUtility.PingAsync(hostToPing, PingTimeoutMs, ct).ConfigureAwait(false);
            target.CompletePing(seq, status, rtt);
            DataUpdated?.Invoke();
        }
        catch (OperationCanceledException)
        {
            // Shutdown in progress
        }
        finally
        {
            target.EndPing();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }
}

