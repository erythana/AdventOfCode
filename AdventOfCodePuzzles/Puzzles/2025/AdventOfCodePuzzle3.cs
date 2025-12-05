using System.Collections.Generic;
using System.Linq;
using AdventOfCodeLib;
using AdventOfCodeLib.Attributes;
using AdventOfCodeLib.Extensions;
using AdventOfCodePuzzles.Models;

namespace AdventOfCodePuzzles.Puzzles._2025
{
    [PuzzleType("Puzzle 3", 2025, 3)]
    public class AdventOfCode2025Puzzle3 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;
            
            foreach (var line in input)
            {
                var joltageNumber = 11;
                for (var i = line.Length - 1; i >= 0; i--)
                {
                   var currentNumber = line[i].ToInt();
                     
                    
                }
            }
            
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            return null;
        }
    }
}