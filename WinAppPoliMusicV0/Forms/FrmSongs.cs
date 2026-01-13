using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
using WinAppPoliMusicV0.Helpers;

namespace WinAppPoliMusicV0.Forms
{
    public partial class FrmSongs : Form
    {
        // Controles principales
        private Panel pnlSidebar;
        private Panel pnlMain;
        private Panel pnlPlayer;
        private Panel pnlHeader;

        // Header
        private PictureBox picUserPhoto;
        private Label lblGreeting;
        private Label lblUsername;
        private Button btnLogout;

        // Sidebar
        private Label lblAppName;
        private Button btnHome;
        private Button btnSearch;
        private Button btnLibrary;
        private Button btnPlaylists;

        // Main content
        private Label lblSectionTitle;
        private DataGridView dgvSongs;

        // Player
        private PictureBox picAlbumArt;
        private Label lblNowPlaying;
        private Label lblSongName;
        private Button btnPlayPause;
        private Button btnPrevious;
        private Button btnNext;
        private TrackBar trackVolume;

        // Reproductor de audio
        private System.Media.SoundPlayer soundPlayer;
        private bool isPlaying = false;
        private int currentSongId = -1;
        private string currentSongPath = string.Empty;

        public FrmSongs()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadSongs();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.ClientSize = new Size(1400, 800);
            this.Text = "PoliMusic - Biblioteca Musical";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Font = new Font("Segoe UI", 10F);
            this.MinimumSize = new Size(1200, 700);

            // ===== SIDEBAR =====
            pnlSidebar = new Panel
            {
                Width = 250,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(0, 0, 0)
            };

            // Logo/Nombre App
            lblAppName = new Label
            {
                Text = "PoliMusic",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 215, 96),
                AutoSize = true,
                Location = new Point(25, 30)
            };

            // Botones del menú
            btnHome = CreateMenuButton("🏠  Inicio", 25, 120);
            btnSearch = CreateMenuButton("🔍  Buscar", 25, 170);
            btnLibrary = CreateMenuButton("📚  Tu Biblioteca", 25, 220);
            btnPlaylists = CreateMenuButton("🎵  Playlists", 25, 270);

            btnHome.Click += BtnHome_Click;
            btnSearch.Click += BtnSearch_Click;
            btnLibrary.Click += BtnLibrary_Click;
            btnPlaylists.Click += BtnPlaylists_Click;

            pnlSidebar.Controls.AddRange(new Control[] {
                lblAppName, btnHome, btnSearch, btnLibrary, btnPlaylists
            });

            // ===== HEADER =====
            pnlHeader = new Panel
            {
                Height = 80,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(24, 24, 24)
            };
            pnlHeader.Paint += PnlHeader_Paint;

