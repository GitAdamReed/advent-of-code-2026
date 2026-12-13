using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026.Classes
{
    public class Day3 : Day
    {
        public Day3()
        {
            string[] day1Input = File.ReadAllLines(GetTextFilePath("input"));
            CreateOutput(GetSqaures(day1Input), 0);
        }

        public static int GetSqaures(string[] input)
        {
            int sqaureCount = 0;

            for (int i = 0; i < input.Length - 1; i++)
            {
                for (int j = 1 + i; j < input.Length; j++)
                {
                    //int currentTrees = 0;
                    List<int> currentTreesPairs = [];
                    for (int k = 0; k < input[i].Length; k++)
                    {
                        if (input[i][k] == '#' && input[j][k] == '#')
                        {
                            foreach (int tp in currentTreesPairs)
                            {
                                if (Math.Abs(i - j) == Math.Abs(tp - k))
                                {
                                    sqaureCount++;
                                    break;
                                }
                            }
                            currentTreesPairs.Add(k);
                        }
                    }
                }
            }

            return sqaureCount;
        }
    }
}
