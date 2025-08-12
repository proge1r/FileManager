using System;

public static class Runner7
{
    public static void Run()
    {
        Console.WriteLine("Rating Validator");
        Console.WriteLine("Enter restaurant rating (1 to 12):");
        string rating = Console.ReadLine() ?? "";

        var validator = new RatingValidator();

        if (validator.IsValid(rating))
            Console.WriteLine("Rating is valid");
        else
            Console.WriteLine("Invalid rating. Enter a number from 1 to 12");
    }
}
