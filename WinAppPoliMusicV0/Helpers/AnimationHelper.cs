using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinAppPoliMusicV0.Helpers
{
    /// <summary>
    /// Helper para animaciones suaves en controles
    /// </summary>
    public static class AnimationHelper
    {
        /// <summary>
        /// Anima el fade in de un control
        /// </summary>
        public static async void FadeIn(Control control, int duration = 500)
        {
            control.Visible = true;
            int steps = 50;
            int stepTime = duration / steps;

            for (int i = 0; i <= steps; i++)
            {
                double opacity = (double)i / steps;
                SetControlOpacity(control, opacity);
                await System.Threading.Tasks.Task.Delay(stepTime);
            }
        }

        /// <summary>
        /// Anima el fade out de un control
        /// </summary>
        public static async void FadeOut(Control control, int duration = 500)
        {
            int steps = 50;
            int stepTime = duration / steps;

            for (int i = steps; i >= 0; i--)
            {
                double opacity = (double)i / steps;
                SetControlOpacity(control, opacity);
                await System.Threading.Tasks.Task.Delay(stepTime);
            }
            control.Visible = false;
        }

        /// <summary>
        /// Establece la opacidad de un control (simulada)
        /// </summary>
        private static void SetControlOpacity(Control control, double opacity)
        {
            // Para simular opacidad, mezclamos el color con el fondo
            if (control is Label label)
            {
                int alpha = (int)(opacity * 255);
                Color original = label.Tag as Color? ?? label.ForeColor;
                label.ForeColor = Color.FromArgb(alpha, original);
            }
            else if (control is Panel panel)
            {
                int alpha = (int)(opacity * 255);
                Color original = panel.Tag as Color? ?? panel.BackColor;
                panel.BackColor = Color.FromArgb(alpha, original);
            }
        }

        /// <summary>
        /// Anima el movimiento de un control
        /// </summary>
        public static async void SlideIn(Control control, Direction direction, int distance = 50, int duration = 500)
        {
            Point startPos = control.Location;
            Point endPos = control.Location;

            switch (direction)
            {
                case Direction.Left:
                    startPos.X += distance;
                    break;
                case Direction.Right:
                    startPos.X -= distance;
                    break;
                case Direction.Up:
                    startPos.Y += distance;
                    break;
                case Direction.Down:
                    startPos.Y -= distance;
                    break;
            }

            control.Location = startPos;
            control.Visible = true;

            int steps = 50;
            int stepTime = duration / steps;

            for (int i = 0; i <= steps; i++)
            {
                double progress = (double)i / steps;
                int x = (int)(startPos.X + (endPos.X - startPos.X) * progress);
                int y = (int)(startPos.Y + (endPos.Y - startPos.Y) * progress);
                control.Location = new Point(x, y);
                await System.Threading.Tasks.Task.Delay(stepTime);
            }
        }

        /// <summary>
        /// Efecto de shake para errores
        /// </summary>
        public static async void Shake(Control control, int intensity = 5, int duration = 400)
        {
            Point originalPos = control.Location;
            int shakes = 8;
            int stepTime = duration / shakes;

            for (int i = 0; i < shakes; i++)
            {
                int offsetX = (i % 2 == 0) ? intensity : -intensity;
                control.Location = new Point(originalPos.X + offsetX, originalPos.Y);
                await System.Threading.Tasks.Task.Delay(stepTime);
            }

            control.Location = originalPos;
        }

        /// <summary>
        /// Efecto de pulse (escala)
        /// </summary>
        public static async void Pulse(Control control, int duration = 300)
        {
            Size originalSize = control.Size;
            Point originalLocation = control.Location;

            int steps = 20;
            int stepTime = duration / (steps * 2);
            int maxIncrease = 10;

            // Expandir
            for (int i = 0; i <= steps; i++)
            {
                double progress = (double)i / steps;
                int increase = (int)(maxIncrease * progress);
                control.Size = new Size(originalSize.Width + increase, originalSize.Height + increase);
                control.Location = new Point(originalLocation.X - increase / 2, originalLocation.Y - increase / 2);
                await System.Threading.Tasks.Task.Delay(stepTime);
            }

            // Contraer
            for (int i = steps; i >= 0; i--)
            {
                double progress = (double)i / steps;
                int increase = (int)(maxIncrease * progress);
                control.Size = new Size(originalSize.Width + increase, originalSize.Height + increase);
                control.Location = new Point(originalLocation.X - increase / 2, originalLocation.Y - increase / 2);
                await System.Threading.Tasks.Task.Delay(stepTime);
            }
        }

        public enum Direction
        {
            Left,
            Right,
            Up,
            Down
        }
    }
}