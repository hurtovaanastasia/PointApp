using System;
using System.Windows.Forms;

namespace PointApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Point point1 = new Point(10, 20);
            Point point2 = new Point(5, 7);

            (int x, int y) = point1;
            listBoxPoints.Items.Add($"Точка 1: X = {x}, Y = {y}");

            (_, int y2) = point2;
            listBoxPoints.Items.Add($"Точка 2: Y = {y2}");
        }

        public class Point
        {
            public int X = 0;
            public int Y = 0;

            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }

            public void Deconstruct(out int x, out int y)
            {
                x = X;
                y = Y;
            }
        }
    }
}