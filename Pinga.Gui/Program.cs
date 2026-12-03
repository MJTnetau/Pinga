namespace Pinga.Gui;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        string? configPath = null;
        bool startCompact = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--config":
                case "-c":
                    if (i + 1 < args.Length) configPath = args[++i];
                    break;
                case "--compact":
                case "-m":
                    startCompact = true;
                    break;
            }
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(configPath, startCompact));
    }
}

