using System.Text;
using System.Text.Json;

namespace NetProbe;

/// <summary>Serialises scan results to JSON or CSV. Pure, so it is unit-tested directly.</summary>
public static class Output
{
    public static string ToJson(IReadOnlyList<HostResult> results) =>
        JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

    public static string ToCsv(IReadOnlyList<HostResult> results)
    {
        var sb = new StringBuilder();
        sb.Append("host,ip,port,service,banner\n");
        foreach (var r in results)
            foreach (var p in r.Open)
                sb.Append($"{Escape(r.Host)},{Escape(r.Ip)},{p.Port},{Escape(p.Service)},{Escape(p.Banner)}\n");
        return sb.ToString();
    }

    /// <summary>Quote a CSV field when it contains a comma, quote or newline.</summary>
    public static string Escape(string field)
    {
        if (field.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
            return field;
        return "\"" + field.Replace("\"", "\"\"") + "\"";
    }

    /// <summary>Pick a format from the output path's extension.</summary>
    public static string ForPath(string path, IReadOnlyList<HostResult> results) =>
        path.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ? ToCsv(results) : ToJson(results);
}
