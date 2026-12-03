using System.Net.NetworkInformation;

namespace Pinga.Core;

public static class PingUtility
{
    public static async Task<(PingStatus Status, long RoundtripMs)> PingAsync(
        string host,
        int timeoutMs = 1000,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(host))
        {
            return (PingStatus.Error, -1);
        }

        using var ping = new Ping();
        try
        {
            var reply = await ping.SendPingAsync(
                host,
                TimeSpan.FromMilliseconds(timeoutMs),
                cancellationToken: cancellationToken).ConfigureAwait(false);

            return reply.Status switch
            {
                IPStatus.Success => (PingStatus.Success, reply.RoundtripTime),
                IPStatus.TimedOut => (PingStatus.TimedOut, -1),
                IPStatus.DestinationNetworkUnreachable
                    or IPStatus.DestinationHostUnreachable
                    or IPStatus.DestinationProhibited
                    or IPStatus.DestinationPortUnreachable
                    or IPStatus.BadDestination
                    or IPStatus.DestinationUnreachable
                    or IPStatus.BadRoute
                    or IPStatus.TtlExpired
                    or IPStatus.TimeExceeded => (PingStatus.Unreachable, -1),
                _ => (PingStatus.Error, -1)
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (PingException)
        {
            return (PingStatus.Error, -1);
        }
        catch (Exception)
        {
            return (PingStatus.Error, -1);
        }
    }
}

