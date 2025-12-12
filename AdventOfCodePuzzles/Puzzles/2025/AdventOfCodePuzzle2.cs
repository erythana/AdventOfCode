using System.Collections.Generic;
using System.Linq;
using AdventOfCodeLib;
using AdventOfCodeLib.Attributes;
using AdventOfCodeLib.Extensions;
using AdventOfCodePuzzles.Models;

namespace AdventOfCodePuzzles.Puzzles._2025
{
    [PuzzleType("Puzzle 2", 2025, 2)]
    public class AdventOfCode2025Puzzle2 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var result = 0L;
            var productIDs = GetProductIDsFrom(input.First());
            var products = productIDs.ToList();

            for (var i = 0; i < products.Count; i += 2)
            {
                var startID = products[i];
                var endID = products[i + 1];

                var range = GetProductIDs(startID, endID);
                result += GetInvalidIDs(range).Sum();
            }

            return result;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0L;
            var productIDs = GetProductIDsFrom(input.First());
            var products = productIDs.ToList();

            for (var i = 0; i < products.Count; i += 2)
            {
                var startID = products[i];
                var endID = products[i + 1];

                var range = GetProductIDs(startID, endID);
                result += GetInvalidIDs2(range).Sum();
            }

            return result;
        }

        private static IEnumerable<long> GetProductIDsFrom(string input)
        {
            var startIndex = 0;
            var endIndex = 0;
            for (var i = 0; i <= input.Length; i++)
            {
                if (i == input.Length || input[i] == '-' || input[i] == ',')
                {
                    endIndex = i;
                    yield return input[startIndex..endIndex].ExtractNumber();
                    startIndex = i + 1;
                }
            }
        }

        private static IEnumerable<long> GetProductIDs(long startRange, long endRange)
        {
            for (long i = startRange; i <= endRange; i++)
                yield return i;
        }

        private static IEnumerable<long> GetInvalidIDs(IEnumerable<long> productIDs)
        {
            foreach (var productID in productIDs.Select(x => x.ToString()))
            {
                var firstHalf = productID[0..(productID.Length / 2)];
                var secondHalf = productID[((productID.Length / 2))..productID.Length];
                if (productID.Length % 2 == 0 && firstHalf == secondHalf)
                    yield return productID.ExtractNumber();
            }
        }

        private static IEnumerable<long> GetInvalidIDs2(IEnumerable<long> productIDs)
        {
            foreach (var currentProduct in productIDs.Select(x => x.ToString()).ToList())
            {
                bool hasPatternMatch;
                var maxSequenceLength = currentProduct.Length / 2;

                while (maxSequenceLength > 0)
                {
                    hasPatternMatch = true;
                    while (currentProduct.Length % maxSequenceLength != 0)
                        maxSequenceLength--;

                    var pattern = currentProduct[0..maxSequenceLength];
                    for (var i = 0; i < currentProduct.Length; i += maxSequenceLength)
                    {
                        hasPatternMatch &= currentProduct[i..(i + maxSequenceLength)] == pattern;
                        if (!hasPatternMatch)
                            break;
                    }

                    if (hasPatternMatch)
                    {
                        yield return currentProduct.ExtractNumber();
                        break;
                    }
                    maxSequenceLength--;
                }
            }
        }

    }
}