using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Threading.Tasks;

namespace ChatBot.Validators
{
    public static class TaskValidator
    {
        public static bool ValidateUserName(string name, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Name cannot be empty.";
                return false;
            }
            var trimmed = name.Trim();
            if (trimmed.Length < 3 || trimmed.Length > 14)
            {
                error = "Name must be between 3 and 14 characters.";
                return false;
            }
            return true;
        }

        public static bool IsYes(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            input = input.Trim().ToLower();
            return input == "yes" || input == "y";
        }

        public static bool IsNo(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            input = input.Trim().ToLower();
            return input == "no" || input == "n";
        }

        public static bool ValidateTaskTitle(string input, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Title cannot be empty.";
                return false;
            }
            if (input.Length > 30)
            {
                error = "Title must be less than 30 characters.";
                return false;
            }
            return true;
        }

        public static bool ValidateTaskDetails(string details, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(details))
            {
                error = "Task details cannot be empty.";
                return false;
            }
            if (details.Trim().Length < 5)
            {
                error = "Please provide more detail for the task.";
                return false;
            }
            return true;
        }

        public static bool ValidateTaskDescription(string input, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Description cannot be empty.";
                return false;
            }
            if (input.Length > 200)
            {
                error = "Description must be less than 200 characters.";
                return false;
            }
            return true;
        }

        public static bool ValidateTaskReminder(string input, out string error)
        {
            // Delegate to TryParseTaskReminder which performs normalization, parsing and future-date check
            error = string.Empty;
            return TryParseTaskReminder(input, out _, out error);
        }

        // Attempts to parse the reminder input and returns the parsed DateTime when successful.
        public static bool TryParseTaskReminder(string input, out DateTime result, out string error)
        {
            result = default;
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Reminder cannot be empty.";
                return false;
            }

            // Normalize input: allow YYYY/MM/DD by appending a default time
            string normalized = input.Trim();
            if (Regex.IsMatch(normalized, "^\\d{4}/\\d{2}/\\d{2}$"))
            {
                normalized += " 00:00";
            }

            if (!DateTime.TryParseExact(normalized,
                                        "yyyy/MM/dd HH:mm",
                                        CultureInfo.InvariantCulture,
                                        DateTimeStyles.None,
                                        out DateTime dt))
            {
                error = "Please provide the date and time for the reminder in the format 'YYYY/MM/DD HH:mm'.";
                return false;
            }

            if (dt <= DateTime.Now)
            {
                error = "Reminder must be a future date/time.";
                return false;
            }

            result = dt;
            return true;
        }

        public static bool ValidateTaskDeletion(string input, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(input))
            {
                error = "Task ID cannot be empty.";
                return false;
            }

            if (!int.TryParse(input, out _))
            {
                error = "Task ID must be a valid integer.";
                return false;
            }
            return true;
        }
    }
}
