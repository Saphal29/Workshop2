  using System;

class Task5
{
    static void Main()
    {
        // Create a DateTime variable for your birthdate
        DateTime birthDate = new DateTime(2003, 6, 15); // change this to your actual birthdate

        // Create a DateTime variable for the current date and time
        DateTime currentDate = DateTime.Now;

        // Calculate age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.TotalDays / 365.25); // Approximate conversion to years

        // Print details
        Console.WriteLine("Birthdate: " + birthDate.ToShortDateString());
        Console.WriteLine("Current Date: " + currentDate);
        Console.WriteLine("Age (in years): " + ageInYears);

        // Add 10 days to the birthdate
        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine("Birthdate + 10 days: " + newDate.ToShortDateString());
    }
}
