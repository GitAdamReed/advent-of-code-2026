using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode2026.Classes
{
    public class Day2 : Day
    {
        public Day2()
        {
            CreateOutput(GetTravelDistancePart1(), GetTravelDistancePart2());
        }

        private int GetTravelDistancePart1()
        {
            string input = File.ReadAllText(GetTextFilePath("input"));
            Queue<char> waypointSequence = new();
            waypointSequence.Enqueue('r');
            waypointSequence.Enqueue('o');
            waypointSequence.Enqueue('y');
            waypointSequence.Enqueue('g');
            waypointSequence.Enqueue('b');
            waypointSequence.Enqueue('v');

            int steps = 0;
            foreach (var currentWaypoint in input)
            {
                if (waypointSequence.Peek() == currentWaypoint)
                {
                    steps += 6;
                    continue;
                }
                while (waypointSequence.Peek() != currentWaypoint)
                {
                    waypointSequence.Enqueue(waypointSequence.Dequeue());
                    steps++;
                }
            }

            return steps;
        }

        private int GetTravelDistancePart2()
        {
            string input = File.ReadAllText(GetTextFilePath("input"));
            Queue<char> waypointSequence = new();
            waypointSequence.Enqueue('r');
            waypointSequence.Enqueue('o');
            waypointSequence.Enqueue('y');
            waypointSequence.Enqueue('g');
            waypointSequence.Enqueue('b');
            waypointSequence.Enqueue('v');

            // Reorder waypoints so that the highest possible number of steps happens
            List<char> orderedList = input.OrderBy(x => "rvbgyo".IndexOf(x)).ToList();

            int steps = 0;
            foreach (var currentWaypoint in orderedList)
            {
                if (waypointSequence.Peek() == currentWaypoint)
                {
                    steps += 6;
                    continue;
                }
                while (waypointSequence.Peek() != currentWaypoint)
                {
                    waypointSequence.Enqueue(waypointSequence.Dequeue());
                    steps++;
                }
            }

            return steps;
        }
    }
}
