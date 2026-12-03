using System;
using System.IO;
using System.Text;

namespace AutoCad2026Tools;

public static class DwgInspector
{
    public static string ReadVersionTag(string filePath)
    {
        if (!File.Exists(filePath)) return "MISSING";
        using var fs = File.OpenRead(filePath);
        var buf = new byte[6];
        int read = fs.Read(buf, 0, buf.Length);
        return read == 6 ? Encoding.ASCII.GetString(buf) : "INVALID";
    }

    public static void Main(string[] args)
    {
        var target = args.Length > 0 ? args[0] : "sheet_01.dwg";
        var tag = ReadVersionTag(target);
        Console.WriteLine($"autocad-2026 DWG probe -> file={target} versionTag={tag}");
        SmartBlockScanner.PrintSummary();
    }
}
