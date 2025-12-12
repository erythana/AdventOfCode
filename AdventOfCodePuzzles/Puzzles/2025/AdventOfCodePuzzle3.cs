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
    [PuzzleType("Puzzle 3", 2025, 3)]
    public class AdventOfCode2025Puzzle3 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;

            foreach (var line in input.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                var highestIndex = GetIndexOfHighestDigit(line[..^1]);
                var secondHighestIndex = GetIndexOfHighestDigit(line[(highestIndex+1)..]) + 1; //+1 because we offset the index
                
                result += line[highestIndex].ToInt() * 10 + line[highestIndex + secondHighestIndex].ToInt();
            }

            return result;
        }

        private int GetIndexOfHighestDigit(string line)
        {
            var index = 0;
            var currentHigh = 0;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i].ToInt() <= currentHigh)
                    continue;

                currentHigh = line[i].ToInt();
                index = i;
            }

            return index;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            BigInteger result = 0;
            var joltageLength = 12;

            foreach (var line in input.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                var joltageIndexes = new List<int>();
                var lastCharIndex = 0;
                
                while (joltageIndexes.Count < joltageLength)
                {
                    /* start from lastExtractedCharacter and limit line so that we only search
                     the upcoming characters to a point where we make sure that we always reach our joltageLength */
                    var currentLine =  line[lastCharIndex..^(joltageLength-joltageIndexes.Count -1)]; 
                    var newLastCharIndex = GetIndexOfHighestDigit(currentLine);
                    lastCharIndex += newLastCharIndex;
                    joltageIndexes.Add(lastCharIndex);
                    lastCharIndex++;
                }

                result += GetJoltageSum(line, joltageIndexes);
            }

            return result;
        }

        private static BigInteger GetJoltageSum(string line, List<int> joltageIndexes)
        {
            BigInteger result = 0;
            BigInteger joltageNumber =  line[joltageIndexes[0]].ToInt();
            for (var i = 1; i < joltageIndexes.Count; i++)
            {
                var current = line[joltageIndexes[i]].ToInt();
                joltageNumber = joltageNumber * 10 + current;
            }
            result += joltageNumber;
            return result;
        }
    }
}