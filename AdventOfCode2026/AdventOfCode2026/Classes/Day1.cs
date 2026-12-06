using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026.Classes
{
    public class Day1 : Day
    {
        protected override void CreateOutput()
        {
            File.WriteAllText(GetTextFilePath("output"), $"Part 1: {GetMostCommonProduct()}");
        }

        private int GetMostCommonProduct()
        {
            string[] input = File.ReadAllLines(GetTextFilePath("input"));
            Dictionary<string, int> numDict = new();

            foreach (string num in input)
            {
                if (numDict.ContainsKey(num))
                {
                    numDict[num]++;
                }
                else
                {
                    numDict.Add(num, 1);
                }
            }

            var orderedDict = numDict.OrderByDescending(num => num.Value).ToDictionary<string, int>();
            string[] orderedDictTopThree = orderedDict.Keys.Take(3).ToArray();

            return Int32.Parse(orderedDictTopThree[0]) * Int32.Parse(orderedDictTopThree[1]) * Int32.Parse(orderedDictTopThree[2]);
        }
    }
}
