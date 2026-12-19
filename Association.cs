using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Win32;

namespace SmartExtract;

internal sealed record ArchiveType(string Ext, string Icon, string Description);

internal static class Association
{
    private const string ClassesRoot = @"Software\Classes";
    private const string ProgIdPrefix = "NanaZipSmartExtract";

    public static readonly ArchiveType[] Types =
    {
        new(".001", "001.ico", "分卷压缩文件 (NanaZip Smart Extract)"),
        new(".7z", "7z.ico", "7Z 压缩文件 (NanaZip Smart Extract)"),
        new(".alz", "alz.ico", "ALZ 压缩文件 (NanaZip Smart Extract)"),
        new(".bz2", "bz2.ico", "BZ2 压缩文件 (NanaZip Smart Extract)"),
        new(".cab", "cab.ico", "CAB 压缩文件 (NanaZip Smart Extract)"),
        new(".egg", "egg.ico", "EGG 压缩文件 (NanaZip Smart Extract)"),
        new(".gz", "gz.ico", "GZ 压缩文件 (NanaZip Smart Extract)"),
        new(".iso", "iso.ico", "ISO 光盘映像 (NanaZip Smart Extract)"),
        new(".lha", "lha.ico", "LHA 压缩文件 (NanaZip Smart Extract)"),
        new(".lzh", "lzh.ico", "LZH 压缩文件 (NanaZip Smart Extract)"),
        new(".rar", "rar.ico", "RAR 压缩文件 (NanaZip Smart Extract)"),
        new(".tar", "tar.ico", "TAR 归档文件 (NanaZip Smart Extract)"),
        new(".tbz", "tbz.ico", "TBZ 压缩文件 (NanaZip Smart Extract)"),
        new(".tbz2", "tbz2.ico", "TBZ2 压缩文件 (NanaZip Smart Extract)"),
        new(".tgz", "tgz.ico", "TGZ 压缩文件 (NanaZip Smart Extract)"),
        new(".xz", "xz.ico", "XZ 压缩文件 (NanaZip Smart Extract)"),
        new(".zip", "zip.ico", "ZIP 压缩文件 (NanaZip Smart Extract)"),
        new(".zipx", "zipx.ico", "ZIPX 压缩文件 (NanaZip Smart Extract)"),
    };

    private static string DataDir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NanaZipSmartExtract");

    private static string IconDir => Path.Combine(DataDir, "ico");

    private static string BackupPath => Path.Combine(DataDir, "backup.json");

    private static string ProgId(string ext) => ProgIdPrefix + ext;

    private static string ExecutablePath => Environment.ProcessPath
        ?? throw new InvalidOperationException("无法确定当前可执行文件路径。");

    public static void Install()
    {
        Directory.CreateDirectory(IconDir);
        foreach (var type in Types)
            ExtractIcon(type.Icon);

        var backup = LoadBackup();
        var exe = ExecutablePath;

        foreach (var type in Types)
        {
            var progId = ProgId(type.Ext);

            if (!backup.ContainsKey(type.Ext))
            {
                using var existing = Registry.CurrentUser.OpenSubKey($@"{ClassesRoot}\{type.Ext}");
                backup[type.Ext] = existing?.GetValue("") as string;
            }

            using var progKey = Registry.CurrentUser.CreateSubKey($@"{ClassesRoot}\{progId}");
            progKey.SetValue("", type.Description);

            using var iconKey = progKey.CreateSubKey("DefaultIcon");
            iconKey.SetValue("", Path.Combine(IconDir, type.Icon));

            using var cmdKey = progKey.CreateSubKey(@"shell\open\command");
            cmdKey.SetValue("", $"\"{exe}\" \"%1\"");

            using var extKey = Registry.CurrentUser.CreateSubKey($@"{ClassesRoot}\{type.Ext}");
            extKey.SetValue("", progId);

            using var openWith = extKey.CreateSubKey("OpenWithProgids");
            openWith.SetValue(progId, Array.Empty<byte>(), RegistryValueKind.None);
        }

        SaveBackup(backup);
        NotifyShellChanged();
    }

    public static void Uninstall()
    {
        var backup = LoadBackup();

        foreach (var type in Types)
        {
            Registry.CurrentUser.DeleteSubKeyTree($@"{ClassesRoot}\{ProgId(type.Ext)}", false);

            using var extKey = Registry.CurrentUser.OpenSubKey($@"{ClassesRoot}\{type.Ext}", writable: true);
            if (extKey == null)
                continue;

            using (var openWith = extKey.OpenSubKey("OpenWithProgids", writable: true))
                openWith?.DeleteValue(ProgId(type.Ext), false);

            if (backup.TryGetValue(type.Ext, out var oldProgId))
            {
                if (string.IsNullOrEmpty(oldProgId))
                    extKey.DeleteValue("", false);
                else
                    extKey.SetValue("", oldProgId);
            }
        }

        if (File.Exists(BackupPath))
            File.Delete(BackupPath);

        NotifyShellChanged();
    }

    private static void ExtractIcon(string iconFile)
    {
        var target = Path.Combine(IconDir, iconFile);
        using var stream = typeof(Association).Assembly.GetManifestResourceStream("ico." + iconFile)
            ?? throw new InvalidOperationException($"图标缺失: {iconFile}");
        using var output = File.Create(target);
        stream.CopyTo(output);
    }

    private static Dictionary<string, string?> LoadBackup()
    {
        try
        {
            if (File.Exists(BackupPath))
            {
                var loaded = JsonSerializer.Deserialize<Dictionary<string, string?>>(File.ReadAllText(BackupPath));
                if (loaded != null)
                    return loaded;
            }
        }
        catch
        {
            // 备份损坏时重新创建
        }

        return new Dictionary<string, string?>();
    }

    private static void SaveBackup(Dictionary<string, string?> backup)
    {
        Directory.CreateDirectory(DataDir);
        File.WriteAllText(BackupPath, JsonSerializer.Serialize(backup));
    }

    private const int SHCNE_ASSOCCHANGED = 0x08000000;

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern void SHChangeNotify(int wEventId, uint uFlags, string? dwItem1, string? dwItem2);

    private static void NotifyShellChanged() => SHChangeNotify(SHCNE_ASSOCCHANGED, 0, null, null);
}
