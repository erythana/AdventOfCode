using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AdventOfCodeLib;
using AdventOfCodeLib.Attributes;
using AdventOfCodeLib.Extensions;
using AdventOfCodePuzzles.Models;

namespace AdventOfCodePuzzles.Puzzles._2025
{
    [PuzzleType("Puzzle 4", 2025, 4)]
    public class AdventOfCode2025Puzzle4 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;
            var grid = input
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .CreateGrid2D(c => c);

            for (var y = 0; y < grid.Count; y++)
            {
                for (var x = 0; x < grid[y].Count; x++)
                {
                    if (grid[y][x] == '.')
                        continue;

                    var adjacents = DiscoverGridAdjacents(grid, x, y).Count(IsPaperRoll) - 1;
                    if (adjacents < 4)
                        result++;
                }
            }

            return result;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0;
            var grid = input
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .CreateGrid2D(c => c);

            var removeableRolls = new HashSet<(int X, int Y)>();

            do
            {
                ResetGridRolls(grid, removeableRolls);
                removeableRolls.Clear();

                for (var y = 0; y < grid.Count; y++)
                {
                    for (var x = 0; x < grid[y].Count; x++)
                    {
                        if (grid[y][x] == '.')
                            continue;

                        var discoveredPaperRolls = GetAdjacentCoordinatesByMatch(grid, x, y, IsPaperRoll).ToList();
                        if (discoveredPaperRolls.Count(r => IsPaperRoll(grid[r.Y][r.X])) < 4)
                        {
                            removeableRolls.Add((x, y));
                            result++;
                        }
                    }
                }
            } while (removeableRolls.Count > 0);

            return result;
        }

        private static void ResetGridRolls(List<List<char>> grid, IEnumerable<(int X, int Y)> removeableRolls)
        {
            foreach (var rollCoordinate in removeableRolls)
                grid[rollCoordinate.Y][rollCoordinate.X] = '.';
        }

        private static bool IsPaperRoll(char currentChar) => currentChar == '@';

        private IEnumerable<char> DiscoverGridAdjacents(List<List<char>> grid, int x, int y)
        {
            for (var tempY = y - 1; tempY <= y + 1; tempY++)
            {
                for (var tempX = x - 1; tempX <= x + 1; tempX++)
                {
                    if (grid.IsWithinBounds(tempX, tempY))
                        yield return grid[tempY][tempX];
                }
            }
        }

        private IEnumerable<(int X, int Y)> GetAdjacentCoordinatesByMatch(List<List<char>> grid, int x, int y,
            Predicate<char> match)
        {
            for (var tempY = y - 1; tempY <= y + 1; tempY++)
            {
                for (var tempX = x - 1; tempX <= x + 1; tempX++)
                {
                    if (tempX == x && tempY == y)
                        continue;
                    if (grid.IsWithinBounds(tempX, tempY) && match(grid[tempY][tempX]))
                        yield return (tempX, tempY);
                }
            }
        }
    }
}