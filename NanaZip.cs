using System.Diagnostics;

namespace SmartExtract;

internal static class NanaZip
{
    public static string FindNanaZipGui()
    {
        var candidates = new[]
        {
            Env("LOCALAPPDATA") + @"\Microsoft\WindowsApps\NanaZipG.exe",
            Env("APPDATA") + @"\Microsoft\WindowsApps\NanaZipG.exe",
            Env("ProgramFiles") + @"\NanaZip\NanaZipG.exe",
            Env("ProgramFiles") + @"\NanaZip\NanaZip.Universal.Windows.exe",
            Env("ProgramFiles(x86)") + @"\NanaZip\NanaZipG.exe",
            Env("ProgramFiles(x86)") + @"\NanaZip\NanaZip.Universal.Windows.exe",
        };

        foreach (var candidate in candidates)
        {
            if (!string.IsNullOrEmpty(candidate) && File.Exists(candidate))
                return candidate;
        }

        return "";
    }

    private static string Env(string name) => Environment.GetEnvironmentVariable(name) ?? "";
}
