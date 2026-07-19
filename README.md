# Password Strength Checker

A simple C# console application that checks the strength of a password based on length, character variety, and whether it's a commonly used/easily guessed password.

## Features

- Checks for minimum length (8+ characters)
- Detects uppercase, lowercase, digits, and symbols
- Flags passwords found in a common weak-password list
- Gives a strength score (0–5) with a label: Very Weak, Weak, Moderate, Strong, Very Strong
- Interactive loop — keep checking passwords until you type `exit`

## Tech Stack

- C#
- .NET (Console App)
- `System.Text.RegularExpressions`

## Usage

1. Open the project in Visual Studio (or any C#-compatible IDE).
2. Run the program.
3. Enter a password when prompted to see its strength analysis.
4. Type `exit` to quit the program.

## Example Output

=== PASSWORD STRENGTH CHECKER ===
Type 'exit' to quit.
Enter password: abc123
--- Analysis Results ---
[x] Minimum 8 characters
[x] Contains uppercase letters
[v] Contains lowercase letters
[v] Contains digits
[x] Contains symbols (!@#$, etc.)
Score: 0/5 -> Strength: Very Weak

## How It Works

1. The password is checked against five criteria: minimum length, uppercase letters, lowercase letters, digits, and symbols.
2. Each criterion met adds 1 point to the score (max 5).
3. If the password matches a known common/weak password, the score is automatically set to 0.
4. The final score maps to a strength label, from "Very Weak" to "Very Strong".

## License

Free to use and modify for learning purposes.