using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Lab23_Variant1
{
    public class MainForm : Form
    {
        private TextBox xBox, yBox, rBox;
        private Panel canvas;
        private double x0 = 0, y0 = 0, radius = 4;

        public MainForm()
        {
            Text = "Лабораторна робота 23. Варіант 1";
            Width = 840;
            Height = 620;
            xBox = AddInput("x0", "0", 20);
            yBox = AddInput("y0", "0", 60);
            rBox = AddInput("R", "4", 100);
            Button button = new Button();
            button.Text = "Побудувати";
            button.SetBounds(20, 140, 130, 32);
            button.Click += Button_Click;
            canvas = new Panel();
            canvas.BackColor = Color.White;
            canvas.BorderStyle = BorderStyle.FixedSingle;
            canvas.SetBounds(210, 20, 580, 520);
            canvas.Paint += Canvas_Paint;
            Controls.Add(button);
            Controls.Add(canvas);
        }

        private TextBox AddInput(string label, string value, int top)
        {
            Label l = new Label();
            l.Text = label;
            l.SetBounds(20, top + 3, 40, 22);
            TextBox box = new TextBox();
            box.Text = value;
            box.SetBounds(70, top, 100, 24);
            Controls.Add(l);
            Controls.Add(box);
            return box;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            try
            {
                x0 = Read(xBox);
                y0 = Read(yBox);
                radius = Read(rBox);
                canvas.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введіть правильні числові параметри.");
            }
        }

        private double Read(TextBox box)
        {
            return double.Parse(box.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
        }

        private void Canvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int cx = canvas.Width / 2;
            int cy = canvas.Height / 2;
            int scale = 45;
            Pen gridPen = new Pen(Color.Gainsboro);
            for (int x = cx; x < canvas.Width; x += scale) g.DrawLine(gridPen, x, 0, x, canvas.Height);
            for (int x = cx; x > 0; x -= scale) g.DrawLine(gridPen, x, 0, x, canvas.Height);
            for (int y = cy; y < canvas.Height; y += scale) g.DrawLine(gridPen, 0, y, canvas.Width, y);
            for (int y = cy; y > 0; y -= scale) g.DrawLine(gridPen, 0, y, canvas.Width, y);
            g.DrawLine(Pens.Black, 0, cy, canvas.Width, cy);
            g.DrawLine(Pens.Black, cx, 0, cx, canvas.Height);
            g.DrawString("X", Font, Brushes.Black, canvas.Width - 20, cy + 4);
            g.DrawString("Y", Font, Brushes.Black, cx + 4, 4);
            List<PointF> points = new List<PointF>();
            for (double t = 0; t <= Math.PI * 2 + 0.05; t += 0.05)
            {
                double x = x0 + radius * Math.Cos(t);
                double y = y0 + radius * Math.Sin(t);
                points.Add(new PointF((float)(cx + x * scale), (float)(cy - y * scale)));
            }
            if (points.Count > 1) g.DrawLines(new Pen(Color.Red, 2), points.ToArray());
        }
    }
}