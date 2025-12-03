using LibVLCSharp.Shared;
using System;
using System.Windows.Forms;

namespace Bai03
{
    public partial class WindowMediaPlayer : Form
    {
        private LibVLC libVLC;
        private MediaPlayer mediaPlayer;

        public WindowMediaPlayer()
        {
            InitializeComponent();

            libVLC = new LibVLC();
            mediaPlayer = new MediaPlayer(libVLC);
            videoView.MediaPlayer = mediaPlayer;
        }

        private void openFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Video Files|*.mp4;*.avi;*.mkv;*.mov|All Files|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var media = new Media(libVLC, dialog.FileName, FromType.FromPath);
                mediaPlayer.Play(media);
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            timeNow.Text = DateTime.Now.ToString("HH:mm:ss");
        }
    }
}