using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;

namespace Pinga
{
    public class Target
    {
        public int Id { get { return _id; } }
        public string Name { set { _name = value; } get { return _name; } }
        public string Hostname { set { _hostname = value; } get { return _hostname; } }
        public string Colour { set { _colour = value; } get { return _colour; } }

        private int _id;
        private string _name;
        private string _hostname;
        private string _colour;


        // data
        private readonly ConcurrentQueue<(DateTime Timestamp, long PingTime, long PingId)> pingResults;
        private long queueId = 1000;


        private long totalPingTime;
        private long totalPings;
        private long successfulPings;
        private long minPing = long.MaxValue;
        private long maxPing = long.MinValue;





        public Target(int id, string name, string hostname, string colour)
        {
            _id = id;
            _name = name;
            _hostname = hostname;
            _colour = colour;

            pingResults = new ConcurrentQueue<(DateTime Timestamp, long PingTime, long PingId)>();
        }


        // Add a placeholder ping (-1) at the start of each round
        public void AddPlaceholderPing(DateTime timestamp)
        {
            //Debug.WriteLine($"adding {timestamp:HH:mm:ss.fffff}");

            pingResults.Enqueue((timestamp, -10, getPingQueueId()));

            // Maintain a rolling queue of the latest 50 pings
            while (pingResults.Count > 50)
            {
                pingResults.TryDequeue(out _);
            }
        }

        // Update the ping result after the actual ping is returned
        public void UpdatePingResult(DateTime timestamp, long pingResult)
        {

            /*
            Debug.WriteLine("----------------");
            foreach (var res in pingResults) {
                Debug.WriteLine(res);
            }
            Debug.WriteLine("----------------");
            */

            if (pingResult >= 0)
            {
                UpdatePingStatistics(pingResult);
                successfulPings++;
            }

            totalPings++; // Increment total pings (regardless of success/failure)

            // Replace the placeholder ping (-1) with the actual result
            //var newPingResults = pingResults.Where(p => p.Timestamp != timestamp).ToList();
            //newPingResults.Add((timestamp, pingResult, -90));


            var newPingResults = pingResults
            .Where(p => p.Timestamp != timestamp)
            .Append((timestamp, pingResult, pingResults.FirstOrDefault(p => p.Timestamp == timestamp).PingId))
            .ToList();

            pingResults.Clear();

            foreach (var result in newPingResults)
            {
                pingResults.Enqueue(result);
            }

            //Console.WriteLine($"Ping result updated for {HostName}: {pingResult}ms at {timestamp}");
        }

        private void UpdatePingStatistics(long pingResult)
        {
            totalPingTime += pingResult;

            if (pingResult < minPing) minPing = pingResult;
            if (pingResult > maxPing) maxPing = pingResult;
        }

        public long MaxPing => maxPing;
        public long MinPing => minPing;

        public double GetRollingAverage()
        {
            var validPings = pingResults.Where(p => p.PingTime >= 0).Select(p => p.PingTime).ToList();
            return validPings.Count != 0 ? validPings.Average() : -1;
        }

        public double GetAllTimeAverage()
        {
            return totalPings > 0 ? (double)totalPingTime / totalPings : -1;
        }

        public (DateTime Timestamp, long PingTime, long PingId)[] GetPingResults()
        {
            return [.. pingResults.ToArray().OrderBy(result => result.Timestamp)];
            //return pingResults.ToArray();
        }


        public long TotalPings => totalPings;
        public long SuccessfulPings => successfulPings;

        public double GetSuccessRate()
        {
            return totalPings > 0 ? (double)successfulPings / totalPings * 100 : 0;
        }



        long getPingQueueId()
        {
            return Interlocked.Increment(ref queueId); //threadsafe version of id++
        }




    }
}