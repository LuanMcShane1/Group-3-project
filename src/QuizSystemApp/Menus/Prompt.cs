namespace QuizSystemApp.Menus;

/// <summary>Asks for input and keeps asking until it's usable.</summary>
public static class Prompt
{
    /// <summary>Input has ended (for example Ctrl+Z), so there is nobody left to ask.</summary>
    public sealed class InputEndedException : Exception;

    public static string Text(string label)
    {
        while (true)
        {
            var value = Optional(label);
            if (value != null) return value;
            Console.WriteLine("Please type something.");
        }
    }

    /// <summary>Returns null if the user just presses Enter.</summary>
    public static string? Optional(string label)
    {
        Console.Write($"{label}: ");
        var value = Console.ReadLine() ?? throw new InputEndedException();
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public static int Number(string label, int min = 0, int max = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(Text(label), out var number) && number >= min && number <= max) return number;
            Console.WriteLine(max == int.MaxValue ? "Please enter a number." : $"Please enter a number from {min} to {max}.");
        }
    }

    /// <summary>Lists the options and returns the one picked.</summary>
    public static string Pick(string label, IReadOnlyList<string> options)
    {
        for (var i = 0; i < options.Count; i++) Console.WriteLine($"  {i + 1}) {options[i]}");
        return options[Number(label, 1, options.Count) - 1];
    }

    /// <summary>Reads a password without showing it on screen.</summary>
    public static string Password(string label)
    {
        if (Console.IsInputRedirected) return Text(label);

        Console.Write($"{label}: ");
        var password = "";
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace) password = password.Length > 0 ? password[..^1] : "";
            else if (!char.IsControl(key.KeyChar)) password += key.KeyChar;
        }
        Console.WriteLine();
        return password;
    }
}
