using System.Text.RegularExpressions;

internal class Program
{
    public static string Input = File.ReadAllText("Input.txt");

    private static void Main(string[] args)
    {
        var instructions = Input.Split(' ');
        var parsedInstructions = instructions.Select(Microwave.ParseInstruction).ToArray();
        var reachableNumbers = GetReachableNumbers(parsedInstructions);

        Console.WriteLine($"Instructions found: {instructions.Length}");
        Console.WriteLine($"Reachable numbers found: {reachableNumbers.Count}");
        Console.WriteLine(reachableNumbers.Sum());
    }

    public static IEnumerable<string[]> GetSequences(string[] values, int maxLength)
    {
        for (var length = 1; length <= maxLength; length++)
        {
            foreach (var sequence in GetSequencesOfLength(values, length))
                yield return sequence;
        }
    }

    private static IEnumerable<string[]> GetSequencesOfLength(string[] values, int length)
    {
        if (length == 0)
        {
            yield return [];
            yield break;
        }

        foreach (var value in values)
        {
            foreach (var tail in GetSequencesOfLength(values, length - 1))
            {
                yield return [value, .. tail];
            }
        }
    }

    private static HashSet<int> GetReachableNumbers(Microwave.Instruction[] instructions)
    {
        var visitedDisplays = new HashSet<string> { "0" };
        var pendingDisplays = new Queue<string>();
        var reachableNumbers = new HashSet<int> { 0 };
        var microwave = new Microwave();
        pendingDisplays.Enqueue("0");

        while (pendingDisplays.TryDequeue(out var display))
        {
            foreach (var instruction in instructions)
            {
                microwave.Display = display;
                microwave.ProcessInstruction(instruction);
                var nextDisplay = microwave.Display;
                reachableNumbers.Add(int.Parse(nextDisplay));

                if (visitedDisplays.Add(nextDisplay))
                    pendingDisplays.Enqueue(nextDisplay);
            }
        }

        return reachableNumbers;
    }
}

public class Microwave
{
    public enum InstructionType
    {
        NoOp,
        EnterNumber,
        Multiply,
        Divide,
        Replace,
        ToOctal,
        Backspace
    }

    public readonly record struct Instruction(InstructionType Type, int First = 0, int Second = 0);

    private string _display = "0";

    public string Display
    {
        get
        {
            return _display;
        }
        set
        {
            if (value.Length <= 4)
                _display = value;
        }
    }

    private int _currentValue => int.Parse(Display);


    private static readonly Regex EnterNumberRegex = new("\\[(\\d)\\]");
    private static readonly Regex MultiplyRegex = new("\\[\\*(\\d)\\]");
    private static readonly Regex DivideRegex = new("\\[/(\\d)\\]");
    private static readonly Regex ReplaceRegex = new("\\[(\\d)->(\\d)\\]");
    private static readonly Regex OctalRegex = new("\\[oct\\]");
    private static readonly Regex BackspaceRegex = new("\\[bksp\\]");


    public void EnterNumber(int number) =>
        Display = Display == "0" ? number.ToString() : string.Concat(Display, number);

    public void Multiply(int number) =>
        Display = (_currentValue * number).ToString();

    public void Divide(int number) =>
        Display = Math.Floor((double)_currentValue / number).ToString();

    public void Replace(string target, string value) =>
        Display = Display.Replace(target.ToString(), value.ToString());

    public void ToOctal() =>
        Display = Convert.ToString(_currentValue, 8);

    public void BackSpace() =>
        Display = Display.Length > 1 ? Display.Remove(Display.Length - 1) : Display = "0";


    public static Instruction ParseInstruction(string instruction)
    {
        var match = EnterNumberRegex.Match(instruction);
        if (match.Success)
            return new(InstructionType.EnterNumber, int.Parse(match.Groups[1].Value));

        match = MultiplyRegex.Match(instruction);
        if (match.Success)
            return new(InstructionType.Multiply, int.Parse(match.Groups[1].Value));

        match = DivideRegex.Match(instruction);
        if (match.Success)
            return new(InstructionType.Divide, int.Parse(match.Groups[1].Value));

        match = ReplaceRegex.Match(instruction);
        if (match.Success)
            return new(InstructionType.Replace, int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));

        if (OctalRegex.IsMatch(instruction))
            return new(InstructionType.ToOctal);

        if (BackspaceRegex.IsMatch(instruction))
            return new(InstructionType.Backspace);

        return new(InstructionType.NoOp);
    }

    public void ProcessInstruction(string instruction) =>
        ProcessInstruction(ParseInstruction(instruction));

    public void ProcessInstruction(Instruction instruction)
    {
        switch (instruction.Type)
        {
            case InstructionType.EnterNumber:
                EnterNumber(instruction.First);
                break;
            case InstructionType.Multiply:
                Multiply(instruction.First);
                break;
            case InstructionType.Divide:
                Divide(instruction.First);
                break;
            case InstructionType.Replace:
                Replace(instruction.First.ToString(), instruction.Second.ToString());
                break;
            case InstructionType.ToOctal:
                ToOctal();
                break;
            case InstructionType.Backspace:
                BackSpace();
                break;
        }
    }

    public void ProcessInstructions(string[] instructions)
    {
        foreach (var instruction in instructions)
            ProcessInstruction(instruction);
    }
}