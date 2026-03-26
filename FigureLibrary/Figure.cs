using System.Windows.Media;

namespace FigureLibrary
{
	public abstract class Figure
	{
		public int X { get; set; }
		public int Y { get; set; }
		public int Width { get; set; }
		public int Height { get; set; }

		public abstract void Draw(DrawingContext dc);
		public abstract void Move(int dx, int dy);
	}
}