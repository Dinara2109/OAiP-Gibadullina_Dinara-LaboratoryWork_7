using System.Windows;
using System.Windows.Media;

namespace FigureLibrary
{
	public class Ellipse : Figure
	{
		public Ellipse(int x, int y, int w, int h)
		{
			X = x;
			Y = y;
			Width = w;
			Height = h;
		}

		public override void Draw(DrawingContext dc)
		{
			double cx = X + Width / 2.0;
			double cy = Y + Height / 2.0;
			double rx = Width / 2.0;
			double ry = Height / 2.0;

			dc.DrawEllipse(Brushes.LightBlue, Init.Pen, new Point(cx, cy), rx, ry);
		}

		public override void Move(int dx, int dy)
		{
			int newX = X + dx;
			int newY = Y + dy;

			if (newX < 0)
			{
				System.Windows.MessageBox.Show("Нельзя переместить влево!");
				return;
			}
			if (newY < 0)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вверх!");
				return;
			}
			if (newX + Width > 1000)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вправо!");
				return;
			}
			if (newY + Height > 700)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вниз!");
				return;
			}

			X = newX;
			Y = newY;
		}
	}
}