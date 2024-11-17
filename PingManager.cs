using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Pinga
{
    public class PingManager
    {
        private readonly ConcurrentBag<Target> targets;

        private readonly CancellationTokenSource cts;

        private bool isRunning;
        private readonly object lockObj = new();

        private const int PingIntervalMs = 50;


        public PingManager()
        {
            targets = new ConcurrentBag<Target>();
            cts = new CancellationTokenSource();
            isRunning = false;
        }

        public void AddTarget(Target t)
        {
            ArgumentNullException.ThrowIfNull(t);

            lock (lockObj)
            {
                targets.Add(t);
                for (int i = 0; i < 50; i++)
                {
                    t.AddPlaceholderPing(DateTime.Now);
                }
            }
            Console.WriteLine($"Host {t.Hostname} added.");
        }

        public void RemoveTarget(Target t)
        {
            if (t == null) throw new ArgumentNullException(nameof(t));

            lock (lockObj)
            {
                var newHostList = targets.ToList();
                newHostList.Remove(t);
                targets.Clear();

                foreach (var h in newHostList)
                {
                    targets.Add(h);
                }
            }
            Console.WriteLine($"Host {t.Hostname} removed.");
        }

        public IEnumerable<Target> GetTargets()
        {
            Console.WriteLine($"Number of Targets: {targets.Count}.");
            return targets.ToList();
        }

        public async Task StartAsync()
        {
            isRunning = true;

            Console.WriteLine("Ping Manager started.");


            while (!cts.Token.IsCancellationRequested)
            {

                var timestamp = DateTime.UtcNow;
                var tasks = new List<Task>();

                // Send placeholder pings for all hosts to align time intervals
                foreach (var t in targets)
                {
                    t.AddPlaceholderPing(timestamp);
                    tasks.Add(PingHostAsync(t, timestamp));
                }

                //Console.WriteLine($"Sent pings for all hosts at {timestamp}");

                //await Task.WhenAll(tasks);
                //await Task.WhenAny(tasks);
                await Task.Delay(PingIntervalMs); // Synchronize to send pings every PingIntervalMs
            }
        }

        public void Stop()
        {
            isRunning = false;
            cts.Cancel();
            Console.WriteLine("Ping Manager stopped.");
        }

        public bool IsRunning()
        {
            return isRunning;
        }

        private async Task PingHostAsync(Target t, DateTime timestamp)
        {
            var pingResult = await PingUtility.PingAsync(t.Hostname);
            t.UpdatePingResult(timestamp, pingResult);
            //Console.WriteLine($"Ping result for {host.HostName}: {pingResult}ms");
        }
    }
}