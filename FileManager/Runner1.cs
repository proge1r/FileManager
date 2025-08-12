public static class Runner1
{
    public static void Run()
    {
        var manager = new PoemManager();
        var theme = "Programming";

        try
        {
            manager.Add(new Poem
            {
                Title = "Coding with moon",
                Author = "Nate Nigthen",
                Year = 2025,
                Text = "And now, darkness comes, the moon shines among the stars and...",
                Theme = theme
            });
            Console.WriteLine("Added the poem");
        }
        catch (Exception)
        {
            Console.WriteLine("Failed to add the poem");
        }
        //----------------------------------------------------------//
        try
        {
            manager.SaveJson("poems.json");
            Console.WriteLine("Collection saved");
        }
        catch (Exception)
        {
            Console.WriteLine("Couldn't save the collection");
        }
        //----------------------------------------------------------//
        try
        {
            manager.LoadJson("poems.json");
            Console.WriteLine("Collection loaded");
        }
        catch (Exception)
        {
            Console.WriteLine("Failed to load the collection");
        }
        //----------------------------------------------------------//
        try
        {
            var found = manager.SearchByTheme(theme).ToList();
            if (found.Any())
            {
                Console.WriteLine($"Found poems with theme '{theme}':");
                foreach (var p in found)
                {
                    Console.WriteLine($"* {p.Title} — {p.Author} ({p.Year})");
                }
            }
            else
            {
                Console.WriteLine($"No poems found for theme '{theme}'");
            }

            manager.SaveReport("report.txt", found);
            Console.WriteLine("Report saved");
        }
        catch (Exception)
        {
            Console.WriteLine("Couldn't find poems or save report");
        }
    }
}
