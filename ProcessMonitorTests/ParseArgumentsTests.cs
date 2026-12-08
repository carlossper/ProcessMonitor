using CommandLine;

namespace ProcessMonitor.Tests;

public class ParseArgumentsTests
{
    [TestCase(-1, 1, false)]
    [TestCase(0, 0, false)]
    [TestCase(0, -1, false)]
    [TestCase(0, 0.01, true)]
    public void ValidatesIntervals(double lifetime, double interval, bool expected)
    {
        Assert.That(new CmdOptions { ProcessName = "test", MaxLifetime = lifetime, MonitoringFrequency = interval }.ValidateOptions(), Is.EqualTo(expected));
    }

    [Test]
    public void DocumentedFlagsParse()
    {
        CmdOptions? options = null;
        Parser.Default.ParseArguments<CmdOptions>(new[] { "--processName", "example", "--maxLifetime", "1", "--monitoringFrequency", "0.5" }).WithParsed(x => options = x);
        Assert.That(options?.ValidateOptions(), Is.True);
    }
}
