using System.Diagnostics;

namespace SmartExtract;

internal static class Program
{
    private const string DialogTitle = "NanaZip Smart Extract";

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new InstallForm());
            return 0;
        }

        var first = args[0];

        if (first.Equals("--install", StringComparison.OrdinalIgnoreCase))
        {
            ApplicationConfiguration.Initialize();
            try
            {
                var result = Association.Install();
                MessageBox.Show(result.Message, DialogTitle, MessageBoxButtons.OK,
                    result.HasWarnings ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, DialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }

        if (first.Equals("--uninstall", StringComparison.OrdinalIgnoreCase))
        {
            ApplicationConfiguration.Initialize();
            try
            {
                Association.Uninstall();
                MessageBox.Show("Association removed.", DialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, DialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }

        return Extract(first);
    }

    private static int Extract(string archivePath)
    {
        if (archivePath == "")
        {
            MessageBox.Show("Usage: SmartExtract.exe \"archive\"", DialogTitle,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 2;
        }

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
