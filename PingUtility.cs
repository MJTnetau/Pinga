using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace Pinga
{
    public static class PingUtility
    {
        public static async Task<long> PingAsync(string host)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(host, 1000);
                long returnValue;

                switch (reply.Status)
                {
                    case IPStatus.Success:
                        returnValue = reply.RoundtripTime;
                        break;

                    case IPStatus.TimedOut:
                        Console.WriteLine("Ping was not Successful for TIMED OUT (-8) reason : " + reply.Status);
                        returnValue = -8;
                        break;

                    case IPStatus.DestinationNetworkUnreachable:
                    case IPStatus.DestinationHostUnreachable:
                    case IPStatus.DestinationProhibited:
                    case IPStatus.DestinationPortUnreachable:
                    case IPStatus.BadDestination:
                    case IPStatus.DestinationUnreachable:
                    case IPStatus.NoResources:
                    case IPStatus.BadOption:
                    case IPStatus.HardwareError:
                    case IPStatus.PacketTooBig:
                    case IPStatus.BadRoute:
                    case IPStatus.TtlExpired:
                    case IPStatus.TtlReassemblyTimeExceeded:
                    case IPStatus.ParameterProblem:
                    case IPStatus.SourceQuench:
                    case IPStatus.TimeExceeded:
                    case IPStatus.BadHeader:
                    case IPStatus.UnrecognizedNextHeader:
                    case IPStatus.IcmpError:
                    case IPStatus.DestinationScopeMismatch:
                        Console.WriteLine("Ping was not Successful for DESTINATION (-7) reason : " + reply.Status);
                        returnValue = -7;
                        break;

                    case IPStatus.Unknown:
                        Console.WriteLine("Ping was not Successful for UNKNOWN (-6) reason : " + reply.Status);
                        returnValue = -6;
                        break;

                    default:
                        Console.WriteLine("Ping was not Successful for DEFAULT (-5) reason : " + reply.Status);
                        returnValue = -5;
                        break;
                }

                return returnValue;

            }
            catch (PingException pex)
            {
                Console.WriteLine("There was an Exception with the ping ( -4 ) for reason: " + pex.ToString());
                return -4;
            }
            catch (Exception ex)
            {
                Console.WriteLine("There was an Exception with the ping ( -3 ) for reason: " + ex.ToString());
                return -3;
            }

        }
    }
}