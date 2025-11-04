using System;

class Task4
{
    static void Main()
    {
        // Create a single-dimensional integer array
        int[] favNumbers = { 9, 3, 42, 17, 25 };

        // Sort the array in ascending order
        Array.Sort(favNumbers);
        Console.WriteLine("Sorted Array (Ascending):");
        foreach (int num in favNumbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine("\n");

        // Reverse the sorted array
        Array.Reverse(favNumbers);
        Console.WriteLine("Reversed Array (Descending):");
        for (int i = 0; i < favNumbers.Length; i++)
        {
            Console.Write(favNumbers[i] + " ");
        }

        Console.WriteLine("\n");

        // Find the position of a specific number
        int searchNumber = 17;
        int index = Array.IndexOf(favNumbers, searchNumber);

        if (index != -1)
            Console.WriteLine($"The number {searchNumber} is found at index {index}.");
        else
            Console.WriteLine($"The number {searchNumber} is not found in the array.");
    }
}
