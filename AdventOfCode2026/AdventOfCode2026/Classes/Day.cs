using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026.Classes
{
    public abstract class Day
    {
        private const string _inputPath = "C:\\Users\\adamr\\Documents\\GitHub\\Advent_Of_Code\\advent-of-code-2026\\AdventOfCode2026\\AdventOfCode2026\\Input\\";
        private const string _outputPath = "C:\\Users\\adamr\\Documents\\GitHub\\Advent_Of_Code\\advent-of-code-2026\\AdventOfCode2026\\AdventOfCode2026\\Output\\";

        protected string InputPath { get; } = _inputPath;
        protected string OutputPath { get; } = _outputPath;

        public override string ToString()
        {
            return GetType().Name;
        }

        protected string GetTextFilePath(string type)
        {
            if (type == "input") return $"{_inputPath}{this}.txt";
            else if (type == "output") return $"{_outputPath}{this}.txt";
            else throw new ArgumentException("Invalid text file type.");
        }
        protected void CreateOutput<T>(T part1, T part2)
        {
            File.WriteAllText(GetTextFilePath("output"), $"Part 1: {part1}\n");
            File.AppendAllText(GetTextFilePath("output"), $"Part 2: {part2}");
        }
    }
}
