namespace NetProbe;

/// <summary>Well-known ports, service names, and parsing of user port specs.</summary>
public static class Ports
{
    public static readonly IReadOnlyDictionary<int, string> Services = new Dictionary<int, string>
    {
        [21] = "ftp", [22] = "ssh", [23] = "telnet", [25] = "smtp", [53] = "dns",
        [80] = "http", [110] = "pop3", [111] = "rpcbind", [135] = "msrpc",
        [139] = "netbios", [143] = "imap", [443] = "https", [445] = "smb",
        [465] = "smtps", [587] = "submission", [993] = "imaps", [995] = "pop3s",
        [1433] = "mssql", [1521] = "oracle", [2049] = "nfs", [2375] = "docker",
        [3000] = "http-alt", [3306] = "mysql", [3389] = "rdp", [5000] = "http-alt",
        [5432] = "postgres", [5900] = "vnc", [5985] = "winrm", [6379] = "redis",
        [8000] = "http-alt", [8080] = "http-proxy", [8443] = "https-alt",
        [9200] = "elasticsearch", [11211] = "memcached", [27017] = "mongodb",
    };

    public static readonly int[] Top = Services.Keys.OrderBy(p => p).ToArray();

    public static string Name(int port) => Services.TryGetValue(port, out var n) ? n : "unknown";

    /// <summary>Parse "top", "all", or a list like "22,80,8000-8100".</summary>
    public static List<int> Parse(string spec)
    {
        if (spec is "top") return Top.ToList();
        if (spec is "all") return Enumerable.Range(1, 65535).ToList();

        var set = new SortedSet<int>();
        foreach (var raw in spec.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (raw.Contains('-'))
            {
                var parts = raw.Split('-', 2);
                int lo = int.Parse(parts[0]), hi = int.Parse(parts[1]);
                if (lo > hi) (lo, hi) = (hi, lo);
                for (int p = lo; p <= hi; p++) set.Add(p);
            }
            else
            {
                set.Add(int.Parse(raw));
            }
        }
        if (set.Any(p => p < 1 || p > 65535))
            throw new ArgumentException("port out of range 1-65535");
        return set.ToList();
    }
}
