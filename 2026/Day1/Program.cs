internal class Program
{
    public static int[] ExampleInput = [57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76];

    public record Occurrence(int Value, int Count);

    private static void Main(string[] args)
    {
        var occurrences = ExampleInput
                .GroupBy(n => n)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .OrderByDescending(x => x)
                .ToList(); ;

        var result = occurrences[0] * occurrences[1] * occurrences[2];

        Console.WriteLine($"{occurrences[0]} * {occurrences[1]} * {occurrences[2]} = {result}");
    }
}