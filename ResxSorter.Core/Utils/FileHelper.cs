using System.Collections.Frozen;

namespace ResxSorter.Core.Utils;

public static class FileHelper
{
    public static FrozenSet<string> GetFileNamesFromArgs(string[] args)
    {
        return args.ToFrozenSet();
    }
}