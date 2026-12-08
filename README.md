# ProcessMonitor

A .NET 10 console application that polls for processes by name and terminates those older than a specified lifetime. It matches **every** process with that name that the current user can access; use a unique test process name when experimenting.

## Quickstart

Install the .NET 10 SDK, then from the repository root:

```sh
dotnet restore ProcessMonitor.sln
dotnet test ProcessMonitor.sln
dotnet run --project ProcessMonitorSrc -- --processName example --maxLifetime 1 --monitoringFrequency 0.5
```

Both times are in minutes. The maximum lifetime can be zero; the polling interval must be positive (at least one millisecond). Press Ctrl+C to stop. A process can exit between inspection and termination; the monitor handles that race and continues polling. Permission errors are logged. Polling is approximate, not a hard deadline.

The automated termination test starts its own uniquely named child process on Unix. No existing application is used as a test target.
