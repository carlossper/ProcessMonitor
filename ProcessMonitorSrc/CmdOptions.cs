using CommandLine;

namespace ProcessMonitor;

public class CmdOptions
{
    [Option("processName", Required = true, HelpText = "Name of the process to monitor.")]
    public string ProcessName { get; set; } = string.Empty;

    [Option("maxLifetime", Required = true, HelpText = "Maximum lifetime in minutes (zero is allowed).")]
    public double MaxLifetime { get; set; }

    [Option("monitoringFrequency", Required = true, HelpText = "Polling interval in minutes (greater than zero).")]
    public double MonitoringFrequency { get; set; }

    public bool ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(ProcessName) || !double.IsFinite(MaxLifetime) || MaxLifetime < 0 ||
            !double.IsFinite(MonitoringFrequency) || MonitoringFrequency <= 0 ||
            MonitoringFrequency * 60000 > uint.MaxValue - 1 || MonitoringFrequency * 60000 < 1)
        {
            Console.Error.WriteLine("Provide a process name, a finite non-negative lifetime, and a polling interval between 1 ms and 4294967294 ms.");
            return false;
        }
        return true;
    }
}
