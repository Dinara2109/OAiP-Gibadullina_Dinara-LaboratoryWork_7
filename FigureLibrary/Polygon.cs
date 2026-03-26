using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;

namespace FigureLibrary
{
	public class Polygon : Figure
	{
		public List<Point> Points { get; set; }

		public Polygon(List<Point> points)
		{
			Points = new List<Point>(points);

			double minX = double.MaxValue, minY = double.MaxValue;
			double maxX = double.MinValue, maxY = double.MinValue;

			foreach (var p in Points)
			{
				if (p.X < minX) minX = p.X;
				if (p.Y < minY) minY = p.Y;
				if (p.X > maxX) maxX = p.X;
				if (p.Y > maxY) maxY = p.Y;
			}

			X = (int)minX;
			Y = (int)minY;
			Width = (int)(maxX - minX);
			Height = (int)(maxY - minY);
		}

		public override void Draw(DrawingContext dc)
		{
			var geom = new StreamGeometry();
			using (var ctx = geom.Open())
			{
				ctx.BeginFigure(Points[0], true, true);
				ctx.PolyLineTo(Points.ToArray(), true, false);
			}
			dc.DrawGeometry(Brushes.Orange, Init.Pen, geom);
		}

		public override void Move(int dx, int dy)
		{
			int newX = X + dx;
			int newY = Y + dy;

			if (newX < 0)
			{
				System.Windows.MessageBox.Show("Нельзя переместить влево - выход за левую границу!");
				return;
			}
			if (newY < 0)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вверх - выход за верхнюю границу!");
				return;
			}
			if (newX + Width > 1000)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вправо - выход за правую границу!");
				return;
			}
			if (newY + Height > 700)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вниз - выход за нижнюю границу!");
				return;
			}

			X = newX;
			Y = newY;

			for (int i = 0; i < Points.Count; i++)
			{
				Points[i] = new Point(Points[i].X + dx, Points[i].Y + dy);
			}
		}
	}
}