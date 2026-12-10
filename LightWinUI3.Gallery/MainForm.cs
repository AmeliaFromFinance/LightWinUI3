using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;






namespace LightWinUI3.Gallery
{
    /* Every LightWinUI3 control, live, grouped like the preview sheet. */
    public class MainForm : LightForm
    {
        private readonly LightListBox navigation = new LightListBox();
        private readonly LightPanel page = new LightPanel();
        private readonly LightToggleSwitch themeSwitch = new LightToggleSwitch();
        private readonly LightButton exportButton = new LightButton();
        private readonly LightButton messageButton = new LightButton();
        private readonly LightToolTip toolTip = new LightToolTip();
        private readonly LightContextMenu pageMenu = new LightContextMenu();
        private readonly List<PreviewRow> rows = PreviewSheet.CreateRows();


        public MainForm()
        {
            this.Text = "LightWinUI3 Gallery";
            this.Size = new Size(1100, 760);
            this.MinimumSize = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new SizeF(96f, 96f);


            LightPanel header = new LightPanel();
            header.Dock = DockStyle.Top;
            header.Height = 56;
            header.Padding = new Padding(16, 12, 16, 12);

            LightLabel title = new LightLabel();
            title.Text = "LightWinUI3 Gallery";
            title.TextStyle = TextStyle.Subtitle;
            title.Location = new Point(16, 14);
            header.Controls.Add(title);

            this.exportButton.Text = "Export preview sheets…";
            this.exportButton.Style = ButtonStyle.Accent;
            this.exportButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.exportButton.Size = new Size(190, 32);
            this.exportButton.Click += ExportButton_Click;
            this.toolTip.SetToolTip(this.exportButton, "Renders every control in every state to PreviewSheet_Dark.png and PreviewSheet_Light.png.");

            this.messageButton.Text = "Message box";
            this.messageButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.messageButton.Size = new Size(130, 32);
            this.messageButton.Click += MessageButton_Click;

            this.themeSwitch.OnContent = "Dark";
            this.themeSwitch.OffContent = "Light";
            this.themeSwitch.IsOn = Theme.IsDark;
            this.themeSwitch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.themeSwitch.Size = new Size(110, 32);
            this.themeSwitch.Toggled += ThemeSwitch_Toggled;

            header.Controls.Add(this.exportButton);
            header.Controls.Add(this.messageButton);
            header.Controls.Add(this.themeSwitch);
            header.Resize += Header_Resize;


            this.navigation.Dock = DockStyle.Left;
            this.navigation.Width = 220;
            this.navigation.Items.AddRange(this.rows.Select(row => row.group).Distinct().Cast<object>().ToArray());
            this.navigation.SelectedIndexChanged += Navigation_SelectedIndexChanged;

            this.page.Dock = DockStyle.Fill;
            this.page.Level = SurfaceLevel.Layer;
            this.page.AutoScroll = true;
            this.page.Padding = new Padding(24);

            this.pageMenu.Items.Add("Light theme", (sender, e) => Theme.Mode = ThemeMode.Light);
            this.pageMenu.Items.Add("Dark theme", (sender, e) => Theme.Mode = ThemeMode.Dark);
            this.pageMenu.Items.Add("Black theme", (sender, e) => Theme.Mode = ThemeMode.Black);
            this.pageMenu.Items.Add("Follow Windows", (sender, e) => Theme.Mode = ThemeMode.System);
            this.pageMenu.Items.AddSeparator();
            this.pageMenu.Items.Add("Export preview sheets…", ExportButton_Click);
            this.pageMenu.SetShowsContextMenu(this.page, true);
            this.toolTip.SetToolTip(this.themeSwitch, "Right-click the page for more options.");


            this.Controls.Add(this.page);
            this.Controls.Add(this.navigation);
            this.Controls.Add(header);

            this.navigation.SelectedIndex = 0;
        }


        private void Header_Resize(object sender, EventArgs e)
        {
            Control header = (Control)sender;
            int right = header.ClientSize.Width - 16;

            this.exportButton.Location = new Point(right - this.exportButton.Width, 12);
            this.messageButton.Location = new Point(this.exportButton.Left - 8 - this.messageButton.Width, 12);
            this.themeSwitch.Location = new Point(this.messageButton.Left - 16 - this.themeSwitch.Width, 12);
        }


        private void ThemeSwitch_Toggled(object sender, EventArgs e)
        {
            Theme.Mode = this.themeSwitch.IsOn ? ThemeMode.Dark : ThemeMode.Light;
        }


        private void MessageButton_Click(object sender, EventArgs e)
        {
            LightMessageBox.Show(this, "LightMessageBox looks like the WinUI ContentDialog. Do you want to keep it?", "Keep the dialog?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        }


        private void ExportButton_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Folder for the preview sheets";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                this.Cursor = Cursors.WaitCursor;
                try
                {
                    PreviewSheet.ExportAll(dialog.SelectedPath);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }

                LightMessageBox.Show(this, "PreviewSheet_Dark.png and PreviewSheet_Light.png were saved to " + dialog.SelectedPath + ".", "Preview sheets exported", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        /* Shows one card per control of the chosen group, each with a working control inside. */
        private void Navigation_SelectedIndexChanged(object sender, EventArgs e)
        {
            string group = Convert.ToString(this.navigation.SelectedItem);
            this.page.SuspendLayout();

            foreach (Control control in this.page.Controls.Cast<Control>().ToArray())
                control.Dispose();

            this.page.Controls.Clear();

            int y = 24;
            foreach (PreviewRow row in this.rows.Where(item => item.group == group))
            {
                LightCard card = new LightCard();
                card.Header = row.name;
                card.HeaderStyle = TextStyle.BodyStrong;
                card.Location = new Point(24, y);

                Control control = row.create();
                control.Location = new Point(16, 48);
                card.Size = new Size(Math.Max(360, control.Width + 32), control.Height + 64);
                card.Controls.Add(control);

                this.page.Controls.Add(card);
                y += card.Height + 12;
            }

            this.page.ResumeLayout();
        }
    }
}
