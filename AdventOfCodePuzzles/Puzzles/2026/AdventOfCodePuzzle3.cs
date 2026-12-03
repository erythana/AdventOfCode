using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Numerics;
using AdventOfCodeLib.Attributes;
using AdventOfCodePuzzles.Models;
using AdventOfCodeLib.Extensions;

namespace AdventOfCodePuzzles.Puzzles._2026
{
    [PuzzleType("Puzzle 3", 2026, 3)]
    public class AdventOfCode2026Puzzle3 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;

            var grid = input.RemoveWhitespaces().CreateGrid2D(c => c);
            for (var y = 0; y < grid.Count; y++)
            for (var x = 0; x < grid[y].Count; x++)
                if (grid[y][x] == '#')
                    Explore(grid, x, y);

            void Explore(List<List<char>> grid, int x, int y)
            {
                var expander = 1;
                var currentPosition = new Point(x, y);
                
                while (grid.IsWithinBounds(currentPosition with
                       {
                           X = currentPosition.X + expander, Y = currentPosition.Y + expander
                       }))
                {
                    var topRight = new Point(currentPosition.X + expander, y);
                    var bottomLeft = new Point(x, currentPosition.Y + expander);
                    var bottomRight = new Point(currentPosition.X + expander, currentPosition.Y + expander);

                    if (grid.At(currentPosition) is '#' && grid.At(topRight) is '#' && grid.At(bottomLeft) is '#' &&
                        grid.At(bottomRight) is '#')
                        result++;

                    expander++;
                }
            }

            return result;
        }
        
        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0;

            var grid = input.RemoveWhitespaces().CreateGrid2D(c => c);
            for (var y = 0; y < grid.Count; y++)
            for (var x = 0; x < grid[y].Count; x++)
                if (grid[y][x] == '#')
                    result += Explore(grid, x, y);

            return result;
        }
        
        private int Explore(List<List<char>> grid, int x, int y)
        {
            var result = 0;
            var expander = 0;
            var currentPosition = new Point(x, y);
                
            while (expander <= grid.Count)
            {
                var rotationCounter = 0;
                var surroundingPoints = StepExpand((currentPosition, currentPosition with { X = currentPosition.X + expander}, currentPosition with { X = currentPosition.X + expander, Y = currentPosition.Y + expander}, currentPosition with { Y = currentPosition.Y + expander}));

                if (AllPointsHit(grid, surroundingPoints))
                    result++;

                while (rotationCounter < expander)
                {
                    surroundingPoints = StepRotate(surroundingPoints);
                    if (AllPointsHit(grid, surroundingPoints))
                        result++;

                    rotationCounter++;
                }
                    
                expander++;
            }

            return result;
        }

        private bool AllPointsHit(List<List<char>> grid, IEnumerable<Point> points) => points.All(p => grid.IsWithinBounds(p) && grid.At(p) is '#');

        private bool AllPointsHit(List<List<char>> grid,
            (Point topLeft, Point topRight, Point bottomRight, Point bottomLeft) input) => AllPointsHit(grid, [input.topLeft, input.topRight, input.bottomRight, input.bottomLeft]);

        private (Point topLeft,  Point topRight, Point bottomRight, Point bottomLeft) StepRotate((Point topLeft,  Point topRight, Point bottomRight, Point bottomLeft) input)
        {
            var (topLeft, topRight, bottomRight, bottomLeft) = input;
            
            return 
                (topLeft,
                topRight: topRight with {X = topRight.X - 1, Y = topRight.Y + 1},
                bottomRight: bottomRight with {X = bottomRight.X - 2, Y = bottomRight.Y},
                bottomLeft: bottomLeft with {X = bottomLeft.X - 1, Y = bottomLeft.Y - 1});
        }
        
        private (Point topLeft,  Point topRight, Point bottomRight, Point bottomLeft) StepExpand((Point topLeft,  Point topRight, Point bottomRight, Point bottomLeft) input)
        {
            var (topLeft, topRight, bottomRight, bottomLeft) = input;
            
            return 
                (topLeft ,
                    topRight: topRight with {X = topRight.X + 1},
                    bottomRight: bottomRight with {X = bottomRight.X + 1, Y = bottomRight.Y + 1},
                    bottomLeft: bottomLeft with {Y = bottomLeft.Y + 1});
        }
    }
}