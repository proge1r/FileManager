public class FileSearcher
{
    public List<string> SearchFiles(string path, string mask)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be empty");

        if (string.IsNullOrWhiteSpace(mask))
            throw new ArgumentException("Mask cannot be empty");

        if (!Directory.Exists(path))
            throw new DirectoryNotFoundException("Directory does not exist");

        return Directory.GetFiles(path, mask, SearchOption.AllDirectories).ToList();
    }
}
