public static class FileHelper
{
    public static FrozenSet<string> GetFileNamesFromArgs(string[] args)
    {
        List<string> filePaths = [.. args];

        return filePaths.ToFrozenSet();
    }
}
