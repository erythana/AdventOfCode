using System.Collections.Generic;
using System.Linq;
using AdventOfCodeLib;
using AdventOfCodeLib.Attributes;
using AdventOfCodeLib.Extensions;
using AdventOfCodePuzzles.Models;

namespace AdventOfCodePuzzles.Puzzles._2025
{
    [PuzzleType("Puzzle 1", 2025, 1)]
    public class AdventOfCode2025Puzzle1 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;
            var currentCounter = 50L;

            foreach (var line in input.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                var number = line[1..].ExtractNumber();
                var directionModifier = line[0] == 'L' ? (100 - number) : number;
                currentCounter = (currentCounter + directionModifier) % 100;

                if (currentCounter == 0)
                    result++;
            }

            return result;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0L;
            var currentCounter = 50L;

            foreach (var line in input.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                var isLeftSpin = line[0] == 'L';
                var number = line[1..].ExtractNumber();

                //strip of extra spins
                result += number / 100;
                number %= 100;

                var directionModifier = isLeftSpin ? 100 - number : number;

                if (currentCounter != 0 &&
                    (isLeftSpin && currentCounter - number < 0 ||
                     !isLeftSpin && currentCounter + number > 100))
                    result++;

                currentCounter = (currentCounter + directionModifier) % 100;
                if (currentCounter == 0)
                    result++;
            }

            return result;
        }
    }
}