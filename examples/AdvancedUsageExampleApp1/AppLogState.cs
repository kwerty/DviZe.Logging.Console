using System;

namespace AdvancedUsageExampleApp1;

/// <summary>
/// Every log entry from this app carries a state derived from this.
/// </summary>
public abstract record AppLogState
{
    /// <summary>
    /// Logged when the app starts watching its endpoints.
    /// </summary>
    public record Started(int EndpointCount) : AppLogState;
}

/// <summary>
/// Every EndpointMonitor log entry carries this, or a state derived from it.
/// </summary>
public record EndpointLogState(Uri Url) : AppLogState
{
    /// <summary>
    /// Logged when the endpoint is back up, after being down.
    /// </summary>
    public record Recovered(Uri Url, TimeSpan Downtime) : EndpointLogState(Url);
}

/// <summary>
/// Every EndpointMonitor log entry about a ping carries this, or a state derived from it.
/// </summary>
public record EndpointPingLogState(Uri Url, int PingAttempt, Guid RequestId) : EndpointLogState(Url)
{
    /// <summary>
    /// Logged when a response is received.
    /// </summary>
    public record ResponseReceived(Uri Url, int PingAttempt, Guid RequestId, int ResponseTimeMs, bool IsSlow)
        : EndpointPingLogState(Url, PingAttempt, RequestId);

    /// <summary>
    /// Logged when a ping fails.
    /// </summary>
    public record Failed(Uri Url, int PingAttempt, Guid RequestId) : EndpointPingLogState(Url, PingAttempt, RequestId);
}
