using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using WinAppPoliMusicV0.Helpers;
using WinAppPoliMusicV0.Controls;

namespace WinAppPoliMusicV0.Forms
{
    /// <summary>
    /// Versión con vista de tarjetas tipo Spotify
    /// </summary>
    public partial class FrmSongsCards : Form
    {
        private Panel pnlSidebar;
        private Panel pnlMain;
        private Panel pnlPlayer;
        private Panel pnlHeader;
        private FlowLayoutPanel flowSongs;

        private PictureBox picUserPhoto;
        private Label lblGreeting;
        private Label lblUsername;
        private Button btnLogout;
        private Button btnToggleView;

        private Label lblSectionTitle;
        private TextBox txtSearch;

        private PictureBox picAlbumArt;
        private Label lblNowPlaying;
        private Label lblSongName;
        private Button btnPlayPause;
        private Button btnPrevious;
        private Button btnNext;

        private System.Media.SoundPlayer soundPlayer;
        private bool isPlaying = false;
        private int currentSongId = -1;

        public FrmSongsCards()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadSongsAsCards();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.ClientSize = new Size(1400, 800);
            this.Text = "PoliMusic - Biblioteca Musical";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Font = new Font("Segoe UI", 10F);
            this.MinimumSize = new Size(1200, 700);

            // Sidebar
            pnlSidebar = new Panel
            {
                Width = 250,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(0, 0, 0)
            };

            Label lblAppName = new Label
            {
                Text = "PoliMusic",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 215, 96),
                AutoSize = true,
                Location = new Point(25, 30)
            };

            pnlSidebar.Controls.Add(lblAppName);

