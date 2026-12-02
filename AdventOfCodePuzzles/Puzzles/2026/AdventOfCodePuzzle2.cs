using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using AdventOfCodeLib.Attributes;
using AdventOfCodePuzzles.Models;
using AdventOfCodeLib.Extensions;

namespace AdventOfCodePuzzles.Puzzles._2026
{
    [PuzzleType("Puzzle 2", 2026, 2)]
    public class AdventOfCode2026Puzzle2 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;

            foreach (var line in input)
            {
                var lastMovingIndex = 0;
                char[] moving = ['r', 'o', 'y', 'g', 'b', 'v'];

                for (var i = 0; i < line.Length; i++)
                {
                    var currentInstruction = line[i];

                    var currentIndex = moving.IndexOf(currentInstruction);
                    var tempResult =
                        moving.IndexOf(moving[(moving.Length + currentIndex - lastMovingIndex) % moving.Length]);

                    result += tempResult == 0 ? 6 : tempResult;

                    lastMovingIndex = currentIndex;
                }
            }

            return result;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0;
            var instructionDictionary = new Dictionary<char, int>();
            char[] moving = ['r', 'o', 'y', 'g', 'b', 'v'];

            foreach (var line in input)
            {
                for (var i = 0; i < line.Length; i++)
                {
                    if (!instructionDictionary.TryAdd(line[i], 1))
                        instructionDictionary[line[i]] += 1;
                }
            }

            var currentInstruction = 'r';
            while (instructionDictionary.Count != 0)
            {
                var currentAmount = instructionDictionary[currentInstruction];
                result += currentAmount * moving.Length;
                instructionDictionary.Remove(currentInstruction);

                var currentIndex = moving.IndexOf(currentInstruction);
                for (var y = 1; y <= moving.Length; y++)
                {
                    var targetIndex = (moving.Length + currentIndex - y) % moving.Length;
                    var targetInstruction = moving[(moving.Length + targetIndex) % moving.Length];

                    if (!instructionDictionary.ContainsKey(targetInstruction)) continue; 
                    
                    //find the distance to the most distanced target
                    instructionDictionary[targetInstruction] -= 1;

                    var instructionDistance =
                        moving.IndexOf(moving[(moving.Length + targetIndex - currentIndex) % moving.Length]);
                    result += instructionDistance;

                    currentInstruction = targetInstruction;
                    break;
                }

            }
            return result;
        }
    }
}
