using System;

public static class Runner8
{
    public static void Run()
    {
        Console.WriteLine("\n------- Restaurant Review Form -------");

        var review = new RestaurantReview();

        Console.Write("Enter your Nick: ");
        review.Nick = Console.ReadLine() ?? "";

        Console.Write("Enter your Email: ");
        review.Email = Console.ReadLine() ?? "";

        Console.Write("Enter your Phone number (+123456789): ");
        review.UserPhone = Console.ReadLine() ?? "";

        Console.Write("Enter Restaurant Name: ");
        review.RestaurantName = Console.ReadLine() ?? "";

        Console.Write("Enter Restaurant Address: ");
        review.RestaurantAddress = Console.ReadLine() ?? "";

        Console.Write("Enter Cuisine Type: ");
        review.Cuisine = Console.ReadLine() ?? "";

        Console.Write("Enter Restaurant Phone number (+123456789): ");
        review.RestaurantPhone = Console.ReadLine() ?? "";

        Console.Write("Enter Rating (1 to 12): ");
        review.Rating = Console.ReadLine() ?? "";

        Console.Write("Enter your Review: ");
        review.ReviewText = Console.ReadLine() ?? "";

        if (review.Validate(out string error))
        {
            try
            {
                review.Save("restaurant_reviews.txt");
                Console.WriteLine("Review saved successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving review: " + ex.Message);
            }
        }
        else
        {
            Console.WriteLine("Validation failed: " + error);
        }
    }
}
