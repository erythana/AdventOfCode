using System;
using System.Collections.Generic;
using System.Linq;
using AdventOfCodeLib.Attributes;
using AdventOfCodePuzzles.Models;
using AdventOfCodeLib.Extensions;

namespace AdventOfCodePuzzles.Puzzles._2026
{
    [PuzzleType("Puzzle 6", 2026, 6)]
    public partial class AdventOfCode2026Puzzle6 : PuzzleBase
    {
        public override object SolvePuzzle1(IEnumerable<string> input)
        {
            var connections = ExtractConnectedLights(input);

            while (true)
            {
                var insideLights = connections.Where(x => x.Value.Count >= 4).ToDictionary();
                var outsideLights = connections.Where(x => x.Value.Count < 4).ToDictionary();

                foreach (var insideLight in insideLights)
                {
                    foreach (var outsideLight in outsideLights)
                    {
                        connections[insideLight.Key].Remove(outsideLight.Key);
                        connections.Remove(outsideLight.Key);
                    }
                }
                
                if (connections.Count == 1)
                    break;
            }

            return connections.First().Key;
        }

        private static Dictionary<int, HashSet<int>> ExtractConnectedLights(IEnumerable<string> input)
        {
            var connections = new Dictionary<int, HashSet<int>>();
            foreach (var line in input.RemoveWhitespaces())
            {
                var connection = line.Split('-');
                var from = int.Parse(connection[0]);
                var to = connection[1].Split(',').Select(int.Parse);

                foreach (var light in to)
                {
                    var lowest = Math.Min(from, light);
                    var highest = Math.Max(from, light);

                    if (lowest == highest)
                        throw new ArgumentException();

                    if (!connections.TryAdd(lowest, [highest]))
                        connections[lowest].Add(highest);
                    if (!connections.TryAdd(highest, [lowest]))
                        connections[highest].Add(lowest);
                }
            }

            return connections;
        }

        public override object SolvePuzzle2(IEnumerable<string> input)
        {
            var result = 0L;


            return result;
        }
    }
}