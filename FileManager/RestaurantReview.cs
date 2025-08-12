using System;
using System.IO;
using System.Text.RegularExpressions;

public class RestaurantReview
{
    private static readonly Regex NickRegex = new(@"^\w{3,20}$"); // Ник — 3-20 символов, буквы, цифры, _
    private static readonly Regex EmailRegex = new(@"^[\w\.-]+@[\w\.-]+\.\w{2,}$");
    private static readonly Regex PhoneRegex = new(@"^\+?\d{7,15}$"); // Телефон с + и 7-15 цифр
    private static readonly Regex NameRegex = new(@"^[^%&()]+$"); // Без символов %, &, (, )
    private static readonly Regex AddressRegex = new(@"^[A-Za-z0-9\s,.-]+$"); // Только английские буквы, цифры, пробел, запятая, точка, дефис
    private static readonly Regex CuisineRegex = new(@"^[A-Za-z]+$"); // Только буквы (кухня)
    private static readonly Regex RatingRegex = new(@"^(1[0-2]|[1-9])$"); // Оценка 1-12

    public string? Nick { get; set; }
    public string? Email { get; set; }
    public string? UserPhone { get; set; }
    public string? RestaurantName { get; set; }
    public string? RestaurantAddress { get; set; }
    public string? Cuisine { get; set; }
    public string? RestaurantPhone { get; set; }
    public string? Rating { get; set; }
    public string? ReviewText { get; set; }


    public bool Validate(out string error)
    {
        if (!NickRegex.IsMatch(Nick))
        {
            error = "Invalid nick (3-20 letters, digits, or underscore).";
            return false;
        }
        if (!EmailRegex.IsMatch(Email))
        {
            error = "Invalid email format.";
            return false;
        }
        if (!PhoneRegex.IsMatch(UserPhone))
        {
            error = "Invalid user phone number.";
            return false;
        }
        if (!NameRegex.IsMatch(RestaurantName))
        {
            error = "Restaurant name contains forbidden characters (% & ( )).";
            return false;
        }
        if (!AddressRegex.IsMatch(RestaurantAddress))
        {
            error = "Restaurant address invalid (only English letters, digits, spaces, , . - allowed).";
            return false;
        }
        if (!CuisineRegex.IsMatch(Cuisine))
        {
            error = "Cuisine name must contain only letters.";
            return false;
        }
        if (!PhoneRegex.IsMatch(RestaurantPhone))
        {
            error = "Invalid restaurant phone number.";
            return false;
        }
        if (!RatingRegex.IsMatch(Rating))
        {
            error = "Rating must be a number from 1 to 12.";
            return false;
        }
        // ReviewText можно пропускать без проверки, либо добавить ограничение на длину

        error = string.Empty;
        return true;
    }

    public void Save(string path)
    {
        string content =
$@"Nick: {Nick}
Email: {Email}
User Phone: {UserPhone}
Restaurant Name: {RestaurantName}
Restaurant Address: {RestaurantAddress}
Cuisine: {Cuisine}
Restaurant Phone: {RestaurantPhone}
Rating: {Rating}
Review:
{ReviewText}
-----------------------------";

        File.AppendAllText(path, content + Environment.NewLine);
    }
}
