using System;
using System.Text.RegularExpressions;

class PasswordChecker
{
    // List of common, easily guessed passwords
    static string[] weakPasswords = {
        "password", "123456", "12345678", "qwerty", "abc123",
        "111111", "letmein", "admin", "welcome", "iloveyou"
    };

    static void Main()
    {
        Console.WriteLine("=== PASSWORD STRENGTH CHECKER ===");
        Console.WriteLine("Type 'exit' to quit.\n");

        while (true)
        {
            Console.Write("Enter password: ");
            string pw = Console.ReadLine();

            if (pw.ToLower() == "exit")
                break;

            CheckPassword(pw);
            Console.WriteLine();
        }
    }

    static void CheckPassword(string pw)
    {
        int score = 0;

        bool hasMinLength = pw.Length >= 8;
        bool hasUpper = Regex.IsMatch(pw, "[A-Z]");
        bool hasLower = Regex.IsMatch(pw, "[a-z]");
        bool hasDigit = Regex.IsMatch(pw, "[0-9]");
        bool hasSymbol = Regex.IsMatch(pw, "[^a-zA-Z0-9]");
        bool isCommon = Array.Exists(weakPasswords, w => w == pw.ToLower());

        if (hasMinLength) score++;
        if (hasUpper) score++;
        if (hasLower) score++;
        if (hasDigit) score++;
        if (hasSymbol) score++;

        // Common passwords are automatically considered very weak
        if (isCommon) score = 0;

        Console.WriteLine("--- Analysis Results ---");
        Console.WriteLine((hasMinLength ? "[v] " : "[x] ") + "Minimum 8 characters");
        Console.WriteLine((hasUpper ? "[v] " : "[x] ") + "Contains uppercase letters");
        Console.WriteLine((hasLower ? "[v] " : "[x] ") + "Contains lowercase letters");
        Console.WriteLine((hasDigit ? "[v] " : "[x] ") + "Contains digits");
        Console.WriteLine((hasSymbol ? "[v] " : "[x] ") + "Contains symbols (!@#$, etc.)");

        if (isCommon)
            Console.WriteLine("[!] This password is on the list of commonly used/easily guessed passwords!");

        string label = score switch
        {
            0 or 1 => "Very Weak",
            2 => "Weak",
            3 => "Moderate",
            4 => "Strong",
            5 => "Very Strong",
            _ => "Unknown"
        };

        Console.WriteLine($"\nScore: {score}/5 -> Strength: {label}");
    }
}