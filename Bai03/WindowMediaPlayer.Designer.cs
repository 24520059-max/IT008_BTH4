namespace Bai03
{
    partial class WindowMediaPlayer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menu = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.openFile = new System.Windows.Forms.ToolStripMenuItem();
            this.exit = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.timeNow = new System.Windows.Forms.ToolStripStatusLabel();
            this.clock = new System.Windows.Forms.Timer(this.components);

            // ---- Thay thế AxWindowsMediaPlayer bằng VideoView ----
            this.videoView = new LibVLCSharp.WinForms.VideoView();
            ((System.ComponentModel.ISupportInitialize)(this.videoView)).BeginInit();

            this.menu.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // menu
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenu});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(862, 24);

            // fileMenu
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openFile,
            this.exit});
            this.fileMenu.Text = "File";

            // openFile
            this.openFile.Text = "Open File";
            this.openFile.Click += new System.EventHandler(this.openFile_Click);

            // exit
            this.exit.Text = "Exit";
            this.exit.Click += new System.EventHandler(this.exit_Click);

            // videoView
            this.videoView.Anchor = ((System.Windows.Forms.AnchorStyles)(((
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom) |
                System.Windows.Forms.AnchorStyles.Left) |
                System.Windows.Forms.AnchorStyles.Right));
            this.videoView.Location = new System.Drawing.Point(0, 24);
            this.videoView.Name = "videoView";
            this.videoView.Size = new System.Drawing.Size(862, 544);
            this.videoView.TabIndex = 1;

            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.timeNow});
            this.statusStrip.Location = new System.Drawing.Point(0, 568);

            // timeNow
            this.timeNow.Text = "Time Now";

            // clock
            this.clock.Tick += new System.EventHandler(this.timer_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(862, 590);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.videoView);
            this.Controls.Add(this.menu);
            this.MainMenuStrip = this.menu;
            this.Name = "WindowMediaPlayer";
            this.Text = "Chương trình LibVLC Media Player";

            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.videoView)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem openFile;
        private System.Windows.Forms.ToolStripMenuItem exit;

        // Thay vì AxWMPLib
        private LibVLCSharp.WinForms.VideoView videoView;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel timeNow;
        private System.Windows.Forms.Timer clock;
    }
}
