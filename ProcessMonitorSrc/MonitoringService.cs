using NLog;
using System.ComponentModel;
using System.Diagnostics;

namespace ProcessMonitor;

public class MonitoringService(ILogger logger)
{
    public async Task MonitorProcessAsync(string processName, double maxLifetimeInMinutes, double pollingFrequencyInMinutes, CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                foreach (var process in Process.GetProcessesByName(processName))
                {
                    using (process)
                    {
                        try
                        {
                            var id = process.Id;
                            if (!process.HasExited && (DateTime.Now - process.StartTime).TotalMinutes > maxLifetimeInMinutes)
                            {
                                process.Kill();
                                logger.Info($"PID: {id} was killed.");
                            }
                        }
                        catch (InvalidOperationException) { logger.Info("A process exited during inspection."); }
                        catch (Win32Exception e) { logger.Warn($"Could not inspect or terminate a process: {e.Message}"); }
                        catch (NotSupportedException e) { logger.Warn($"Could not inspect a process: {e.Message}"); }
                    }
                }
                await Task.Delay(TimeSpan.FromMinutes(pollingFrequencyInMinutes), cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.Info("Monitoring stopped.");
        }
    }
}