            // Header
            pnlHeader = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(24, 24, 24)
            };

            picUserPhoto = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(20, 15),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(30, 215, 96)
            };
            picUserPhoto.Paint += (s, e) =>
            {
                GraphicsPath path = new GraphicsPath();
                path.AddEllipse(0, 0, picUserPhoto.Width, picUserPhoto.Height);
                picUserPhoto.Region = new Region(path);
            };

            lblGreeting = new Label
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(80, 20)
            };

            lblUsername = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(80, 40)
            };

            btnLogout = new Button
            {
                Text = "🚪 Cerrar Sesión",
                Size = new Size(150, 40),
                Location = new Point(1090, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(220, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            pnlHeader.Controls.AddRange(new Control[] {
                picUserPhoto, lblGreeting, lblUsername, btnLogout
            });

            // Main content
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 18),
                AutoScroll = true
            };

            // Título y búsqueda
            Panel pnlTopBar = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent
            };

            lblSectionTitle = new Label
            {
                Text = "🎵 Tu Música",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            txtSearch = new TextBox
            {
                Size = new Size(300, 35),
                Location = new Point(400, 25),
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "🔍 Buscar canciones..."
            };
            txtSearch.Enter += (s, e) =>
            {
                if (txtSearch.Text == "🔍 Buscar canciones...")
                    txtSearch.Text = "";
            };
            txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                    txtSearch.Text = "🔍 Buscar canciones...";
            };

            btnToggleView = new Button
            {
                Text = "📊 Vista Lista",
                Size = new Size(130, 40),
                Location = new Point(pnlMain.Width - 160, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 215, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnToggleView.FlatAppearance.BorderSize = 0;
            btnToggleView.Click += BtnToggleView_Click;

            pnlTopBar.Controls.AddRange(new Control[] {
                lblSectionTitle, txtSearch, btnToggleView
            });

            // Flow panel para las tarjetas
            flowSongs = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(20, 10, 20, 10)
            };

            pnlMain.Controls.Add(flowSongs);
            pnlMain.Controls.Add(pnlTopBar);

            // Player
            pnlPlayer = new Panel
            {
                Height = 100,
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(24, 24, 24)
            };

            picAlbumArt = new PictureBox
            {
                Size = new Size(70, 70),
                Location = new Point(20, 15),
                BackColor = Color.FromArgb(40, 40, 40),
                SizeMode = PictureBoxSizeMode.CenterImage
            };

            lblNowPlaying = new Label
            {
                Text = "Sin reproducción",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(110, 25)
            };

            lblSongName = new Label
            {
                Text = "Selecciona una canción",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(110, 45)
            };

            int centerX = 650;
            btnPrevious = CreatePlayerButton("⏮", centerX - 100, 30);
            btnPlayPause = CreatePlayerButton("▶", centerX, 25);
            btnNext = CreatePlayerButton("⏭", centerX + 100, 30);

            btnPlayPause.Size = new Size(50, 50);
            btnPlayPause.Font = new Font("Segoe UI", 16F);

            btnPrevious.Click += (s, e) => MessageBox.Show("Anterior - Próximamente");
            btnPlayPause.Click += BtnPlayPause_Click;
            btnNext.Click += (s, e) => MessageBox.Show("Siguiente - Próximamente");

            pnlPlayer.Controls.AddRange(new Control[] {
                picAlbumArt, lblNowPlaying, lblSongName,
                btnPrevious, btnPlayPause, btnNext
            });

            // Agregar todo
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlPlayer);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);

            this.ResumeLayout(false);
        }

        private Button CreatePlayerButton(string text, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(40, 40),
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) =>
            {
                GraphicsPath path = new GraphicsPath();
                path.AddEllipse(0, 0, btn.Width, btn.Height);
                btn.Region = new Region(path);
            };
            return btn;
        }

        private void LoadUserInfo()
        {
            if (!SessionManager.IsLoggedIn)
            {
                this.Close();
                return;
            }

            lblUsername.Text = SessionManager.Username;
            lblGreeting.Text = SessionManager.GetGreeting();
        }

        private void LoadSongsAsCards()
        {
            try
            {
                flowSongs.Controls.Clear();

                DataTable dt = DatabaseHelper.GetSongs();

                foreach (DataRow row in dt.Rows)
                {
                    SongCard card = new SongCard();
                    card.SetSongInfo(
                        Convert.ToInt32(row["ID_SONG"]),
                        row["SONG_NAME"].ToString(),
                        $"{row["PLAYS"]} reproducciones",
                        row["SONG_PATH"].ToString(),
                        Convert.ToInt32(row["PLAYS"])
                    );

                    card.PlayClicked += (s, e) =>
                    {
                        PlaySong(card.SongId, card.SongName, card.FilePath);
                    };

                    flowSongs.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PlaySong(int songId, string songName, string path)
        {
            currentSongId = songId;
            string fullPath = path.Replace("~/", AppDomain.CurrentDomain.BaseDirectory);

            if (File.Exists(fullPath))
            {
                try
                {
                    if (soundPlayer != null)
                        soundPlayer.Stop();

                    soundPlayer = new System.Media.SoundPlayer(fullPath);
                    soundPlayer.Play();

                    isPlaying = true;
                    btnPlayPause.Text = "⏸";
                    lblNowPlaying.Text = "Reproduciendo ahora";
                    lblSongName.Text = songName;

                    DatabaseHelper.IncrementPlayCount(songId);
                    LoadSongsAsCards();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al reproducir:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Archivo no encontrado", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnPlayPause_Click(object sender, EventArgs e)
        {
            if (soundPlayer != null)
            {
                if (isPlaying)
                {
                    soundPlayer.Stop();
                    isPlaying = false;
                    btnPlayPause.Text = "▶";
                }
                else
                {
                    soundPlayer.Play();
                    isPlaying = true;
                    btnPlayPause.Text = "⏸";
                }
            }
        }

        private void BtnToggleView_Click(object sender, EventArgs e)
        {
            // Cambiar a vista de lista
            this.Hide();
            FrmSongs frmSongs = new FrmSongs();
            frmSongs.FormClosed += (s, args) => this.Close();
            frmSongs.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (soundPlayer != null)
            {
                soundPlayer.Stop();
                soundPlayer.Dispose();
            }

            SessionManager.EndSession();

            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Close();
        }
    }
}