using System;
using System.IO;

public static class FileDeleter
{
    public static void Run()
    {
        Console.WriteLine("\n------ File Deleter ------");

        Console.Write("Enter folder path: ");
        string folderPath = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter delete mask (e.g. *.txt): ");
        string mask = Console.ReadLine() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(folderPath) || string.IsNullOrWhiteSpace(mask))
        {
            Console.WriteLine("Invalid path or mask");
            return;
        }

        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine("Folder does not exist");
            return;
        }

        try
        {
            string[] files = Directory.GetFiles(folderPath, mask, SearchOption.AllDirectories);
            foreach (string file in files)
            {
                File.Delete(file);
                Console.WriteLine($"Deleted: {file}");
            }

            string[] directories = Directory.GetDirectories(folderPath, "*", SearchOption.AllDirectories);
            foreach (string dir in directories)
            {
                if (Directory.GetFiles(dir).Length == 0 && Directory.GetDirectories(dir).Length == 0)
                {
                    Directory.Delete(dir);
                    Console.WriteLine($"Removed empty folder: {dir}");
                }
            }

            Console.WriteLine("Operation completed successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
