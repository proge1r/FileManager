public static class Runner2
{
    public static void Run()
    {
        Console.WriteLine("\n------ File Searcher ------");
        Console.Write("Enter folder path: ");
        string? path = Console.ReadLine();

        Console.Write("Enter search mask (e.g.  *.txt): ");
        string? mask = Console.ReadLine();

        var searcher = new FileSearcher();

        try
        {
            var files = searcher.SearchFiles(path, mask);

            if (files.Any())
            {
                Console.WriteLine($"Found {files.Count} file(s):");
                foreach (var file in files)
                {
                    Console.WriteLine(file);
                }
            }
            else
            {
                Console.WriteLine("No files found matching the mask");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during search: {ex.Message}");
        }
    }
}
