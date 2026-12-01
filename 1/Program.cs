using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        List<int> itemsTest = new List<int> { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 };

        var mostCommonItemTest = itemsTest.GroupBy(x => x)
                                  .OrderByDescending(g => g.Count())
                                  .Take(3)
                                  .Select(g => g.Key);

        double answerTest = mostCommonItemTest.Aggregate((a, x) => a * x);

        Console.WriteLine(string.Join(" ", mostCommonItemTest));
        Console.WriteLine(answerTest);

        List<int> items = new List<int>();

        System.IO.StreamReader file = new System.IO.StreamReader("input.txt");
        while (!file.EndOfStream)
        {
            var line = file.ReadLine();
            string[] parts = line.Split(' ');

            for (int i = 0; i < parts.Length; i++) 
            {
                items.Add(int.Parse(parts[i]));
            }
        }

        var mostCommonItem = items.GroupBy(x => x)
                                  .OrderByDescending(g => g.Count())
                                  .Take(3)
                                  .Select(g => g.Key);

        double answer = mostCommonItem.Aggregate((a, x) => a * x);

        Console.WriteLine(string.Join(" ", mostCommonItem));
        Console.WriteLine(answer);

    }
}