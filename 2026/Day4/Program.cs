internal class Program
{
    public static string[] Input = [   string.Concat(
        File.ReadAllLines("Input.txt"))];

    public static string[] Example =
    [
        "rgbrgbrgbr",
        "?rv",
        "o??v???y",
        "??bg?v??",
        "??b?????",
        "???"
    ];

    public static string[] Example2 =
    [
        "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r"
    ];



    private static void Main(string[] args)
    {
        int answer = 0;

        foreach (var barcode in Input)
        {
            int total = 0;

            for (int length = 1; length <= barcode.Length; length++)
            {
                if (PatternLengthWorks(barcode, length))
                {
                    total += length;
                    break;
                }
            }

            answer += total;
        }

        Console.WriteLine(answer);

    }

    public static bool PatternLengthWorks(string barcode, int length)
    {
        char?[] pattern = new char?[length];

        for (int i = 0; i < barcode.Length; i++)
        {
            if (IsWildCard(barcode[i])) continue;

            var slot = i % length;

            if (PatternSlotIsEmpty(pattern, slot)) pattern[slot] = barcode[i];

            if (pattern[slot] != barcode[i]) return false;
        }

        return true;
    }

    public static bool IsWildCard(char character) => character == '?';
    private static bool PatternSlotIsEmpty(char?[] pattern, int slot) => pattern[slot] == null;

}