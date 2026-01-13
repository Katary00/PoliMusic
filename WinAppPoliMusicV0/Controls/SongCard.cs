using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinAppPoliMusicV0.Controls
{
    /// <summary>
    /// Control personalizado para mostrar una canción como tarjeta
    /// </summary>
    public class SongCard : UserControl
    {
        private Panel pnlMain;
        private PictureBox picAlbum;
        private Label lblSongName;
        private Label lblArtist;
        private Button btnPlay;

        public int SongId { get; set; }
        public string SongName { get; set; }
        public string Artist { get; set; }
        public string FilePath { get; set; }
        public int Plays { get; set; }

        public event EventHandler PlayClicked;

        public SongCard()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Size = new Size(200, 250);
            this.BackColor = Color.Transparent;

            // Panel principal con fondo
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(40, 40, 40),
                Padding = new Padding(15)
            };
            pnlMain.Paint += PnlMain_Paint;
            pnlMain.MouseEnter += Control_MouseEnter;
            pnlMain.MouseLeave += Control_MouseLeave;

            // Imagen del álbum
            picAlbum = new PictureBox
            {
                Size = new Size(170, 170),
                Location = new Point(15, 15),
                BackColor = Color.FromArgb(60, 60, 60),
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            picAlbum.Paint += PicAlbum_Paint;
            picAlbum.MouseEnter += Control_MouseEnter;
            picAlbum.MouseLeave += Control_MouseLeave;

            // Nombre de la canción
            lblSongName = new Label
            {
                Location = new Point(15, 195),
                Size = new Size(170, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = "Song Name",
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblSongName.MouseEnter += Control_MouseEnter;
            lblSongName.MouseLeave += Control_MouseLeave;

            // Artista
            lblArtist = new Label
            {
                Location = new Point(15, 215),
                Size = new Size(170, 18),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(179, 179, 179),
                Text = "Artist",
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblArtist.MouseEnter += Control_MouseEnter;
            lblArtist.MouseLeave += Control_MouseLeave;

            // Botón de reproducción
            btnPlay = new Button
            {
                Size = new Size(50, 50),
                Location = new Point(125, 120),
                BackColor = Color.FromArgb(30, 215, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Text = "▶",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.Click += BtnPlay_Click;
            btnPlay.Paint += BtnPlay_Paint;
            btnPlay.MouseEnter += BtnPlay_MouseEnter;
            btnPlay.MouseLeave += BtnPlay_MouseLeave;

            pnlMain.Controls.AddRange(new Control[] {
                picAlbum, lblSongName, lblArtist, btnPlay
            });

            this.Controls.Add(pnlMain);
        }

        private void PnlMain_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = GetRoundedRectangle(pnlMain.ClientRectangle, 12);
            pnlMain.Region = new Region(path);
        }

        private void PicAlbum_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = GetRoundedRectangle(picAlbum.ClientRectangle, 8);
            picAlbum.Region = new Region(path);

            // Dibujar nota musical
            if (picAlbum.Image == null)
            {
                using (Pen pen = new Pen(Color.FromArgb(100, 100, 100), 3))
                {
                    e.Graphics.DrawEllipse(pen, 60, 100, 30, 30);
                    e.Graphics.DrawLine(pen, 90, 115, 90, 70);
                    e.Graphics.DrawLine(pen, 90, 70, 110, 80);
                }
            }
        }

        private void BtnPlay_Paint(object sender, PaintEventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, btnPlay.Width, btnPlay.Height);
            btnPlay.Region = new Region(path);
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            PlayClicked?.Invoke(this, EventArgs.Empty);
        }

        private void Control_MouseEnter(object sender, EventArgs e)
        {
            pnlMain.BackColor = Color.FromArgb(50, 50, 50);
            btnPlay.Visible = true;
        }

        private void Control_MouseLeave(object sender, EventArgs e)
        {
            if (!pnlMain.ClientRectangle.Contains(pnlMain.PointToClient(Cursor.Position)))
            {
                pnlMain.BackColor = Color.FromArgb(40, 40, 40);
                btnPlay.Visible = false;
            }
        }

        private void BtnPlay_MouseEnter(object sender, EventArgs e)
        {
            btnPlay.BackColor = Color.FromArgb(40, 225, 106);
        }

        private void BtnPlay_MouseLeave(object sender, EventArgs e)
        {
            btnPlay.BackColor = Color.FromArgb(30, 215, 96);
        }

        public void SetSongInfo(int id, string name, string artist, string path, int plays)
        {
            SongId = id;
            SongName = name;
            Artist = artist;
            FilePath = path;
            Plays = plays;

            lblSongName.Text = name.Length > 20 ? name.Substring(0, 17) + "..." : name;
            lblArtist.Text = $"{plays} reproducciones";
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
    }
}