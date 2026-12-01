using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AdventOfCodeLib.Attributes;
using AdventOfCodePuzzles.Models;
using AdventOfCodeLib.Extensions;

namespace AdventOfCodePuzzles.Puzzles._2026
{
    [PuzzleType("Puzzle 1", 2026, 1)]
    public class AdventOfCode2026Puzzle1 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var resultDict = new Dictionary<long, int>();
            
            foreach (var line in input)
            {
                var number = line.ExtractNumber();
                if (!resultDict.TryAdd(number, 1))
                    resultDict[number] += 1;
            }

            return resultDict
                .OrderByDescending(x => x.Value)
                .Where(x => x.Key > 0)
                .Take(3)
                .Select(x => x.Key)
                .Aggregate((x, y) => x * y);
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var resultDict = new Dictionary<long, int>();
            
            foreach (var line in input)
            {
                var number = line.ExtractNumber();
                if (!resultDict.TryAdd(number, 1))
                    resultDict[number] += 1;
            }

            return resultDict
                .OrderBy(x => x.Value)
                .Where(x => x.Key > 0)
                .Take(3)
                .Select(x => x.Key)
                .Aggregate((x, y) => x * y);
        }
    }
}