            // Foto de usuario
            picUserPhoto = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(20, 15),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(30, 215, 96)
            };
            picUserPhoto.Paint += PicUserPhoto_Paint;

            // Saludo
            lblGreeting = new Label
            {
                Text = SessionManager.GetGreeting(),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(80, 20)
            };

            // Nombre de usuario
            lblUsername = new Label
            {
                Text = SessionManager.Username,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(80, 40)
            };

            // Botón Logout
            btnLogout = new Button
            {
                Text = "🚪 Cerrar Sesión",
                Size = new Size(150, 40),
                Location = new Point(pnlHeader.Width - 170, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(220, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;
            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(200, 30, 30);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(220, 50, 50);

            pnlHeader.Controls.AddRange(new Control[] {
                picUserPhoto, lblGreeting, lblUsername, btnLogout
            });

            // ===== MAIN CONTENT =====
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 18),
                Padding = new Padding(20)
            };

            // Título de sección
            lblSectionTitle = new Label
            {
                Text = "🎵 Lista de Canciones",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            // DataGridView para canciones
            dgvSongs = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(pnlMain.Width - 40, pnlMain.Height - 110),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.FromArgb(24, 24, 24),
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                GridColor = Color.FromArgb(40, 40, 40),
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 10F),
                RowTemplate = { Height = 50 }
            };

            // Estilos del DataGridView
            dgvSongs.EnableHeadersVisualStyles = false;
            dgvSongs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 215, 96);
            dgvSongs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSongs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvSongs.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 215, 96);
            dgvSongs.ColumnHeadersHeight = 45;

            dgvSongs.DefaultCellStyle.BackColor = Color.FromArgb(24, 24, 24);
            dgvSongs.DefaultCellStyle.ForeColor = Color.White;
            dgvSongs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 40, 40);
            dgvSongs.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 215, 96);
            dgvSongs.DefaultCellStyle.Padding = new Padding(5);

            dgvSongs.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(28, 28, 28);

            dgvSongs.CellDoubleClick += DgvSongs_CellDoubleClick;

            pnlMain.Controls.AddRange(new Control[] {
                lblSectionTitle, dgvSongs
            });

            // ===== PLAYER =====
            pnlPlayer = new Panel
            {
                Height = 100,
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(24, 24, 24)
            };
            pnlPlayer.Paint += PnlPlayer_Paint;

            // Album Art
            picAlbumArt = new PictureBox
            {
                Size = new Size(70, 70),
                Location = new Point(20, 15),
                BackColor = Color.FromArgb(40, 40, 40),
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            picAlbumArt.Paint += PicAlbumArt_Paint;

            // Now Playing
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

            // Controles de reproducción
            int centerX = 650;

            btnPrevious = CreatePlayerButton("⏮", centerX - 100, 30);
            btnPlayPause = CreatePlayerButton("▶", centerX, 25);
            btnNext = CreatePlayerButton("⏭", centerX + 100, 30);

            btnPlayPause.Size = new Size(50, 50);
            btnPlayPause.Font = new Font("Segoe UI", 16F);

            btnPrevious.Click += BtnPrevious_Click;
            btnPlayPause.Click += BtnPlayPause_Click;
            btnNext.Click += BtnNext_Click;

            // Control de volumen
            Label lblVolume = new Label
            {
                Text = "🔊",
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(1200, 40)
            };

            trackVolume = new TrackBar
            {
                Location = new Point(1230, 35),
                Size = new Size(120, 45),
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                TickStyle = TickStyle.None
            };

            pnlPlayer.Controls.AddRange(new Control[] {
                picAlbumArt, lblNowPlaying, lblSongName,
                btnPrevious, btnPlayPause, btnNext,
                lblVolume, trackVolume
            });

            // Agregar paneles al formulario
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlPlayer);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);

            this.ResumeLayout(false);
        }

        // ===== MÉTODOS AUXILIARES =====

        private Button CreateMenuButton(string text, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(200, 40),
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(179, 179, 179),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btn.MouseEnter += (s, e) => btn.ForeColor = Color.White;
            btn.MouseLeave += (s, e) => btn.ForeColor = Color.FromArgb(179, 179, 179);
            return btn;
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
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(60, 60, 60);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(40, 40, 40);
            btn.Paint += (s, e) =>
            {
                GraphicsPath path = GetRoundedRectangle(btn.ClientRectangle, 20);
                btn.Region = new Region(path);
            };
            return btn;
        }

        private GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            Rectangle arc = new Rectangle(rect.Location, new Size(diameter, diameter));

            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();

            return path;
        }

        // ===== PAINT EVENTS =====

        private void PnlHeader_Paint(object sender, PaintEventArgs e)
        {
            // Borde inferior sutil
            using (Pen pen = new Pen(Color.FromArgb(40, 40, 40), 1))
            {
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void PnlPlayer_Paint(object sender, PaintEventArgs e)
        {
            // Borde superior sutil
            using (Pen pen = new Pen(Color.FromArgb(40, 40, 40), 1))
            {
                e.Graphics.DrawLine(pen, 0, 0, pnlPlayer.Width, 0);
            }
        }

        private void PicUserPhoto_Paint(object sender, PaintEventArgs e)
        {
            // Hacer circular la foto
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, picUserPhoto.Width, picUserPhoto.Height);
            picUserPhoto.Region = new Region(path);

            // Dibujar ícono de usuario si no hay foto
            using (Pen pen = new Pen(Color.White, 2))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawEllipse(pen, 15, 10, 20, 20);
                e.Graphics.DrawArc(pen, 10, 25, 30, 20, 0, 180);
            }
        }

        private void PicAlbumArt_Paint(object sender, PaintEventArgs e)
        {
            // Bordes redondeados
            GraphicsPath path = GetRoundedRectangle(picAlbumArt.ClientRectangle, 8);
            picAlbumArt.Region = new Region(path);

            // Dibujar nota musical si no hay álbum
            if (!isPlaying)
            {
                using (Pen pen = new Pen(Color.FromArgb(100, 100, 100), 2))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawEllipse(pen, 25, 40, 15, 15);
                    e.Graphics.DrawLine(pen, 40, 47, 40, 25);
                }
            }
        }

        // ===== EVENTOS =====

        private void LoadUserInfo()
        {
            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show("Sesión no válida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblUsername.Text = SessionManager.Username;
            lblGreeting.Text = SessionManager.GetGreeting();

            // Cargar foto de usuario si existe
            if (!string.IsNullOrEmpty(SessionManager.UserPhoto))
            {
                try
                {
                    string photoPath = SessionManager.UserPhoto.Replace("~/", AppDomain.CurrentDomain.BaseDirectory);
                    if (File.Exists(photoPath))
                    {
                        picUserPhoto.Image = Image.FromFile(photoPath);
                    }
                }
                catch
                {
                    // Usar icono por defecto
                }
            }
        }

        private void LoadSongs()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetSongs();

                dgvSongs.DataSource = dt;

                // Personalizar columnas
                if (dgvSongs.Columns.Contains("ID_SONG"))
                {
                    dgvSongs.Columns["ID_SONG"].Visible = false;
                }

                if (dgvSongs.Columns.Contains("SONG_NAME"))
                {
                    dgvSongs.Columns["SONG_NAME"].HeaderText = "Canción";
                    dgvSongs.Columns["SONG_NAME"].FillWeight = 40;
                }

                if (dgvSongs.Columns.Contains("SONG_PATH"))
                {
                    dgvSongs.Columns["SONG_PATH"].HeaderText = "Ruta";
                    dgvSongs.Columns["SONG_PATH"].FillWeight = 50;
                }

                if (dgvSongs.Columns.Contains("PLAYS"))
                {
                    dgvSongs.Columns["PLAYS"].HeaderText = "Reproducciones";
                    dgvSongs.Columns["PLAYS"].FillWeight = 10;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar canciones:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSongs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                PlaySelectedSong();
            }
        }

        private void PlaySelectedSong()
        {
            if (dgvSongs.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvSongs.SelectedRows[0];

                currentSongId = Convert.ToInt32(row.Cells["ID_SONG"].Value);
                string songName = row.Cells["SONG_NAME"].Value.ToString();
                currentSongPath = row.Cells["SONG_PATH"].Value.ToString();

                // Convertir ruta relativa a absoluta
                currentSongPath = currentSongPath.Replace("~/", AppDomain.CurrentDomain.BaseDirectory);

                if (File.Exists(currentSongPath))
                {
                    try
                    {
                        if (soundPlayer != null)
                        {
                            soundPlayer.Stop();
                        }

                        soundPlayer = new System.Media.SoundPlayer(currentSongPath);
                        soundPlayer.Play();

                        isPlaying = true;
                        btnPlayPause.Text = "⏸";
                        lblNowPlaying.Text = "Reproduciendo ahora";
                        lblSongName.Text = songName;

                        // Incrementar contador de reproducciones
                        DatabaseHelper.IncrementPlayCount(currentSongId);

                        // Recargar para mostrar actualización
                        LoadSongs();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al reproducir:\n{ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("No se encontró el archivo de audio",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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
            else
            {
                MessageBox.Show("Selecciona una canción primero", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPrevious_Click(object sender, EventArgs e)
        {
            if (dgvSongs.SelectedRows.Count > 0)
            {
                int currentIndex = dgvSongs.SelectedRows[0].Index;
                if (currentIndex > 0)
                {
                    dgvSongs.ClearSelection();
                    dgvSongs.Rows[currentIndex - 1].Selected = true;
                    PlaySelectedSong();
                }
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (dgvSongs.SelectedRows.Count > 0)
            {
                int currentIndex = dgvSongs.SelectedRows[0].Index;
                if (currentIndex < dgvSongs.Rows.Count - 1)
                {
                    dgvSongs.ClearSelection();
                    dgvSongs.Rows[currentIndex + 1].Selected = true;
                    PlaySelectedSong();
                }
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "¿Estás seguro de que deseas cerrar sesión?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Detener reproducción
                if (soundPlayer != null)
                {
                    soundPlayer.Stop();
                    soundPlayer.Dispose();
                }

                SessionManager.EndSession();

                // Abrir login
                FrmLogin frmLogin = new FrmLogin();
                frmLogin.Show();
                this.Close();
            }
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            // Ya estamos en home
            MessageBox.Show("Ya estás en la página principal", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Función de búsqueda - Próximamente", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLibrary_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Biblioteca - Próximamente", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnPlaylists_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Playlists - Próximamente", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            // Limpiar recursos
            if (soundPlayer != null)
            {
                soundPlayer.Stop();
                soundPlayer.Dispose();
            }
        }
    }
}