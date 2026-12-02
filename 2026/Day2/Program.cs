using System.Security.Cryptography.X509Certificates;

internal class Program
{
    public static string Example1 = "roygbv";
    public static string Example2 = "vbgyor";
    public static string Example3 = "vvvvvv";

    public static string Input = File.ReadAllText("Input.txt");

    public static string Waypoints = "roygbv";

    private static void Main(string[] args)
    {
        CalculatePath(Example1);
        CalculatePath(Example2);
        CalculatePath(Example3);

        CalculatePath(Input);

        Console.WriteLine(ReArrangeProgram("vrvbvg"));
        CalculatePath(ReArrangeProgram("vrvbvg"));

        Console.WriteLine(ReArrangeProgram("groovyyoyo"));
        CalculatePath(ReArrangeProgram("groovyyoyo"));

        Console.WriteLine(ReArrangeProgram("roygbvroygbvroygbv"));
        CalculatePath(ReArrangeProgram("roygbvroygbvroygbv"));

        CalculatePath(ReArrangeProgram(Input));
    }

    public static void CalculatePath(string program)
    {
        var totalMoves = 0;
        var path = string.Concat(Enumerable.Repeat(Waypoints, program.Length));

        foreach (char waypoint in program)
        {
            var moves = path.IndexOf(waypoint);

            if (moves == 0)
                moves = Waypoints.Length;

            totalMoves += moves;
            path = path.Remove(0, moves);
        }

        Console.WriteLine($"Total moves: {totalMoves}");
    }

    public static string ReArrangeProgram(string program)
    {
        int r = program.Count(c => c.Equals('r'));
        int v = program.Count(c => c.Equals('v'));
        int b = program.Count(c => c.Equals('b'));
        int g = program.Count(c => c.Equals('g'));
        int y = program.Count(c => c.Equals('y'));
        int o = program.Count(c => c.Equals('o'));

        string newProgram = $"{new('r', r)}{new('v', v)}{new('b', b)}{new('g', g)}{new('y', y)}{new('o', o)}";

        return newProgram;
    }
}