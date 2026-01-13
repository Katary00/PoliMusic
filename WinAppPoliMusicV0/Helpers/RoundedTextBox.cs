using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinAppPoliMusicV0.Controls
{
    /// <summary>
    /// TextBox personalizado con bordes redondeados
    /// </summary>
    public class RoundedTextBox : UserControl
    {
        private TextBox textBox;
        private int borderRadius = 10;
        private Color borderColor = Color.FromArgb(30, 215, 96);
        private int borderSize = 2;
        private bool isFocused = false;

        public RoundedTextBox()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // TextBox interno
            textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(10, 10),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            textBox.GotFocus += (s, e) =>
            {
                isFocused = true;
                this.Invalidate();
            };

            textBox.LostFocus += (s, e) =>
            {
                isFocused = false;
                this.Invalidate();
            };

            this.Controls.Add(textBox);
            this.BackColor = Color.FromArgb(40, 40, 40);
            this.Size = new Size(300, 40);
            this.Padding = new Padding(10, 10, 10, 10);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Crear path redondeado
            GraphicsPath path = GetRoundedRectangle(this.ClientRectangle, borderRadius);

            // Dibujar fondo
            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            // Dibujar borde
            Color currentBorderColor = isFocused ? borderColor : Color.FromArgb(60, 60, 60);
            using (Pen pen = new Pen(currentBorderColor, borderSize))
            {
                e.Graphics.DrawPath(pen, path);
            }

            this.Region = new Region(path);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (textBox != null)
            {
                textBox.Width = this.Width - 20;
                textBox.Location = new Point(10, (this.Height - textBox.Height) / 2);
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

        // Propiedades públicas
        public string TextValue
        {
            get => textBox.Text;
            set => textBox.Text = value;
        }

        public bool UseSystemPasswordChar
        {
            get => textBox.UseSystemPasswordChar;
            set => textBox.UseSystemPasswordChar = value;
        }

        public char PasswordChar
        {
            get => textBox.PasswordChar;
            set => textBox.PasswordChar = value;
        }

        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }

        public Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        public int BorderSize
        {
            get => borderSize;
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }

        public override Font Font
        {
            get => textBox.Font;
            set => textBox.Font = value;
        }

        public override Color ForeColor
        {
            get => textBox.ForeColor;
            set => textBox.ForeColor = value;
        }
    }
}