using System;
using System.Collections.Generic;

namespace AutoCad2026Tools;

public sealed record BlockCandidate(string Layer, int VertexCount, int Occurrences);

public static class SmartBlockScanner
{
    public static IReadOnlyList<BlockCandidate> SampleAudit() => new[]
    {
        new BlockCandidate("A-DOOR", 12, 18),
        new BlockCandidate("E-LIGHT", 8, 42),
        new BlockCandidate("M-VALVE", 16, 9),
    };

    public static void PrintSummary()
    {
        foreach (var item in SampleAudit())
        {
            Console.WriteLine($"  candidate layer={item.Layer} vertices={item.VertexCount} count={item.Occurrences}");
        }
    }
}
