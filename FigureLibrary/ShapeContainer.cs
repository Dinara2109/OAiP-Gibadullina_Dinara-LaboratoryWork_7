using System.Collections.Generic;

namespace FigureLibrary
{
	public static class ShapeContainer
	{
		public static List<Figure> FigureList { get; } = new List<Figure>();

		public static void Add(Figure f)
		{
			FigureList.Add(f);
		}

		public static void Remove(Figure f)
		{
			FigureList.Remove(f);
		}
	}
}