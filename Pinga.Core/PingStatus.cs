namespace Pinga.Core;

public enum PingStatus
{
    Pending,
    Success,
    TimedOut,
    Unreachable,
    Error
}

public readonly record struct PingSample(
    long SequenceId,
    long RoundIndex,
    DateTime TimestampUtc,
    PingStatus Status,
    long RoundtripMs
)
{
    public bool IsSuccess => Status == PingStatus.Success && RoundtripMs >= 0;
}

public readonly record struct TargetStats(
    long TotalPings,
    long SuccessfulPings,
    double SuccessRate,
    double RollingAverageMs,
    double AllTimeAverageMs,
    long MinPingMs,
    long MaxPingMs,
    PingSample? LastSample
);

