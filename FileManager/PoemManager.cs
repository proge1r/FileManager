using System.Text.Json;

public class PoemManager
{
    private List<Poem> poems = new();

    public void Add(Poem poem) => poems.Add(poem);
    public void Remove(string title) => poems.RemoveAll(p => p.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

    public void Update(string title, Poem newData)
    {
        var p = poems.FirstOrDefault(x => x.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        if (p != null)
        {
            p.Author = newData.Author;
            p.Year = newData.Year;
            p.Text = newData.Text;
            p.Theme = newData.Theme;
        }
    }

    public IEnumerable<Poem> SearchByTitle(string title) =>
        poems.Where(p => p.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Poem> SearchByAuthor(string author) =>
        poems.Where(p => p.Author.Contains(author, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Poem> SearchByTheme(string theme) =>
        poems.Where(p => p.Theme.Contains(theme, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Poem> SearchByWord(string word) =>
        poems.Where(p => p.Text.Contains(word, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Poem> SearchByYear(int year) =>
        poems.Where(p => p.Year == year);

    public IEnumerable<Poem> SearchByLength(int minLength) =>
        poems.Where(p => p.Text.Length >= minLength);

    public void SaveJson(string path) =>
        File.WriteAllText(path, JsonSerializer.Serialize(poems, new JsonSerializerOptions { WriteIndented = true }));

    public void LoadJson(string path)
    {
        if (File.Exists(path))
        {
            poems = JsonSerializer.Deserialize<List<Poem>>(File.ReadAllText(path)) ?? new List<Poem>();
        }
    }

    public void SaveReport(string path, IEnumerable<Poem> list)
    {
        var lines = list.Select(p => @$"Theme: {p.Theme}
* {p.Title} — {p.Author} ({p.Year})");
        File.WriteAllLines(path, lines);
    }
}
