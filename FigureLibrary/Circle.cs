using System.Windows;
using System.Windows.Media;

namespace FigureLibrary
{
	public class Circle : Figure
	{
		public int Radius { get; set; }

		public Circle(int x, int y, int r)
		{
			X = x - r;
			Y = y - r;
			Radius = r;
			Width = r * 2;
			Height = r * 2;
		}

		public override void Draw(DrawingContext dc)
		{
			dc.DrawEllipse(Brushes.Red, Init.Pen,
				new Point(X + Radius, Y + Radius), Radius, Radius);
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

		public void SetRadius(int newR)
		{
			if (newR <= 0)
			{
				System.Windows.MessageBox.Show("Радиус должен быть положительным!");
				return;
			}

			int newWidth = newR * 2;
			int newHeight = newR * 2;

			if (X + newWidth > 1000)
			{
				System.Windows.MessageBox.Show($"Слишком большой радиус! Максимум: {(1000 - X) / 2}");
				return;
			}
			if (Y + newHeight > 700)
			{
				System.Windows.MessageBox.Show($"Слишком большой радиус! Максимум: {(700 - Y) / 2}");
				return;
			}

			Radius = newR;
			Width = newWidth;
			Height = newHeight;
		}
	}
}