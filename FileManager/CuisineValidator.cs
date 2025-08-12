using System.Text.RegularExpressions;

public class CuisineValidator
{
    private static readonly Regex regex = new(@"^[A-Za-z]+$");

    public bool IsValid(string cuisine)
    {
        return !string.IsNullOrWhiteSpace(cuisine) && regex.IsMatch(cuisine);
    }
}
