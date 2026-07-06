using DateCalculatorApp.Models;
using System;

namespace DateCalculatorApp.Services
{
    // Service to handle validation, parsing, and manual calculation of dates.
    public class DateCalculatorService
    {
        // Parses a date string in dd/MM/yyyy format and validates it.
        public CustomDate ParseDate(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Date input cannot be empty or whitespace.");
            }

            string[] parts = input.Split('/');
            if (parts.Length != 3 || parts[0].Length != 2 || parts[1].Length != 2 || parts[2].Length != 4)
            {
                throw new FormatException("Date must be in exactly dd/MM/yyyy format.");
            }

            if (!IsOnlyDigits(parts[0]) || !IsOnlyDigits(parts[1]) || !IsOnlyDigits(parts[2]))
            {
                throw new FormatException("Date components (day, month, year) must contain only digits.");
            }

            if (!int.TryParse(parts[0], out int day) || 
                !int.TryParse(parts[1], out int month) || 
                !int.TryParse(parts[2], out int year))
            {
                throw new FormatException("Date components (day, month, year) must be valid integers.");
            }

            if (year <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(input), "Year must be greater than 0.");
            }

            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(input), $"Month must be between 1 and 12. Received: {month}");
            }

            int maxDays = GetDaysInMonth(month, year);
            if (day < 1 || day > maxDays)
            {
                throw new ArgumentOutOfRangeException(nameof(input), $"Day must be between 1 and {maxDays} for {month:D2}/{year:D4}. Received: {day}");
            }

            return new CustomDate(day, month, year);
        }

        // Adds a number of days to a given custom date manually without built-in libraries.
        public CustomDate AddDays(CustomDate date, int daysToAdd)
        {
            if (daysToAdd < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(daysToAdd), "Days to add must be a non-negative integer.");
            }

            int day = date.Day;
            int month = date.Month;
            int year = date.Year;

            int remainingDays = daysToAdd;

            while (remainingDays > 0)
            {
                int daysInCurrentMonth = GetDaysInMonth(month, year);
                int daysLeftInMonth = daysInCurrentMonth - day;

                if (remainingDays > daysLeftInMonth)
                {
                    // Advance to the 1st day of the next month
                    remainingDays -= (daysLeftInMonth + 1);
                    day = 1;
                    month++;
                    
                    if (month > 12)
                    {
                        month = 1;
                        year++;
                        if (year <= 0) // Safeguard against integer overflow
                        {
                            throw new OverflowException("Year overflow occurred during calculation.");
                        }
                    }
                }
                else
                {
                    // Add remaining days within current month
                    day += remainingDays;
                    remainingDays = 0;
                }
            }

            return new CustomDate(day, month, year);
        }

        // Gets the number of days in a specific month of a specific year.
        public int GetDaysInMonth(int month, int year)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
            }

            switch (month)
            {
                case 4:  // April
                case 6:  // June
                case 9:  // September
                case 11: // November
                    return 30;
                
                case 2:  // February
                    return IsLeapYear(year) ? 29 : 28;
                
                default: // Jan, Mar, May, Jul, Aug, Oct, Dec
                    return 31;
            }
        }

        // Determines if a given year is a leap year based on custom logic.
        public bool IsLeapYear(int year)
        {
            if (year <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(year), "Year must be greater than 0.");
            }

            // - divisible by 400 => leap
            // - divisible by 100 => not leap
            // - divisible by 4 => leap
            // - else not leap
            if (year % 400 == 0)
            {
                return true;
            }
            if (year % 100 == 0)
            {
                return false;
            }
            if (year % 4 == 0)
            {
                return true;
            }
            return false;
        }

        // Helper to verify a string contains only numeric characters.
        private bool IsOnlyDigits(string s)
        {
            foreach (char c in s)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }
}
