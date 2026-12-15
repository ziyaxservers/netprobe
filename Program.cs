using System.Text.Json;
using NetProbe;

// netprobe - async TCP port + service scanner (.NET 8 console).
// Only scan hosts you own or are authorised to test.

var opts = CliOptions.Parse(args);
if (opts is null) return 2;
if (opts.ShowHelp) { CliOptions.PrintUsage(); return 0; }

List<int> ports;
try { ports = Ports.Parse(opts.PortSpec); }
catch (Exception e) { Console.Error.WriteLine($"[!] bad --ports: {e.Message}"); return 2; }

var scanner = new Scanner(opts.TimeoutMs, opts.Concurrency, !opts.NoBanner);
var results = new List<HostResult>();

Console.Error.WriteLine($"[*] scanning {opts.Targets.Count} host(s), {ports.Count} port(s) each");
foreach (var host in opts.Targets)
{
    var r = await scanner.ScanAsync(host, ports, hit =>
    {
        if (!opts.Quiet)
        {
            var extra = string.IsNullOrEmpty(hit.Banner) ? "" : $"  {hit.Banner}";
            Console.WriteLine($"  {host}:{hit.Port,-5} open  {hit.Service}{extra}");
        }
    });
    results.Add(r);
    Console.Error.WriteLine($"[+] {host} ({(r.Ip.Length == 0 ? "?" : r.Ip)}): {r.Open.Count} open in {r.Seconds:F2}s");
}

if (opts.JsonOut is not null)
{
    var json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
    await File.WriteAllTextAsync(opts.JsonOut, json);
    Console.Error.WriteLine($"[*] results written to {opts.JsonOut}");
}

return 0;

/// <summary>Command-line parsing for netprobe.</summary>
class CliOptions
{
    public List<string> Targets { get; } = new();
    public string PortSpec { get; private set; } = "top";
    public int Concurrency { get; private set; } = 500;
    public int TimeoutMs { get; private set; } = 800;
    public bool NoBanner { get; private set; }
    public bool Quiet { get; private set; }
    public string? JsonOut { get; private set; }
    public bool ShowHelp { get; private set; }

    public static CliOptions? Parse(string[] args)
    {
        var o = new CliOptions();
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "-h" or "--help": o.ShowHelp = true; return o;
                case "-p" or "--ports": o.PortSpec = args[++i]; break;
                case "-c" or "--concurrency": o.Concurrency = int.Parse(args[++i]); break;
                case "-t" or "--timeout": o.TimeoutMs = (int)(double.Parse(args[++i]) * 1000); break;
                case "--no-banner": o.NoBanner = true; break;
                case "-q" or "--quiet": o.Quiet = true; break;
                case "-o" or "--output": o.JsonOut = args[++i]; break;
                default:
                    if (args[i].StartsWith('-')) { Console.Error.WriteLine($"[!] unknown option {args[i]}"); return null; }
                    o.Targets.Add(args[i]);
                    break;
            }
        }
        if (o.Targets.Count == 0 && !o.ShowHelp) { PrintUsage(); return null; }
        return o;
    }

    public static void PrintUsage()
    {
        Console.WriteLine(
@"netprobe - async TCP port + service scanner

Usage: netprobe [options] <host> [host...]

Options:
  -p, --ports <spec>     'top' (default), 'all', or list e.g. 22,80,8000-8100
  -c, --concurrency <n>  simultaneous connections (default 500)
  -t, --timeout <sec>    connect timeout seconds (default 0.8)
      --no-banner        skip banner grabbing
  -o, --output <file>    write results as JSON
  -q, --quiet            only summary on stderr
  -h, --help             this help

Only scan hosts you own or are authorised to test.");
    }
}
