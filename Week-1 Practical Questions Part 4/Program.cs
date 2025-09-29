using System;

class LeapYearChecker
{
    static void Main()
    {
        Console.Write("Enter a year to check if it's a leap year: ");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int year))
        {
            CheckLeapYear(year);
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer year.");
        }
    }

    static void CheckLeapYear(int year)
    {
        if (year < 0)
        {
            Console.WriteLine($"Year {year} is invalid. Please enter a non-negative year.");
        }
        else if (year % 4 == 0 && year % 100 != 0)
        {
            Console.WriteLine($"Year {year} is a leap year.");
        }
        else if (year % 400 == 0)
        {
            Console.WriteLine($"Year {year} is a leap year.");
        }
        else
        {
            Console.WriteLine($"Year {year} is not a leap year.");
        }
    }
}
