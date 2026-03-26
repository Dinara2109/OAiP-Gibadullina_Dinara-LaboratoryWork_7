using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FigureLibrary;

namespace DrawingApp
{
	public partial class MainWindow : Window
	{
		RenderTargetBitmap bmp = null!;

		public MainWindow()
		{
			InitializeComponent();
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			try
			{
				Init.DrawingImage = drawingImage;

				bmp = new RenderTargetBitmap(1000, 700, 96, 96, PixelFormats.Pbgra32);
				drawingImage.Source = bmp;
				DrawAll();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка: " + ex.Message);
			}
		}

		void DrawAll()
		{
			try
			{
				var visual = new DrawingVisual();
				using (var dc = visual.RenderOpen())
				{
					foreach (var f in ShapeContainer.FigureList)
						f.Draw(dc);
				}
				bmp.Clear();
				bmp.Render(visual);
				listBox.ItemsSource = null;
				listBox.ItemsSource = ShapeContainer.FigureList;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка рисования: " + ex.Message);
			}
		}

		int? GetNumber(TextBox t)
		{
			if (int.TryParse(t.Text, out int n)) return n;
			MessageBox.Show("Ошибка ввода числа");
			return null;
		}

		bool CheckNewFigure(int x, int y, int w, int h)
		{
			if (x < 0)
			{
				MessageBox.Show($"Ошибка: X = {x} не может быть отрицательным!");
				return false;
			}
			if (y < 0)
			{
				MessageBox.Show($"Ошибка: Y = {y} не может быть отрицательным!");
				return false;
			}
			if (w <= 0)
			{
				MessageBox.Show($"Ошибка: Ширина = {w} должна быть положительной!");
				return false;
			}
			if (h <= 0)
			{
				MessageBox.Show($"Ошибка: Высота = {h} должна быть положительной!");
				return false;
			}
			if (x + w > 1000)
			{
				MessageBox.Show($"Ошибка: фигура выходит за правую границу! Максимальный X: {1000 - w}");
				return false;
			}
			if (y + h > 700)
			{
				MessageBox.Show($"Ошибка: фигура выходит за нижнюю границу! Максимальный Y: {700 - h}");
				return false;
			}
			return true;
		}

		private void BtnHouse_Click(object sender, RoutedEventArgs e)
		{
			var x = GetNumber(txtX);
			var y = GetNumber(txtY);
			var w = GetNumber(txtW);
			var h = GetNumber(txtH);

			if (x != null && y != null && w != null && h != null)
			{
				if (CheckNewFigure(x.Value, y.Value - h.Value, w.Value, h.Value))
				{
					ShapeContainer.Add(new House(x.Value, y.Value, w.Value, h.Value));
					DrawAll();
				}
			}
		}

		private void BtnRect_Click(object sender, RoutedEventArgs e)
		{
			var x = GetNumber(txtX);
			var y = GetNumber(txtY);
			var w = GetNumber(txtW);
			var h = GetNumber(txtH);

			if (x != null && y != null && w != null && h != null)
			{
				if (CheckNewFigure(x.Value, y.Value, w.Value, h.Value))
				{
					ShapeContainer.Add(new Rectangle(x.Value, y.Value, w.Value, h.Value));
					DrawAll();
				}
			}
		}

		private void BtnSquare_Click(object sender, RoutedEventArgs e)
		{
			var x = GetNumber(txtX);
			var y = GetNumber(txtY);
			var side = GetNumber(txtW);

			if (x != null && y != null && side != null)
			{
				if (CheckNewFigure(x.Value, y.Value, side.Value, side.Value))
				{
					ShapeContainer.Add(new Square(x.Value, y.Value, side.Value));
					DrawAll();
				}
			}
		}

		private void BtnEllipse_Click(object sender, RoutedEventArgs e)
		{
			var x = GetNumber(txtX);
			var y = GetNumber(txtY);
			var w = GetNumber(txtW);
			var h = GetNumber(txtH);

			if (x != null && y != null && w != null && h != null)
			{
				if (CheckNewFigure(x.Value, y.Value, w.Value, h.Value))
				{
					ShapeContainer.Add(new Ellipse(x.Value, y.Value, w.Value, h.Value));
					DrawAll();
				}
			}
		}

		private void BtnCircle_Click(object sender, RoutedEventArgs e)
		{
			var x = GetNumber(txtX);
			var y = GetNumber(txtY);
			var r = GetNumber(txtW);

			if (x != null && y != null && r != null)
			{
				if (x.Value < r.Value)
				{
					MessageBox.Show($"X = {x.Value} слишком маленький! Нужно X >= {r.Value}");
					return;
				}
				if (y.Value < r.Value)
				{
					MessageBox.Show($"Y = {y.Value} слишком маленький! Нужно Y >= {r.Value}");
					return;
				}
				if (x.Value + r.Value > 1000)
				{
					MessageBox.Show("Круг выходит за правую границу!");
					return;
				}
				if (y.Value + r.Value > 700)
				{
					MessageBox.Show("Круг выходит за нижнюю границу!");
					return;
				}

				ShapeContainer.Add(new Circle(x.Value, y.Value, r.Value));
				DrawAll();
			}
		}

