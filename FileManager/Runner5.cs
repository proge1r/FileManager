using System;

public static class Runner5
{
    public static void Run()
    {
        Console.WriteLine("\n------- Address Validator -------");
        Console.WriteLine("Enter restaurant address:");
        string address = Console.ReadLine() ?? "";

        var validator = new AddressValidator();
        if (validator.IsValid(address))
            Console.WriteLine("Address is valid");
        else
            Console.WriteLine("Address is invalid. Only English letters and digits allowed");
    }
}
