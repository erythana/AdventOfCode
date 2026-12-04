using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCodeLib.Attributes;
using AdventOfCodePuzzles.Models;
using AdventOfCodeLib.Extensions;

namespace AdventOfCodePuzzles.Puzzles._2026
{
    [PuzzleType("Puzzle 4", 2026, 4)]
    public class AdventOfCode2026Puzzle4 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0;

            foreach (var barcode in input.RemoveWhitespaces())
            {
                var barcodeUnknownIndexes = Enumerable.Range(0, barcode.Length).Where(i => barcode[i] == '?').ToList();

                var distinctChars = barcode.Distinct().Where(c => c is not '?').ToList();
                var knownCharCount = barcode.Count(c => c is not '?');
                var unknownCharCount = barcodeUnknownIndexes.Count;

                if (unknownCharCount == barcode.Length) //only the single '?' - always one instruction
                    result++;
                else if (unknownCharCount > 0) //i dont care anymore - hammer edition
                {
                    var tempBarcode = barcode.ToArray();

                    var possibilities = 1;
                    for (int y = 0; y < unknownCharCount; y++)
                        possibilities *= distinctChars.Count;

                    var newBest = int.MaxValue;

                    for (var i = 0; i < possibilities; i++)
                    {
                        var n = i;
                        for (int y = 0; y < unknownCharCount; y++)
                        {
                            tempBarcode[barcodeUnknownIndexes[y]] = distinctChars[n % distinctChars.Count];
                            n /= distinctChars.Count;
                        }

                        var probe = CountMinimalInstructions(new string(tempBarcode));
                        if (probe < newBest)
                            newBest = probe;
                    }

                    result += newBest;
                }
                else
                {
                    result += CountMinimalInstructions(barcode); //very likely works - but it needs sanitized input
                }
            }

            return result;
        }

        private int CountMinimalInstructions(string barcode) //requires "full" barcode without '?'
        {
            var resultPattern = "";

            for (var i = 0; i < barcode.Length; i++)
            {
                var match = true;
                var possiblePattern = barcode[..(i + 1)]; //what we are searching for
                var restOfBarcode = barcode[(i + 1)..];

                for (var y = 0; y < restOfBarcode.Length; y++)
                {
                    match &= possiblePattern[y % possiblePattern.Length] == restOfBarcode[y];

                    if (!match)
                        break;
                }

                if (!match) continue;

                resultPattern = possiblePattern;
                break;
            }

            return resultPattern.Length;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0L;


            return result;
        }
    }
}