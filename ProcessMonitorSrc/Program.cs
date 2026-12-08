using CommandLine;
using NLog;

namespace ProcessMonitor;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        CmdOptions? options = null;
        Parser.Default.ParseArguments<CmdOptions>(args).WithParsed(value => options = value);
        if (options is null || !options.ValidateOptions()) return 1;

        using var cts = new CancellationTokenSource();
        ConsoleCancelEventHandler handler = (_, e) => { e.Cancel = true; cts.Cancel(); };
        Console.CancelKeyPress += handler;
        try
        {
            Console.WriteLine("Monitoring. Press Ctrl+C to stop.");
            await new MonitoringService(LogManager.GetCurrentClassLogger()).MonitorProcessAsync(
                options.ProcessName, options.MaxLifetime, options.MonitoringFrequency, cts.Token);
            return 0;
        }
        finally { Console.CancelKeyPress -= handler; }
    }
}
