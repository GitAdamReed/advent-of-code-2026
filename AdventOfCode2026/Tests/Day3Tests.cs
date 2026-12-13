using AdventOfCode2026.Classes;

namespace Tests
{
    public class Day3Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void GetSquaresPassesExample0()
        {
            string[] example =
            {
                "#...#",
                ".....",
                ".....",
                ".....",
                "#...#"
            };
            Assert.That(Day3.GetSqaures(example), Is.EqualTo(1));
        }

        [Test]
        public void GetSquaresPassesExample1()
        {
            string[] example =
            {
                "#..#",
                ".##.",
                ".##.",
                "#..#"
            };
            Assert.That(Day3.GetSqaures(example), Is.EqualTo(2));
        }

        [Test]
        public void GetSquaresPassesExample2()
        {
            string[] example =
            {
                "#.#.#",
                ".....",
                "#.#.#",
                ".....",
                "#.#.#"
            };
            Assert.That(Day3.GetSqaures(example), Is.EqualTo(5));
        }

        [Test]
        public void GetSquaresPassesExample3()
        {
            string[] example =
            {
                "#####",
                "#####",
                "#####",
                "#####",
                "#####"
            };
            Assert.That(Day3.GetSqaures(example), Is.EqualTo(30));
        }
    }
}
