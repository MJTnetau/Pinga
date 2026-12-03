using System.Diagnostics;
using Pinga.Cli;
using Pinga.Core;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var hosts = new List<string>();
        string? configPath = null;
        int intervalMs = 100;
        int timeoutMs = 1000;
        int? maxCount = null;
        bool tableMode = false;
        bool launchGui = false;
        bool showHelp = false;

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            switch (arg)
            {
                case "-h":
                case "--help":
                case "/?":
                    showHelp = true;
                    break;
                case "--gui":
                case "-g":
                    launchGui = true;
                    break;
                case "--table":
                case "-T":
                    tableMode = true;
                    break;
                case "--config":
                case "-c":
                    if (i + 1 < args.Length) configPath = args[++i];
                    break;
                case "--interval":
                case "-i":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int parsedInterval))
                        intervalMs = Math.Clamp(parsedInterval, 25, 60_000);
                    break;
                case "--timeout":
                case "-t":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int parsedTimeout))
                        timeoutMs = Math.Clamp(parsedTimeout, 100, 30_000);
                    break;
                case "--count":
                case "-n":
                    if (i + 1 < args.Length && int.TryParse(args[++i], out int parsedCount) && parsedCount > 0)
                        maxCount = parsedCount;
                    break;
                default:
                    if (!arg.StartsWith('-'))
                    {
                        hosts.Add(arg);
                    }
                    break;
            }
        }

        if (showHelp)
        {
            PrintUsage();
            return 0;
        }

        if (launchGui)
        {
            return LaunchGui(configPath);
        }

        using var manager = new PingManager
        {
            PingTimeoutMs = timeoutMs
        };

        if (hosts.Count > 0)
        {
            for (int i = 0; i < hosts.Count; i++)
            {
                // Support optional host@ms syntax (e.g., 10.1.1.1@100 1.1.1.1@500)
                string raw = hosts[i];
                string host = raw;
                int targetInterval = intervalMs;
                int atIdx = raw.LastIndexOf('@');
                if (atIdx > 0 && int.TryParse(raw[(atIdx + 1)..], out int parsedMs) && parsedMs > 0)
                {
                    host = raw[..atIdx];
                    targetInterval = Math.Clamp(parsedMs, PingManager.TickResolutionMs, 60_000);
                }

                manager.AddTarget(host, host, ConfigStore.GetPaletteColour(i), targetInterval);
            }
        }
        else
        {
            var configured = ConfigStore.Load(configPath);
            if (configured.Count == 0)
            {
                configured = ConfigStore.GetDefaultTargets();
            }

            foreach (var cfg in configured)
            {
                manager.AddTarget(cfg.Name, cfg.Hostname, cfg.Colour, cfg.IntervalMs);
            }
        }

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        try
        {
            Console.Title = "Pinga";
        }
        catch
        {
            // Ignore when stdout is redirected
        }

        using var renderer = new TerminalRenderer();
        renderer.Begin();

        var startUtc = DateTime.UtcNow;
        manager.Start();

        int refreshMs = Math.Clamp(intervalMs / 2, 150, 500);
        using var uiTimer = new PeriodicTimer(TimeSpan.FromMilliseconds(refreshMs));

        try
        {
            do
            {
                var targets = manager.GetTargets();
                if (tableMode)
                {
                    renderer.RenderTableView(targets, intervalMs, startUtc);
                }
                else
                {
                    renderer.RenderSparklineView(targets, intervalMs, startUtc);
                }

                if (maxCount.HasValue && targets.Count > 0 &&
                    targets.All(t => t.GetStats().TotalPings >= maxCount.Value))
                {
                    break;
                }
            }
            while (await uiTimer.WaitForNextTickAsync(cts.Token));
        }
        catch (OperationCanceledException)
        {
            // Clean Ctrl+C exit
        }

        await manager.StopAsync();
        return 0;
    }

    private static int LaunchGui(string? configPath)
    {
        string baseDir = AppContext.BaseDirectory;
        string[] candidates =
        [
            Path.Combine(baseDir, "PingaWin.exe"),
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Pinga.Gui", "bin", "Debug", "net8.0-windows", "PingaWin.exe")),
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Pinga.Gui", "bin", "Release", "net8.0-windows", "PingaWin.exe")),
        ];

        string? exePath = candidates.FirstOrDefault(File.Exists);
        if (exePath is null)
        {
            Console.Error.WriteLine("Could not find PingaWin.exe. Build or publish Pinga.Gui alongside pinga.exe.");
            return 1;
        }

        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            UseShellExecute = true
        };

        if (!string.IsNullOrWhiteSpace(configPath))
        {
            psi.ArgumentList.Add("--config");
            psi.ArgumentList.Add(configPath);
        }

        Process.Start(psi);
        return 0;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("""
            Pinga — Discrete network latency monitor

            Usage:
              pinga [hosts...] [options]

            Examples:
              pinga                                Ping hosts from config.txt (or default targets incl. 10.1.1.1)
              pinga 10.1.1.1@100 1.1.1.1@500       Router every 100ms, Cloudflare every 500ms, aligned
              pinga 1.1.1.1 -i 250 --table         PingaGPT9-style numeric table view at 250ms interval
              pinga --gui                          Launch the discrete desktop graph window

            Options:
              -i, --interval <ms>   Default ping interval for CLI hosts in ms (default: 100, min: 50)
              -t, --timeout <ms>    Ping timeout in milliseconds (default: 1000)
              -n, --count <N>       Stop after N pings per target
              -c, --config <path>   Path to config.txt (Name,Hostname,HexColour[,IntervalMs])
              -T, --table           Show PingaGPT9-style detailed summary + 5x10 ping grid
              -g, --gui             Launch PingaWin.exe detached
              -h, --help            Show this help message
            """);
    }
}

