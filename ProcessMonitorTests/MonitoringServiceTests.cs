using System.Diagnostics;
using Moq;
using NLog;

namespace ProcessMonitor.Tests;

public class MonitoringServiceTests
{
    [Test]
    public async Task CancellationInterruptsPollingDelay()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        var task = new MonitoringService(Mock.Of<ILogger>()).MonitorProcessAsync(Guid.NewGuid().ToString(), 1, 1, cts.Token);
        Assert.That(await Task.WhenAny(task, Task.Delay(3000)), Is.SameAs(task));
        await task;
    }

    [Test]
    public async Task TerminatesOwnedChildAfterLifetime()
    {
        if (OperatingSystem.IsWindows()) Assert.Ignore("This test uses a private copy of the Unix sleep executable.");
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var executable = Path.Combine(dir, "pm" + Guid.NewGuid().ToString("N")[..8]);
        File.Copy("/bin/sleep", executable);
        try
        {
            using var child = Process.Start(executable, "30")!;
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var monitor = new MonitoringService(Mock.Of<ILogger>()).MonitorProcessAsync(Path.GetFileName(executable), 0, 0.001, cts.Token);
                await child.WaitForExitAsync(cts.Token);
                cts.Cancel();
                await monitor;
                Assert.That(child.ExitCode, Is.Not.EqualTo(0));
            }
            finally { if (!child.HasExited) { child.Kill(); await child.WaitForExitAsync(); } }
        }
        finally { Directory.Delete(dir, true); }
    }
}
