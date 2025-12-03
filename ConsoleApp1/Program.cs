using System;

public class Task2
{
    public static void Main(string[] args)
    {
        // 2. Declare and initialize the 2D Array (Jagged Array)
        // Row 0. Even numbers
        // Row 1. Odd numbers
        int[][] numberMatrix = new int[][]
        {
            new int[] { 2, 4, 6, 8, 10 },
            new int[] { 1, 3, 5, 7, 9 }
        };

        Console.WriteLine("The number matrix has been initialized.");
        Console.WriteLine("---");

        //

        // 3. & 4. Extract the Digits using the Puzzle Clues

        // Digit 1: The number at Row 1, Index 3.
        // Array access: NumberMatrix[RowIndex][ElementIndex]
        int digit1 = numberMatrix[1][3];

        // Digit 2: The number at Row 0, Index 0,
        int digit2 = numberMatrix[0][0];

        // Digit 3: The number at Row 1, Index 4.
        int digit3 = numberMatrix[1][4];

        Console.WriteLine($"Clue 1 (Row 1, Index 3): {digit1}");
        Console.WriteLine($"Clue 2 (Row 0, Index 0): {digit2}");
        Console.WriteLine($"Clue 3 (Row 1, Index 4): {digit3}");
        Console.WriteLine("---");

        // 5. Combine the Digits (The Key)

        // Convert the integers to strings and combine them to form the final 3-Digit key.
        string finalkey = digit1.ToString() + digit2.ToString() +digit3.ToString();

        // 7. Final Output
        Console.WriteLine($"The final 3-digit key (Password) is : **{finalkey}**");
    }
}