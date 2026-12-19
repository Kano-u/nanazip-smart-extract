namespace SmartExtract;

internal sealed class InstallForm : Form
{
    private readonly TextBox _statusBox;
    private readonly Label _messageLabel;

    public InstallForm()
    {
        Text = "NanaZip Smart Extract";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(640, 480);
        Font = new Font("Microsoft YaHei UI", 9F);

        _statusBox = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            BackColor = SystemColors.Window,
            Font = new Font("Consolas", 9.5F),
        };

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(10, 8, 10, 4) };
        var title = new Label
        {
            Text = "压缩包图标与文件关联（双击压缩包即智能解压）",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };
        topPanel.Controls.Add(title);

        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(10, 6, 10, 6) };
        _messageLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 20,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
        };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 32,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
        };

        var closeButton = new Button { Text = "关闭", Width = 90, Height = 28 };
        var uninstallButton = new Button { Text = "卸载关联", Width = 90, Height = 28 };
        var installButton = new Button { Text = "安装/修复关联", Width = 110, Height = 28 };

        closeButton.Click += (_, _) => Close();
        installButton.Click += (_, _) =>
        {
            try
            {
                var result = Association.Install();
                _messageLabel.Text = result.HasWarnings ? "已安装（有警告，详见上方状态）" : "已安装/修复关联";
                RefreshStatus();
            }
            catch (Exception ex)
            {
                _messageLabel.Text = "安装失败";
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        uninstallButton.Click += (_, _) =>
        {
            try
            {
                Association.Uninstall();
                _messageLabel.Text = "已卸载关联";
                RefreshStatus();
            }
            catch (Exception ex)
            {
                _messageLabel.Text = "卸载失败";
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };

        buttons.Controls.Add(closeButton);
        buttons.Controls.Add(uninstallButton);
        buttons.Controls.Add(installButton);
        bottomPanel.Controls.Add(buttons);
        bottomPanel.Controls.Add(_messageLabel);

        Controls.Add(_statusBox);
        Controls.Add(topPanel);
        Controls.Add(bottomPanel);

        RefreshStatus();
    }

    private void RefreshStatus()
    {
        var lines = new List<string>();

        var nanaZip = NanaZip.FindNanaZipGui();
        lines.Add("NanaZip GUI : " + (nanaZip == "" ? "(未找到)" : nanaZip));
        lines.Add("程序路径    : " + Association.ExecutablePath);
        lines.Add("图标目录    : " + Association.IconDir);
        lines.Add("");
        lines.Add("扩展名   已关联  图标   备注");
        lines.Add("------   ------  -----  ------------------------------");

        foreach (var type in Association.Types)
        {
            var associated = Association.IsAssociated(type.Ext);
            var iconExists = File.Exists(Path.Combine(Association.IconDir, type.Icon));
            var note = "";
            if (Association.HasUserChoice(type.Ext))
                note = "被 UserChoice 锁定，需在 打开方式 中选择";

            lines.Add(
                $"{type.Ext,-8} {(associated ? "是" : "否"),-6}  {(iconExists ? type.Icon : "-"),-6} {note}");
        }

        lines.Add("");
        lines.Add("双击压缩包即可调用 NanaZip 智能解压到压缩包所在目录。");
        lines.Add("卸载会还原安装前的 .ext 默认关联。");

        _statusBox.Text = string.Join(Environment.NewLine, lines);
    }
}
