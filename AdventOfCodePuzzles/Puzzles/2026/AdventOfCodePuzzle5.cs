using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AdventOfCodeLib.Attributes;
using AdventOfCodePuzzles.Models;
using AdventOfCodeLib.Extensions;

namespace AdventOfCodePuzzles.Puzzles._2026
{
    [PuzzleType("Puzzle 5", 2026, 5)]
    public partial class AdventOfCode2026Puzzle5 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0L;

            var instructions = string.Join("", input.RemoveWhitespaces()).Split( ['[',']'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var possibleDistinctCombinations = GetCombinations(instructions, 3);

            var results = new HashSet<long>();
            foreach (var combination in possibleDistinctCombinations)
            {
                var currentResult = 0L;
                foreach (var instruction in combination)
                {
                    var processor = InstructionProcessor(instruction);
                    currentResult = processor(currentResult);
                }

                results.Add(currentResult);
            }
            
            return results.Sum();
        }
        
        static List<string[]> GetCombinations(string[] instructions, int maxLength)
        {
            var all = new List<string[]> { Array.Empty<string>() };
            var currentLevel = new List<string[]> { Array.Empty<string>() };

            for (var i = 1; i <= maxLength; i++)
            {
                var nextLevel = new List<string[]>();
                foreach (var sequence in currentLevel)
                {
                    foreach (var instruction in instructions)
                        nextLevel.Add([.. sequence, instruction]);
                }
                all.AddRange(nextLevel);
                currentLevel = nextLevel;
            }

            return all;
        }
        

        private Func<long, long> InstructionProcessor(string instruction)
        {
            var appender = Appender().Match(instruction);
            if (appender.Success)
                return Appender(Convert.ToInt64(appender.Groups[0].Value));
            
            var octal = Octal().Match(instruction);
            if (octal.Success)
                return ToOctalRepresentation();
            
            var backspace = Backspace().Match(instruction);
            if (backspace.Success)
                return RemoveRightMost();

            var multiplier = Multiplier().Match(instruction);
            if (multiplier.Success)
                return Multiplier(Convert.ToInt64(multiplier.Groups[1].Value));
            
            var divider = Divider().Match(instruction);
            if  (divider.Success)
                return Divider(Convert.ToInt64(divider.Groups[1].Value));
            
            var replacer = Replacer().Match(instruction);
            if (replacer.Success)
                return Replacer(replacer.Groups[1].Value, replacer.Groups[2].Value);

            throw new ArgumentOutOfRangeException(nameof(instruction), instruction, null);
        }

        private Func<long, long> Appender(long input) => i => i * 10 + input;
        
        private Func<long, long> Multiplier(long input) => i => (i * input);

        private Func<long, long> Divider(long input) => i => (input == 0) ? 0 : i / input;

        private Func<long, long> Replacer(string input, string replacement)
        {
            return (i) => Convert.ToInt64(i.ToString().Replace(input, replacement));
        }
        
        private Func<long, long> ToOctalRepresentation()
        {
            return (i) => Convert.ToInt64(Convert.ToString(i, 8));//SLOW, 
        }

        private Func<long, long> RemoveRightMost() => i => i / 10;
        
        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0L;

            var instructions = string.Join("", input.RemoveWhitespaces()).Split( ['[',']'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            var results = new HashSet<long>();

            // lets try the other way around - can we find a solution to get to "i"?
            for (int i = 0; i < 9999; i++)
            {

            }
            return results.Sum();
        }

        [GeneratedRegex("^([0-9])$")]
        private static partial Regex Appender();
        [GeneratedRegex("^oct$")]
        private static partial Regex Octal();
        [GeneratedRegex("^bksp$")]
        private static partial Regex Backspace();
        [GeneratedRegex("^\\*([0-9]+)$")]
        private static partial Regex Multiplier();
        [GeneratedRegex("^\\/([0-9]+)$")]
        private static partial Regex Divider();
        [GeneratedRegex("^([0-9])->([0-9])$")]
        private static partial Regex Replacer();
    }
}