using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinAppPoliMusicV0.Forms
{
    /// <summary>
    /// Splash Screen con animación de carga
    /// </summary>
    public partial class FrmSplash : Form
    {
        private System.Windows.Forms.Timer loadTimer;
        private int progress = 0;
        private Label lblAppName;
        private Label lblVersion;
        private Label lblLoading;
        private Panel pnlProgress;
        private Panel pnlProgressFill;

        public FrmSplash()
        {
            InitializeComponent();
            StartLoading();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.ClientSize = new Size(600, 400);
            this.Text = "PoliMusic";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.DoubleBuffered = true;

            // Logo/Icono grande
            PictureBox picLogo = new PictureBox
            {
                Size = new Size(120, 120),
                Location = new Point(240, 80),
                BackColor = Color.FromArgb(30, 215, 96),
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            picLogo.Paint += PicLogo_Paint;

            // Nombre de la aplicación
            lblAppName = new Label
            {
                Text = "PoliMusic",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(200, 220)
            };

            // Versión
            lblVersion = new Label
            {
                Text = "Versión 1.0",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(260, 270)
            };

            // Texto de carga
            lblLoading = new Label
            {
                Text = "Cargando...",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(255, 310)
            };

            // Barra de progreso - contenedor
            pnlProgress = new Panel
            {
                Size = new Size(400, 6),
                Location = new Point(100, 340),
                BackColor = Color.FromArgb(40, 40, 40)
            };
            pnlProgress.Paint += PnlProgress_Paint;

            // Barra de progreso - relleno
            pnlProgressFill = new Panel
            {
                Size = new Size(0, 6),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(30, 215, 96)
            };

            pnlProgress.Controls.Add(pnlProgressFill);

            // Timer de carga
            loadTimer = new System.Windows.Forms.Timer { Interval = 30 };
            loadTimer.Tick += LoadTimer_Tick;

            // Agregar controles
            this.Controls.Add(picLogo);
            this.Controls.Add(lblAppName);
            this.Controls.Add(lblVersion);
            this.Controls.Add(lblLoading);
            this.Controls.Add(pnlProgress);

            this.ResumeLayout(false);
        }

        private void PicLogo_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pic = sender as PictureBox;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pic.Width, pic.Height);
            pic.Region = new Region(path);

            // Icono de música más grande
            using (Pen pen = new Pen(Color.White, 4))
            {
                e.Graphics.DrawEllipse(pen, 45, 65, 30, 30);
                e.Graphics.DrawLine(pen, 75, 80, 75, 40);
                e.Graphics.DrawLine(pen, 75, 40, 90, 48);
            }
        }

        private void PnlProgress_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = GetRoundedRectangle(pnl.ClientRectangle, 3);
            pnl.Region = new Region(path);
        }

        private void StartLoading()
        {
            loadTimer.Start();
        }

        private void LoadTimer_Tick(object sender, EventArgs e)
        {
            progress += 2;

            // Actualizar barra de progreso
            pnlProgressFill.Width = (int)(pnlProgress.Width * (progress / 100.0));

            // Actualizar texto
            if (progress < 30)
                lblLoading.Text = "Inicializando...";
            else if (progress < 60)
                lblLoading.Text = "Conectando a base de datos...";
            else if (progress < 90)
                lblLoading.Text = "Cargando recursos...";
            else
                lblLoading.Text = "Casi listo...";

            // Cuando llegue a 100%
            if (progress >= 100)
            {
                loadTimer.Stop();

                // Pequeño delay antes de cerrar
                System.Threading.Tasks.Task.Delay(500).ContinueWith(_ =>
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        // Abrir formulario de login
                        FrmLogin frmLogin = new FrmLogin();
                        frmLogin.Show();
                        this.Hide();
                    });
                });
            }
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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Gradiente de fondo
            LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(18, 18, 18),
                Color.FromArgb(40, 40, 40),
                45F);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
    }
}