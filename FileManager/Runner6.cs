using System;

public static class Runner6
{
    public static void Run()
    {
        Console.WriteLine("\n------- Cuisine Validator -------");
        Console.WriteLine("Enter cuisine name:");
        string cuisine = Console.ReadLine() ?? "";

        var validator = new CuisineValidator();

        if (validator.IsValid(cuisine))
            Console.WriteLine("Cuisine name is valid");
        else
            Console.WriteLine("Invalid cuisine name. Only English letters allowed");
    }
}
