using System.Net;
using System.Net.Sockets;

namespace Pinga.Core;

public sealed class Target
{
    private readonly object _sync = new();
    private readonly PingSample[] _buffer;
    private int _head;   // next write index
    private int _count;  // number of valid samples currently stored
    private long _sequenceCounter;

    private long _totalPingTime;
    private long _totalPings;
    private long _successfulPings;
    private long _minPing = long.MaxValue;
    private long _maxPing = long.MinValue;
    private PingSample? _lastCompleted;

    // Prevents piling up unbounded concurrent pings to a dead/slow host
    private int _inFlight;

    public int Id { get; }
    public string Name { get; set; }
    public string Hostname { get; set; }
    public IPAddress? IP { get; set; }
    public string Colour { get; set; }
    public int IntervalMs { get; set; }
    public bool Resolved { get; private set; }
    public int Capacity => _buffer.Length;

    public Target(int id, string name, string hostname, string colour, int intervalMs = 500, int historyCapacity = 400)
    {
        Id = id;
        Name = name;
        Hostname = hostname.Trim();
        Colour = NormalizeHexColour(colour);
        IntervalMs = Math.Clamp(intervalMs, 50, 60_000);
        _buffer = new PingSample[Math.Max(10, historyCapacity)];
    }

    public static string NormalizeHexColour(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return "00BCF2";
        }

        var cleaned = hex.Trim().TrimStart('#').ToUpperInvariant();
        if (cleaned.Length == 6 && cleaned.All(Uri.IsHexDigit))
        {
            return cleaned;
        }

        return "00BCF2";
    }

    internal bool TryBeginPing(int maxInFlight = 8)
    {
        while (true)
        {
            int current = Volatile.Read(ref _inFlight);
            if (current >= maxInFlight)
            {
                return false;
            }
            if (Interlocked.CompareExchange(ref _inFlight, current + 1, current) == current)
            {
                return true;
            }
        }
    }

    internal void EndPing() => Interlocked.Decrement(ref _inFlight);

    public long AddPending(long roundIndex, DateTime timestampUtc)
    {
        long seq = Interlocked.Increment(ref _sequenceCounter);
        var sample = new PingSample(seq, roundIndex, timestampUtc, PingStatus.Pending, -1);

        lock (_sync)
        {
            _buffer[_head] = sample;
            _head = (_head + 1) % _buffer.Length;
            if (_count < _buffer.Length)
            {
                _count++;
            }
        }

        return seq;
    }

    public void CompletePing(long sequenceId, PingStatus status, long roundtripMs)
    {
        lock (_sync)
        {
            _totalPings++;
            if (status == PingStatus.Success && roundtripMs >= 0)
            {
                _successfulPings++;
                _totalPingTime += roundtripMs;
                if (roundtripMs < _minPing) _minPing = roundtripMs;
                if (roundtripMs > _maxPing) _maxPing = roundtripMs;
            }

            // Walk backward from the most recent entry (usually index 0 or 1)
            for (int offset = 1; offset <= _count; offset++)
            {
                int idx = (_head - offset + _buffer.Length) % _buffer.Length;
                if (_buffer[idx].SequenceId == sequenceId)
                {
                    var updated = _buffer[idx] with { Status = status, RoundtripMs = roundtripMs };
                    _buffer[idx] = updated;
                    _lastCompleted = updated;
                    break;
                }
            }
        }
    }

    public void ResetHistory()
    {
        lock (_sync)
        {
            Array.Clear(_buffer);
            _head = 0;
            _count = 0;
            _totalPingTime = 0;
            _totalPings = 0;
            _successfulPings = 0;
            _minPing = long.MaxValue;
            _maxPing = long.MinValue;
            _lastCompleted = null;
        }
    }

    /// <summary>
    /// Returns a chronological snapshot of stored ping samples (oldest to newest).
    /// </summary>
    public PingSample[] GetSamplesSnapshot()
    {
        lock (_sync)
        {
            if (_count == 0)
            {
                return Array.Empty<PingSample>();
            }

            var result = new PingSample[_count];
            int start = (_head - _count + _buffer.Length) % _buffer.Length;
            for (int i = 0; i < _count; i++)
            {
                result[i] = _buffer[(start + i) % _buffer.Length];
            }
            return result;
        }
    }

    public TargetStats GetStats(int rollingWindow = 50)
    {
        lock (_sync)
        {
            long rollingSum = 0;
            int rollingCount = 0;

            int inspectCount = Math.Min(_count, rollingWindow);
            for (int offset = 1; offset <= inspectCount; offset++)
            {
                int idx = (_head - offset + _buffer.Length) % _buffer.Length;
                var s = _buffer[idx];
                if (s.IsSuccess)
                {
                    rollingSum += s.RoundtripMs;
                    rollingCount++;
                }
            }

            double rollingAvg = rollingCount > 0 ? (double)rollingSum / rollingCount : -1;
            double allTimeAvg = _successfulPings > 0 ? (double)_totalPingTime / _successfulPings : -1;
            double successRate = _totalPings > 0 ? (double)_successfulPings / _totalPings * 100.0 : 0.0;

            return new TargetStats(
                TotalPings: _totalPings,
                SuccessfulPings: _successfulPings,
                SuccessRate: successRate,
                RollingAverageMs: rollingAvg,
                AllTimeAverageMs: allTimeAvg,
                MinPingMs: _successfulPings > 0 ? _minPing : -1,
                MaxPingMs: _successfulPings > 0 ? _maxPing : -1,
                LastSample: _lastCompleted
            );
        }
    }

    public async Task<bool> ResolveAsync(CancellationToken cancellationToken = default)
    {
        string host = Hostname.Trim();
        if (string.IsNullOrEmpty(host))
        {
            IP = null;
            Resolved = false;
            return false;
        }

        // If it's already a literal IP address, don't run reverse DNS on it
        if (IPAddress.TryParse(host, out var parsedIp))
        {
            IP = parsedIp;
            Resolved = true;
            return true;
        }

        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
            if (addresses.Length > 0)
            {
                // Prefer IPv4 if present, otherwise first available (e.g. IPv6-only host)
                IP = addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                     ?? addresses[0];
                Resolved = true;
                return true;
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            // DNS failed; leave unresolved so it can be retried later
        }

        IP = null;
        Resolved = false;
        return false;
    }
}

