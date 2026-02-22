using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LoginSingupFunction
{
    internal class Program
    {
        // Static dictionary to store registered users (username -> password)
        private static Dictionary<string, string> registeredUsers = new Dictionary<string, string>();

        // Validation constants
        private const int MinUsernameLength = 3;
        private const int MaxUsernameLength = 15;
        private const int MaxUnderscores = 5;

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                DisplayMainMenu();
                string choice = GetValidMenuChoice();

                switch (choice)
                {
                    case "1":
                        HandleLogin();
                        break;
                    case "2":
                        HandleSignup();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\nThank you for using Management System. Goodbye!");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                }
            }
        }

        static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("         MANAGEMENT SYSTEM              ");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("   [1] Login (Existing Users)           ");
            Console.WriteLine("   [2] Signup (New Users)               ");
            Console.WriteLine("   [0] Exit                             ");
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.Write("\nEnter your choice: ");
        }

        static string GetValidMenuChoice()
        {
            while (true)
            {
                string input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine("Error: Input cannot be null. Please enter 1, 2, or 0.");
                    Console.Write("Enter your choice: ");
                    continue;
                }

                input = input.Trim();

                if (input == "1" || input == "2" || input == "0")
                {
                    return input;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Error: Input cannot be empty. Please enter 1, 2, or 0.");
                    Console.Write("Enter your choice: ");
                    continue;
                }

                if (int.TryParse(input, out int num))
                {
                    Console.WriteLine("Error: '" + num + "' is not a valid option. Please enter 1, 2, or 0.");
                    Console.Write("Enter your choice: ");
                    continue;
                }

                if (double.TryParse(input, out _))
                {
                    Console.WriteLine("Error: Decimal numbers are not valid. Please enter 1, 2, or 0.");
                    Console.Write("Enter your choice: ");
                    continue;
                }

                string lowerInput = input.ToLower();
                if (lowerInput == "true" || lowerInput == "false")
                {
                    Console.WriteLine("Error: Boolean values are not valid. Please enter 1, 2, or 0.");
                    Console.Write("Enter your choice: ");
                    continue;
                }

                Console.WriteLine("Error: '" + input + "' is not valid. Please enter 1, 2, or 0.");
                Console.Write("Enter your choice: ");
            }
        }

        static void HandleSignup()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("         USER REGISTRATION              ");
            Console.WriteLine("========================================");
            Console.WriteLine();

            string username = GetValidUsername();
            if (username == null) return;

            if (registeredUsers.ContainsKey(username))
            {
                Console.WriteLine();
                Console.WriteLine("Error: Username '" + username + "' is already taken.");
                Console.WriteLine("       Please choose a different username.");
                return;
            }

            string password = GetValidPassword();
            if (password == null) return;

            Console.WriteLine();
            Console.Write("Confirm password: ");
            string confirmPassword = ReadPassword();

            if (password != confirmPassword)
            {
                Console.WriteLine();
                Console.WriteLine("Error: Passwords do not match. Registration cancelled.");
                return;
            }

            registeredUsers[username] = password;

            Console.WriteLine();
            Console.WriteLine("Registration successful! Welcome, " + username + "!");
            Console.WriteLine("You can now log in with your credentials.");
        }

        static string GetValidUsername()
        {
            while (true)
            {
                Console.Write("Enter username (3-15 chars, lowercase, digits, underscores only): ");
                string username = Console.ReadLine();

                if (username == null)
                {
                    Console.WriteLine("Error: Username cannot be null.");
                    continue;
                }

                username = username.Trim();

                if (string.IsNullOrWhiteSpace(username))
                {
                    Console.WriteLine("Error: Username cannot be empty.");
                    continue;
                }

                if (username.Length < MinUsernameLength)
                {
                    Console.WriteLine("Error: Username must be at least " + MinUsernameLength + " characters long.");
                    continue;
                }

                if (username.Length > MaxUsernameLength)
                {
                    Console.WriteLine("Error: Username cannot exceed " + MaxUsernameLength + " characters.");
                    continue;
                }

                bool hasUppercase = false;
                foreach (char c in username)
                {
                    if (char.IsUpper(c))
                    {
                        hasUppercase = true;
                        break;
                    }
                }

                if (hasUppercase)
                {
                    Console.WriteLine("Error: Username cannot contain uppercase letters.");
                    continue;
                }

                int underscoreCount = 0;
                foreach (char c in username)
                {
                    if (c == '_') underscoreCount++;
                }

                if (underscoreCount > MaxUnderscores)
                {
                    Console.WriteLine("Error: Username cannot contain more than " + MaxUnderscores + " underscores.");
                    continue;
                }

                bool hasInvalidChars = false;
                foreach (char c in username)
                {
                    if (!char.IsLower(c) && !char.IsDigit(c) && c != '_')
                    {
                        hasInvalidChars = true;
                        break;
                    }
                }

                if (hasInvalidChars)
                {
                    Console.WriteLine("Error: Username can only contain lowercase letters, digits, and underscores.");
                    Console.WriteLine("       Special characters are not allowed.");
                    continue;
                }

                return username;
            }
        }

        static string GetValidPassword()
        {
            while (true)
            {
                Console.Write("Enter password: ");
                string password = ReadPassword();

                if (password == null)
                {
                    Console.WriteLine("Error: Password cannot be null.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("Error: Password cannot be empty.");
                    continue;
                }

                if (password.Length < 4)
                {
                    Console.WriteLine("Error: Password must be at least 4 characters long.");
                    continue;
                }

                return password;
            }
        }

        static void HandleLogin()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("           USER LOGIN                   ");
            Console.WriteLine("========================================");
            Console.WriteLine();

            if (registeredUsers.Count == 0)
            {
                Console.WriteLine("Error: No accounts exist in the system.");
                Console.WriteLine("       Please register an account first (Option 2).");
                return;
            }

            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            if (username != null)
                username = username.Trim();
            else
                username = "";

            Console.Write("Enter password: ");
            string password = ReadPassword();

            if (registeredUsers.ContainsKey(username))
            {
                if (registeredUsers[username] == password)
                {
                    Console.WriteLine();
                    Console.WriteLine("Login successful! Welcome back, " + username + "!");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Error: Incorrect password.");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error: Account '" + username + "' does not exist.");
                Console.WriteLine("       Please check your username or register a new account.");
            }
        }

        static string ReadPassword()
        {
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Remove(password.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                }
                else if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            } while (true);

            return password.ToString();
        }
    }
}