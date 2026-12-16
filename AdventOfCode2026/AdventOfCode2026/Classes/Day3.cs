using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AdventOfCode2026.Classes
{
    public class Day3 : Day
    {
        public Day3()
        {
            string[] input = File.ReadAllLines(GetTextFilePath("input"));
            CreateOutput(GetSqaures(input), GetSqauresAnyRotation(input));
        }

        public static int GetSqaures(string[] input)
        {
            int sqaureCount = 0;

            for (int i = 0; i < input.Length - 1; i++)
            {
                for (int j = 1 + i; j < input.Length; j++)
                {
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

        public static int GetSqauresAnyRotationV2(string[] input)
        {
            int sqaureCount = 0;
            string[] array = input;

            for (int i = 0; i < input.Length * input[0].Length; i++)
            {
                sqaureCount += GetSqaures(array);
                array = Shift(input);
            }

            return sqaureCount;
        }

        private static string[] Shift(string[] array)
        {
            
            var result = array.ToList();
            for (int i = 0; i < array.Length; i++)
            {
                StringBuilder sb = new(result[(i + 1) % array[i].Length]);
                sb.Append(array[i], array[i].Length - 1, 1);
                //result[(i + 1) % array[i].Length] = result[(i + 1) % array[i].Length].Prepend(array[i].Last());
                result[(i + 1) % array[i].Length] = sb.ToString();
                result[i] = result[i].Remove(result[i].Length - 1);
            }

            return result.ToArray();
        }

        public static int GetSqauresAnyRotation(string[] input)
        {
            int sqaureCount = 0;
            List<Coord> coords = [];

            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input[y].Length; x++)
                {
                    if (input[x][y] == '#') coords.Add(new Coord(x, y));
                }
            }

            List<Coord> excludedCoords = [];
            foreach (Coord coord in coords)
            {
                //Coord[] coordsCopy = [];
                //coords.CopyTo(coordsCopy);
                for (int i = 0; i < coords.Count; i++)
                {
                    if (coords[i].IsEqual(coord)) continue;

                    Coord coordOpposite0 = coords.FirstOrDefault(co => Math.Abs(co.X - co.Y) == Math.Abs(coord.X - coord.Y) && !co.IsEqual(coord), new Coord(0, 0));
                    Coord coordOpposite1 = coords.FirstOrDefault(co => Math.Abs(co.X - co.Y) == Math.Abs(coords[i].X - coords[i].Y) && !co.IsEqual(coords[i]), new Coord(0, 0));

                    if (!coordOpposite0.IsDefault() && !coordOpposite1.IsDefault() && !excludedCoords.Any(x => x.IsEqual(coord)) && !excludedCoords.Any(x => x.IsEqual(coords[i])))
                    {
                        sqaureCount++;
                        //coords.Remove(coords[i]);
                        //coords.Remove(coord);
                        excludedCoords.Add(coordOpposite0);
                        excludedCoords.Add(coordOpposite1);
                        //if (!coordOpposite0.IsDefault()) excludedIndexes.Add(coords.IndexOf(coordOpposite0));
                        //if (!coordOpposite1.IsDefault()) excludedIndexes.Add(coords.IndexOf(coordOpposite1));
                        break;
                    }
                }
            }

            return sqaureCount;
        }

        private readonly struct Coord
        {
            public Coord(int x, int y)
            {
                X = x;
                Y = y;
            }

            public int X { get; }
            public int Y { get; }

            public readonly bool IsDefault()
            {
                return X == 0 && Y == 0;
            }

            public readonly bool IsEqual(Coord co)
            {
                return X == co.X && Y == co.Y;
            }
        }
    }
}
