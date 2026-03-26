using System.Windows;
using System.Windows.Media;

namespace FigureLibrary
{
	public class House : Figure
	{
		int stX, stY, stW, stH;
		int krX, krY, krW, krH;
		int dvX, dvY, dvW, dvH;
		int ok1X, ok1Y, ok2X, ok2Y, okR;

		public House(int x, int y, int w, int h)
		{
			X = x;
			Y = y;
			Width = w;
			Height = h;
			Pereschitat();
		}

		void Pereschitat()
		{
			int realWidth = Width - 50;
			int realHeight = Height - 50;

			int visotaSten = realHeight * 2 / 3;
			int visotaKryshi = realHeight - visotaSten;

			stX = X + 20;
			stY = Y - visotaSten;
			stW = realWidth;
			stH = visotaSten;

			krX = stX - 20;
			krY = stY;
			krW = realWidth + 40;
			krH = visotaKryshi;

			dvW = 30;
			dvH = 50;
			dvX = stX + (realWidth - dvW) / 2;
			dvY = Y - dvH;

			okR = 25;
			ok1X = stX + 10;
			ok2X = stX + realWidth - 35;
			ok1Y = stY + 15;
			ok2Y = stY + 15;
		}

		public override void Draw(DrawingContext dc)
		{
			dc.DrawRectangle(Brushes.Yellow, Init.Pen, new Rect(stX, stY, stW, stH));

			Point[] tochki = new Point[] {
				new Point(krX, krY),
				new Point(krX + krW, krY),
				new Point(krX + krW / 2, krY - krH)
			};
			var geom = new StreamGeometry();
			using (var context = geom.Open())
			{
				context.BeginFigure(tochki[0], true, true);
				context.PolyLineTo(tochki, true, false);
			}
			dc.DrawGeometry(Brushes.Red, Init.Pen, geom);

			dc.DrawRectangle(Brushes.Purple, Init.Pen, new Rect(dvX, dvY, dvW, dvH));

			dc.DrawRectangle(Brushes.LightBlue, Init.Pen, new Rect(ok1X, ok1Y, okR, okR));
			dc.DrawRectangle(Brushes.LightBlue, Init.Pen, new Rect(ok2X, ok2Y, okR, okR));
		}

		public override void Move(int dx, int dy)
		{
			int realWidth = Width - 50;
			int roofWidth = realWidth + 40;     
			int roofLeft = X;                     
			int roofRight = X + roofWidth;      

			int realHeight = Height - 50;
			int roofTop = Y - realHeight;        
			int bottom = Y;                      

			int newX = X + dx;
			int newY = Y + dy;

			int newRoofLeft = newX;
			int newRoofRight = newX + roofWidth;
			int newRoofTop = newY - realHeight;
			int newBottom = newY;

			if (newRoofLeft < 0)
			{
				System.Windows.MessageBox.Show("Нельзя переместить влево - крыша выйдет за левую границу!");
				return;
			}

			if (newRoofTop < 0)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вверх - крыша выйдет за верхнюю границу!");
				return;
			}

			if (newRoofRight > 1000)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вправо - крыша выйдет за правую границу!");
				return;
			}

			if (newBottom > 700)
			{
				System.Windows.MessageBox.Show("Нельзя переместить вниз - основание выйдет за нижнюю границу!");
				return;
			}

			X = newX;
			Y = newY;
			Pereschitat();
		}
	}
}