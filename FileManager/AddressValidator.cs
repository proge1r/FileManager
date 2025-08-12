using System.Text.RegularExpressions;

public class AddressValidator
{
    private static readonly Regex regex = new(@"^[A-Za-z0-9\s]+$");

    public bool IsValid(string address)
    {
        return !string.IsNullOrWhiteSpace(address) && regex.IsMatch(address);
    }
}
