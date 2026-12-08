internal class Program
{
    public static string ExampleSeed = "abcde";
    public static string Seed = "vfdshmpk";
    public static int PasswordStart = 1666;
    public static int PasswordLength = 16;
    private static void Main(string[] args)
    {
        var passwordString = GeneratePasswordString(Seed);

        var password = SelectPassword(passwordString);

        Console.WriteLine(password);
    }

    public static string SelectPassword(string passwordString)
    {
        return passwordString.Substring(PasswordStart - 1, PasswordLength);
    }


    public static string GeneratePasswordString(string seed)
    {
        var passwordString = seed;

        int i = 0;

        while (passwordString.Length < PasswordStart + PasswordLength)
        {
            var passwordStringExtension = new string([.. passwordString.Substring(i, i + 1).Reverse()]);
            passwordString = string.Concat(passwordString + passwordStringExtension);

            i++;
        }

        return passwordString;
    }
}