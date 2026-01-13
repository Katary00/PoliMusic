using System;
using System.Drawing;
using System.Windows.Forms;
using WinAppPoliMusicV0.Helpers;

namespace WinAppPoliMusicV0.Forms
{
    public partial class FrmSong : Form
    {
        private Label lblWelcome;
        private Label lblUserInfo;
        private Button btnLogout;

        public FrmSong()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.ClientSize = new Size(1200, 700);
            this.Text = "PoliMusic - Biblioteca Musical";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Font = new Font("Segoe UI", 10F);

            // Label de bienvenida
            lblWelcome = new Label
            {
                Text = SessionManager.GetWelcomeMessage(),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(50, 30)
            };

            // Label de información del usuario
            lblUserInfo = new Label
            {
                Text = $"Usuario: {SessionManager.Username}\n" +
                       $"Tipo: {SessionManager.UserType}\n" +
                       $"Email: {SessionManager.Email}",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(179, 179, 179),
                AutoSize = true,
                Location = new Point(50, 80)
            };

            // Botón de cerrar sesión
            btnLogout = new Button
            {
                Text = "Cerrar Sesión",
                Size = new Size(150, 40),
                Location = new Point(50, 180),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(220, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            // Agregar controles
            this.Controls.Add(lblWelcome);
            this.Controls.Add(lblUserInfo);
            this.Controls.Add(btnLogout);

            this.ResumeLayout(false);
        }

        private void LoadUserInfo()
        {
            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show(
                    "No has iniciado sesión",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                this.Close();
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
                SessionManager.EndSession();

                // Mostrar login nuevamente
                FrmLogin frmLogin = new FrmLogin();
                frmLogin.Show();
                this.Close();
            }
        }
    }
}