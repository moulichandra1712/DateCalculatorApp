using System;
using DateCalculatorApp.Models;

namespace DateCalculatorApp.Services
{
    // Self-contained test runner to execute unit tests on the custom date calculation logic.
    // Useful for interviewers to quickly verify implementation correctness without external testing frameworks.
    public static class DateCalculatorTests
    {
        public static bool RunTests()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("          Running Built-in Unit Tests             ");
            Console.WriteLine("==================================================");

            DateCalculatorService service = new DateCalculatorService();
            int passed = 0;
            int failed = 0;

            // Define test cases
            Action[] tests = new Action[]
            {
                // Leap year check tests
                () => AssertTrue(service.IsLeapYear(2024), "LeapYear_2024_ShouldBeTrue"),
                () => AssertFalse(service.IsLeapYear(2023), "LeapYear_2023_ShouldBeFalse"),
                () => AssertTrue(service.IsLeapYear(2000), "LeapYear_2000_ShouldBeTrue"),
                () => AssertFalse(service.IsLeapYear(1900), "LeapYear_1900_ShouldBeFalse"),

                // Parsing tests
                () => AssertEquals(service.ParseDate("31/01/2016"), new CustomDate(31, 1, 2016), "ParseDate_ValidDate"),
                () => AssertThrows<FormatException>(() => service.ParseDate("31/1/2016"), "ParseDate_InvalidDayLength"),
                () => AssertThrows<FormatException>(() => service.ParseDate("31/01/16"), "ParseDate_InvalidYearLength"),
                () => AssertThrows<FormatException>(() => service.ParseDate("31/aa/2016"), "ParseDate_NonDigits"),
                () => AssertThrows<ArgumentOutOfRangeException>(() => service.ParseDate("31/02/2016"), "ParseDate_InvalidDayForMonth"),
                () => AssertThrows<ArgumentOutOfRangeException>(() => service.ParseDate("29/02/2023"), "ParseDate_Feb29NonLeapYear"),
                () => AssertThrows<ArgumentOutOfRangeException>(() => service.ParseDate("01/00/2023"), "ParseDate_Month0Invalid"),
                () => AssertThrows<ArgumentOutOfRangeException>(() => service.ParseDate("01/13/2023"), "ParseDate_Month13Invalid"),
                () => AssertThrows<ArgumentOutOfRangeException>(() => service.ParseDate("01/01/0000"), "ParseDate_Year0Invalid"),

                // AddDays calculation tests
                () => AssertEquals(service.AddDays(new CustomDate(31, 1, 2016), 1), new CustomDate(1, 2, 2016), "AddDays_31/01/2016_Plus_1"),
                () => AssertEquals(service.AddDays(new CustomDate(28, 2, 2024), 1), new CustomDate(29, 2, 2024), "AddDays_28/02/2024_Plus_1_Leap"),
                () => AssertEquals(service.AddDays(new CustomDate(28, 2, 2023), 1), new CustomDate(1, 3, 2023), "AddDays_28/02/2023_Plus_1_NonLeap"),
                () => AssertEquals(service.AddDays(new CustomDate(31, 12, 2025), 1), new CustomDate(1, 1, 2026), "AddDays_YearEndTransition"),
                () => AssertEquals(service.AddDays(new CustomDate(1, 1, 2020), 365), new CustomDate(31, 12, 2020), "AddDays_FullLeapYear_365Days"),
                () => AssertEquals(service.AddDays(new CustomDate(1, 1, 2021), 365), new CustomDate(1, 1, 2022), "AddDays_FullNonLeapYear_365Days"),
                () => AssertEquals(service.AddDays(new CustomDate(31, 12, 2025), 0), new CustomDate(31, 12, 2025), "AddDays_ZeroDays"),
                () => AssertEquals(service.AddDays(new CustomDate(1, 1, 2020), 1000), new CustomDate(27, 9, 2022), "AddDays_LargeAddition_1000Days"),
                () => AssertThrows<ArgumentOutOfRangeException>(() => service.AddDays(new CustomDate(1, 1, 2020), -5), "AddDays_NegativeDaysThrows")
            };

            foreach (var test in tests)
            {
                try
                {
                    test();
                    passed++;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[FAIL] {ex.Message}");
                    Console.ResetColor();
                    failed++;
                }
            }

            Console.WriteLine("--------------------------------------------------");
            Console.ForegroundColor = failed == 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"Test Run Results: Passed: {passed}, Failed: {failed}");
            Console.ResetColor();
            Console.WriteLine("==================================================\n");

            return failed == 0;
        }

        private static void AssertTrue(bool value, string testName)
        {
            if (!value)
            {
                throw new Exception($"{testName}: Expected true, but got false.");
            }
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"[PASS] {testName}");
            Console.ResetColor();
        }

        private static void AssertFalse(bool value, string testName)
        {
            if (value)
            {
                throw new Exception($"{testName}: Expected false, but got true.");
            }
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"[PASS] {testName}");
            Console.ResetColor();
        }

        private static void AssertEquals<T>(T actual, T expected, string testName)
        {
            if (actual == null && expected == null) return;
            if (actual == null || !actual.Equals(expected))
            {
                throw new Exception($"{testName}: Expected: {expected}, but got: {actual}");
            }
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"[PASS] {testName}");
            Console.ResetColor();
        }

        private static void AssertThrows<TException>(Action action, string testName) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"[PASS] {testName} (Threw {typeof(TException).Name})");
                Console.ResetColor();
                return;
            }
            catch (Exception ex)
            {
                throw new Exception($"{testName}: Expected {typeof(TException).Name}, but caught {ex.GetType().Name}.");
            }
            throw new Exception($"{testName}: Expected {typeof(TException).Name} was not thrown.");
        }
    }
}
