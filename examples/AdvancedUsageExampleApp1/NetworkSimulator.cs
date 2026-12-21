using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace AdvancedUsageExampleApp1;

public static class NetworkSimulator
{
    public static async Task SendAsync(double failureRate, CancellationToken cancellationToken)
    {
        // A failed request is simulated at random according to the failure rate, by connecting to a local port.
        if (Random.Shared.NextDouble() < failureRate)
        {
            using var tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(IPAddress.Loopback, 9, cancellationToken); // Port 9 (Discard), where nothing should be listening.
            return;
        }

        // A successful request is simulated with a random response time, mostly quick but sometimes slow.
        var responseTimeMs = Random.Shared.Next(8) > 0
            ? Random.Shared.Next(50, 900)
            : Random.Shared.Next(1000, 5000);

        await Task.Delay(responseTimeMs, cancellationToken);
    }
}
