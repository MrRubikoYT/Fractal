using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fractal
{
    public partial class Form1 : Form
    {
        private Graphics g;
        private Pen p;

        public Form1()
        {
            InitializeComponent();
        }

        private void Draw (int x, int y, int size) 
        {
            int iter = 3, a = 3;
            int r1, r2;

            if(size > 1)
            {
                r1 = (int)Math.Round(size / (a * 1.0));
                r2 = (int)Math.Round(size * (a - 1.0) / a);
                Draw(x, y, r1);
                for (int i = 1; i <= iter; i++)
                {
                    Draw(x - (int)Math.Round(r2 * Math.Sin(2 * Math.PI / iter * i)), y + (int)Math.Round(r2 * Math.Cos(2 * Math.PI / iter * i)), r1);
                }
            }
            g.DrawEllipse(p, x - size, y - size, 2 * size, 2 * size);
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            g = picture_box.CreateGraphics();
            p = new Pen(Color.Plum);
            g.FillRectangle(Brushes.Black, 0, 0, picture_box.Width, picture_box.Height);
            Draw(260, 255, 250);
        }
    }
}
