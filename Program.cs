using System.Diagnostics;

namespace SmartExtract;

internal static class Program
{
    private const string DialogTitle = "NanaZip Smart Extract";

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 0 || args[0] == "")
            return Usage();

        var first = args[0];

        if (first.Equals("--install", StringComparison.OrdinalIgnoreCase))
            return RunAssociation(Association.Install);

        if (first.Equals("--uninstall", StringComparison.OrdinalIgnoreCase))
            return RunAssociation(Association.Uninstall);

        return Extract(first);
    }

    private static int Usage()
    {
        MessageBox.Show("Usage: SmartExtract.exe \"archive\"", DialogTitle,
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        return 2;
    }

    private static int RunAssociation(Action action)
    {
        try
        {
            action();
            return 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, DialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    private static int Extract(string archivePath)
    {
        var archiveDir = Path.GetDirectoryName(archivePath) ?? "";
        if (archiveDir == "")
            archiveDir = Environment.CurrentDirectory;
        archiveDir = archiveDir.TrimEnd('\\');
        if (archiveDir.EndsWith(':'))
            archiveDir += "\\";

        var nanaZipGui = NanaZip.FindNanaZipGui();
        if (nanaZipGui == "")
        {
            MessageBox.Show("NanaZip GUI (NanaZipG.exe) was not found.", DialogTitle,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 3;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = nanaZipGui,
                Arguments = $"x -sps -o\"{archiveDir}\" \"{archivePath}\"",
                WorkingDirectory = archiveDir,
                UseShellExecute = false,
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, DialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }

        return 0;
    }
}
