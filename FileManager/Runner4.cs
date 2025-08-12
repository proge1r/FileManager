using System;

public static class Runner4
{
    public static void Run()
    {
        Console.WriteLine("\n------- Name Validator -------");
        Console.Write("Enter restaurant name: ");
        string? name = Console.ReadLine();

        if (RestaurantValidator.IsValidName(name))
            Console.WriteLine("Valid restaurant name");
        else
            Console.WriteLine("Invalid restaurant name: contains forbidden characters: %, &, ), (");
    }
}
