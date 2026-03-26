using System.Windows.Media;
using System.Windows.Controls;

namespace FigureLibrary
{
	public static class Init
	{
		public static Pen Pen = new Pen(Brushes.Black, 2);
		public static Image DrawingImage { get; set; } = null!;
	}
}