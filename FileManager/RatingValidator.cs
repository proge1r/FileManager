using System.Text.RegularExpressions;

public class RatingValidator
{
    private static readonly Regex regex = new(@"^(1[0-2]|[1-9])$");

    public bool IsValid(string rating)
    {
        return !string.IsNullOrWhiteSpace(rating) && regex.IsMatch(rating);
    }
}
