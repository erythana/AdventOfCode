using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace AdventOfCodeLib.Extensions
{
    public static class AoCHelperExtensions
    {
        public static void ApplyActionToGrid<T>(this List<List<T>> grid, Action<T> action)
        {
            for (int y = 0; y < grid.Count; y++)
            for (int x = 0; x < grid[y].Count; x++)
                action(grid[y][x]);
        }

        public static List<List<T>> CreateGrid2D<T>(this IEnumerable<string> input, Func<char, T> converter)
        {
            return input.Select(x => x.Select(converter).ToList()).ToList();
        }

        public static IEnumerable<string> RemoveWhitespaces(this IEnumerable<string> input) =>
            input.Where(l => !string.IsNullOrWhiteSpace(l));

        public static T At<T>(this List<List<T>> array, Point point)
        {
            return array[point.Y][point.X];
        }

        public static bool IsWithinBounds<T>(this List<List<T>> input, int xPosition, int yPosition)
        {
            var yBoundary = input.Count;
            var xBoundary = input.Count != 0 ? input[0].Count : 0;

            return yPosition >= 0 &&
                   yPosition < yBoundary &&
                   xPosition >= 0 &&
                   xPosition < xBoundary;
        }
        
        public static bool IsWithinBounds<T>(this List<List<T>> input, Point position)
        {
            var yBoundary = input.Count;
            var xBoundary = input.Count != 0 ? input[0].Count : 0;

            return position.Y >= 0 &&
                   position.Y < yBoundary &&
                   position.X >= 0 &&
                   position.X < xBoundary;
        }

        public static bool IsDigit(this char character) => character >= 48 && character <= 57;

        public static int ToInt(this char character) => character - '0';

        public static long ExtractNumber(this string line)
        {
            long tempResult = 0;
            for (var i = 0; i < line.Length; i++)
            {
                if (line[i].IsDigit())
                    tempResult = tempResult * 10 + line[i].ToInt();
            }

            return tempResult;
        }
    }
}