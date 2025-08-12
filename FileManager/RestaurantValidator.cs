using System.Text.RegularExpressions;

public static class RestaurantValidator
{
    private static readonly string pattern = @"^[^%&)(]+$";

    public static bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        return Regex.IsMatch(name, pattern);
    }
}
