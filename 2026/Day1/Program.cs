using System.Runtime.CompilerServices;

internal class Program
{
    public static int[] ExampleInput = [57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76];
    public static int[] Input = ReadInputFile();

    private static void Main(string[] args)
    {
        var mostOccurrences = Input
                .GroupBy(n => n)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .OrderByDescending(x => x)
                .ToList();


        var mostResult = mostOccurrences[0] * mostOccurrences[1] * mostOccurrences[2];

        Console.WriteLine("Most occurring:");
        Console.WriteLine($"{mostOccurrences[0]} * {mostOccurrences[1]} * {mostOccurrences[2]} = {mostResult}");


        var leastOccurrences = Input
                .GroupBy(n => n)
                .OrderBy(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .OrderByDescending(x => x)
                .ToList(); ;

        var lestResult = leastOccurrences[0] * leastOccurrences[1] * leastOccurrences[2];

        Console.WriteLine("Least occurring:");
        Console.WriteLine($"{leastOccurrences[0]} * {leastOccurrences[1]} * {leastOccurrences[2]} = {lestResult}");
    }


    public static int[] ReadInputFile()
    {
        var text = File.ReadAllText("Input.txt");
        return [.. text.Split(Environment.NewLine).Select(int.Parse)];
    }
}