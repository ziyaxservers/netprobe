using System.Net.Sockets;
using System.Text;

namespace NetProbe;

public record PortResult(int Port, string Service, string Banner);

public record HostResult(string Host, string Ip, List<PortResult> Open, double Seconds);

/// <summary>Async TCP connect scanner with optional banner grabbing.</summary>
public class Scanner
{
    private readonly int _timeoutMs;
    private readonly int _concurrency;
    private readonly bool _grabBanner;

    public Scanner(int timeoutMs, int concurrency, bool grabBanner)
    {
        _timeoutMs = timeoutMs;
        _concurrency = concurrency;
        _grabBanner = grabBanner;
    }

    public async Task<HostResult> ScanAsync(string host, IReadOnlyList<int> ports, Action<PortResult>? onOpen = null)
    {
        var start = DateTime.UtcNow;
        string ip;
        try
        {
            var addrs = await System.Net.Dns.GetHostAddressesAsync(host);
            ip = addrs.Length > 0 ? addrs[0].ToString() : host;
        }
        catch (SocketException)
        {
            return new HostResult(host, "", new(), 0);
        }

        using var gate = new SemaphoreSlim(_concurrency);
        var open = new List<PortResult>();
        var tasks = ports.Select(async port =>
        {
            await gate.WaitAsync();
            try
            {
                var hit = await ProbeAsync(ip, port);
                if (hit is not null)
                {
                    lock (open) open.Add(hit);
                    onOpen?.Invoke(hit);
                }
            }
            finally { gate.Release(); }
        });
        await Task.WhenAll(tasks);

        open.Sort((a, b) => a.Port.CompareTo(b.Port));
        return new HostResult(host, ip, open, (DateTime.UtcNow - start).TotalSeconds);
    }

    private async Task<PortResult?> ProbeAsync(string ip, int port)
    {
        using var client = new TcpClient();
        try
        {
            var connect = client.ConnectAsync(ip, port);
            var done = await Task.WhenAny(connect, Task.Delay(_timeoutMs));
            if (done != connect || !client.Connected)
                return null;
            await connect; // surface exceptions

            string banner = _grabBanner ? await GrabAsync(client, Ports.Name(port)) : "";
            return new PortResult(port, Ports.Name(port), banner);
        }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException or IOException)
        {
            return null;
        }
    }

    private async Task<string> GrabAsync(TcpClient client, string service)
    {
        try
        {
            using var stream = client.GetStream();
            stream.ReadTimeout = _timeoutMs;
            stream.WriteTimeout = _timeoutMs;

            if (service is "http" or "http-alt" or "http-proxy")
                await stream.WriteAsync(Encoding.ASCII.GetBytes("HEAD / HTTP/1.0\r\n\r\n"));
            else if (service is "redis")
                await stream.WriteAsync(Encoding.ASCII.GetBytes("PING\r\n"));

            var buf = new byte[256];
            using var cts = new CancellationTokenSource(_timeoutMs);
            int n = await stream.ReadAsync(buf, cts.Token);
            if (n <= 0) return "";
            var line = Encoding.UTF8.GetString(buf, 0, n)
                .Split('\n').FirstOrDefault()?.Trim() ?? "";
            return line.Length > 120 ? line[..120] : line;
        }
        catch
        {
            return "";
        }
    }
}
