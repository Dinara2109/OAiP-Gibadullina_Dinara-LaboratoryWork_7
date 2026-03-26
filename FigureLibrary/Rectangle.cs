using System.Windows;
using System.Windows.Media;

namespace FigureLibrary
{
	public class Rectangle : Figure
	{
		public Rectangle(int x, int y, int w, int h)
		{
			X = x;
			Y = y;
			Width = w;
			Height = h;
		}

		public override void Draw(DrawingContext dc)
		{
			dc.DrawRectangle(Brushes.Yellow, Init.Pen, new Rect(X, Y, Width, Height));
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

		public void SetSize(int newWidth, int newHeight)
		{
			if (newWidth <= 0 || newHeight <= 0)
			{
				System.Windows.MessageBox.Show("Ширина и высота должны быть положительными!");
				return;
			}

			if (X + newWidth > 1000)
			{
				System.Windows.MessageBox.Show($"Слишком большая ширина! Максимум: {1000 - X}");
				return;
			}

			if (Y + newHeight > 700)
			{
				System.Windows.MessageBox.Show($"Слишком большая высота! Максимум: {700 - Y}");
				return;
			}

			Width = newWidth;
			Height = newHeight;
		}
	}
}