		private void BtnTriangle_Click(object sender, RoutedEventArgs e)
		{
			var x1 = GetNumber(txtT1X);
			var y1 = GetNumber(txtT1Y);
			var x2 = GetNumber(txtT2X);
			var y2 = GetNumber(txtT2Y);
			var x3 = GetNumber(txtT3X);
			var y3 = GetNumber(txtT3Y);

			if (x1 != null && y1 != null && x2 != null && y2 != null && x3 != null && y3 != null)
			{
				if (x1 < 0 || x2 < 0 || x3 < 0 || y1 < 0 || y2 < 0 || y3 < 0)
				{
					MessageBox.Show("Координаты не могут быть отрицательными!");
					return;
				}

				Point p1 = new Point(x1.Value, y1.Value);
				Point p2 = new Point(x2.Value, y2.Value);
				Point p3 = new Point(x3.Value, y3.Value);

				Triangle tri = new Triangle(p1, p2, p3);

				if (tri.X < 0)
				{
					MessageBox.Show("Треугольник выходит за левую границу!");
					return;
				}
				if (tri.Y < 0)
				{
					MessageBox.Show("Треугольник выходит за верхнюю границу!");
					return;
				}
				if (tri.X + tri.Width > 1000)
				{
					MessageBox.Show("Треугольник выходит за правую границу!");
					return;
				}
				if (tri.Y + tri.Height > 700)
				{
					MessageBox.Show("Треугольник выходит за нижнюю границу!");
					return;
				}

				ShapeContainer.Add(tri);
				DrawAll();
			}
		}

		private void BtnPolygon_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				string[] pointPairs = txtPolyPoints.Text.Split(',');
				List<Point> points = new List<Point>();

				foreach (string pair in pointPairs)
				{
					string[] coords = pair.Trim().Split(' ');
					if (coords.Length == 2)
					{
						double x = double.Parse(coords[0]);
						double y = double.Parse(coords[1]);

						if (x < 0 || y < 0)
						{
							MessageBox.Show("Координаты не могут быть отрицательными!");
							return;
						}

						points.Add(new Point(x, y));
					}
				}

				if (points.Count >= 3)
				{
					Polygon poly = new Polygon(points);

					if (poly.X < 0)
					{
						MessageBox.Show("Многоугольник выходит за левую границу!");
						return;
					}
					if (poly.Y < 0)
					{
						MessageBox.Show("Многоугольник выходит за верхнюю границу!");
						return;
					}
					if (poly.X + poly.Width > 1000)
					{
						MessageBox.Show("Многоугольник выходит за правую границу!");
						return;
					}
					if (poly.Y + poly.Height > 700)
					{
						MessageBox.Show("Многоугольник выходит за нижнюю границу!");
						return;
					}

					ShapeContainer.Add(poly);
					DrawAll();
				}
				else
				{
					MessageBox.Show("Нужно минимум 3 точки!");
				}
			}
			catch
			{
				MessageBox.Show("Ошибка в формате точек! Используйте: X Y, X Y, X Y");
			}
		}

		private void BtnMove_Click(object sender, RoutedEventArgs e)
		{
			if (listBox.SelectedItem is Figure fig)
			{
				var deltaX = GetNumber(txtDeltaX);
				var deltaY = GetNumber(txtDeltaY);

				if (deltaX != null && deltaY != null)
				{
					fig.Move(deltaX.Value, deltaY.Value);
					DrawAll();
				}
			}
			else
			{
				MessageBox.Show("Выберите фигуру");
			}
		}

		private void BtnResizeRect_Click(object sender, RoutedEventArgs e)
		{
			if (listBox.SelectedItem is Rectangle rect)
			{
				var newW = GetNumber(txtNewWidth);
				var newH = GetNumber(txtNewHeight);

				if (newW != null && newH != null)
				{
					rect.SetSize(newW.Value, newH.Value);
					DrawAll();
				}
			}
			else
			{
				MessageBox.Show("Выберите прямоугольник в списке!");
			}
		}

		private void BtnResizeCircle_Click(object sender, RoutedEventArgs e)
		{
			if (listBox.SelectedItem is Circle circle)
			{
				var newR = GetNumber(txtNewRadius);

				if (newR != null)
				{
					circle.SetRadius(newR.Value);
					DrawAll();
				}
			}
			else
			{
				MessageBox.Show("Выберите круг в списке!");
			}
		}

		private void BtnDelete_Click(object sender, RoutedEventArgs e)
		{
			if (listBox.SelectedItem is Figure fig)
			{
				ShapeContainer.Remove(fig);
				DrawAll();
			}
		}
	}
}