using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using WinAppPoliMusicV0.Helpers;

namespace WinAppPoliMusicV0.Forms
{
    public partial class FrmLogin : Form
    {
        // Controles personalizados
        private Panel pnlMain;
        private Panel pnlLogin;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblUsername;
        private Label lblPassword;
        private PictureBox picLogo;
        private Label lblError;

        public FrmLogin()
        {
            InitializeComponent();
            CustomizeForm();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.ClientSize = new Size(1000, 600);
            this.Text = "PoliMusic - Iniciar Sesión";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Font = new Font("Segoe UI", 10F);

            // Panel principal con gradiente
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            pnlMain.Paint += PnlMain_Paint;

            // Panel de login (centro)
            pnlLogin = new Panel
            {
                Size = new Size(400, 500),
                Location = new Point(300, 50),
                BackColor = Color.FromArgb(200, 28, 28, 28)
            };
            pnlLogin.Paint += PnlLogin_Paint;

            // Logo/Icono
            picLogo = new PictureBox
            {
                Size = new Size(80, 80),
                Location = new Point(160, 30),
                BackColor = Color.FromArgb(30, 215, 96),
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            picLogo.Paint += PicLogo_Paint;

            // Título
            lblTitle = new Label
            {
                Text = "PoliMusic",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(120, 120)
            };

            // Subtítulo
            lblSubtitle = new Label
            {
                Text = "Inicia sesión para continuar",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(105, 160)
            };

            // Label Usuario
            lblUsername = new Label
            {
                Text = "Usuario",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 210)
            };

            // TextBox Usuario
            txtUsername = new TextBox
            {
                Size = new Size(300, 35),
                Location = new Point(50, 235),
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Text = ""
            };

            // Label Contraseña
            lblPassword = new Label
            {
                Text = "Contraseña",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 290)
            };

            // TextBox Contraseña
            txtPassword = new TextBox
            {
                Size = new Size(300, 35),
                Location = new Point(50, 315),
                Font = new Font("Segoe UI", 12F),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                UseSystemPasswordChar = true,
                Text = ""
            };

            // Label Error
            lblError = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(255, 100, 100),
                AutoSize = false,
                Size = new Size(300, 30),
                Location = new Point(50, 360),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            // Botón Iniciar Sesión
            btnLogin = new Button
            {
                Text = "INICIAR SESIÓN",
                Size = new Size(300, 45),
                Location = new Point(50, 400),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(30, 215, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += BtnLogin_MouseEnter;
            btnLogin.MouseLeave += BtnLogin_MouseLeave;
            btnLogin.Paint += BtnLogin_Paint;

            // Botón Salir
            btnExit = new Button
            {
                Text = "✕",
                Size = new Size(40, 40),
                Location = new Point(940, 10),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(179, 179, 179),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += BtnExit_Click;
            btnExit.MouseEnter += BtnExit_MouseEnter;
            btnExit.MouseLeave += BtnExit_MouseLeave;

            // Agregar controles al panel de login
            pnlLogin.Controls.Add(picLogo);
            pnlLogin.Controls.Add(lblTitle);
            pnlLogin.Controls.Add(lblSubtitle);
            pnlLogin.Controls.Add(lblUsername);
            pnlLogin.Controls.Add(txtUsername);
            pnlLogin.Controls.Add(lblPassword);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(lblError);
            pnlLogin.Controls.Add(btnLogin);

            // Agregar controles al panel principal
            pnlMain.Controls.Add(pnlLogin);
            pnlMain.Controls.Add(btnExit);

            // Agregar panel principal al formulario
            this.Controls.Add(pnlMain);

            // Eventos
            txtPassword.KeyPress += TxtPassword_KeyPress;

            this.ResumeLayout(false);
        }

        private void CustomizeForm()
        {
            // Hacer el formulario arrastrable
            this.MouseDown += Form_MouseDown;
            pnlMain.MouseDown += Form_MouseDown;
            lblTitle.MouseDown += Form_MouseDown;
            lblSubtitle.MouseDown += Form_MouseDown;
        }

        // Gradiente del fondo
        private void PnlMain_Paint(object sender, PaintEventArgs e)
        {
            LinearGradientBrush brush = new LinearGradientBrush(
                pnlMain.ClientRectangle,
                Color.FromArgb(18, 18, 18),
                Color.FromArgb(40, 40, 40),
                45F);
            e.Graphics.FillRectangle(brush, pnlMain.ClientRectangle);
        }

        // Bordes redondeados del panel de login
        private void PnlLogin_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = GetRoundedRectangle(pnlLogin.ClientRectangle, 20);
            pnlLogin.Region = new Region(path);
        }

        // Logo circular
        private void PicLogo_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, picLogo.Width, picLogo.Height);
            picLogo.Region = new Region(path);

            // Dibujar icono de música
            using (Pen pen = new Pen(Color.White, 3))
            {
                e.Graphics.DrawEllipse(pen, 30, 40, 20, 20);
                e.Graphics.DrawLine(pen, 50, 50, 50, 25);
                e.Graphics.DrawLine(pen, 50, 25, 60, 30);
            }
        }

        // Bordes redondeados del botón
        private void BtnLogin_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            GraphicsPath path = GetRoundedRectangle(btnLogin.ClientRectangle, 10);
            btnLogin.Region = new Region(path);
        }

        // Eventos de los botones
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                PerformLogin();
                e.Handled = true;
            }
        }

        // Efectos hover
        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(40, 225, 106);
        }

        private void BtnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(30, 215, 96);
        }

        private void BtnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.ForeColor = Color.White;
        }

        private void BtnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.ForeColor = Color.FromArgb(179, 179, 179);
        }

        // Lógica de login
        private void PerformLogin()
        {
            lblError.Visible = false;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Por favor, completa todos los campos");
                return;
            }

            // Deshabilitar botón durante la validación
            btnLogin.Enabled = false;
            btnLogin.Text = "VERIFICANDO...";

            try
            {
                int userId;
                string userType;

                if (DatabaseHelper.ValidateUser(username, password, out userId, out userType))
                {
                    // Login exitoso
                    SessionManager.StartSession(userId, username, userType);

                    // Abrir pantalla principal de música
                    this.Hide();
                    FrmSongs frmSongs = new FrmSongs();
                    frmSongs.FormClosed += (s, args) => this.Close();
                    frmSongs.Show();
                }
                else
                {
                    ShowError("Usuario o contraseña incorrectos");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error: {ex.Message}");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "INICIAR SESIÓN";
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        // Helpers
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

        // Arrastrar formulario
        private Point mouseDownPoint = Point.Empty;

        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownPoint = new Point(e.X, e.Y);
                ((Control)sender).MouseMove += Form_MouseMove;
                ((Control)sender).MouseUp += Form_MouseUp;
            }
        }

        private void Form_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDownPoint != Point.Empty)
            {
                Point currentPos = PointToScreen(e.Location);
                Location = new Point(currentPos.X - mouseDownPoint.X, currentPos.Y - mouseDownPoint.Y);
            }
        }

        private void Form_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDownPoint = Point.Empty;
            ((Control)sender).MouseMove -= Form_MouseMove;
            ((Control)sender).MouseUp -= Form_MouseUp;
        }
    }
}