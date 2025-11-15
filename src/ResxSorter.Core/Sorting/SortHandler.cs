using ResxSorter.Core.Utils;
using System.Collections.Frozen;
using System.Xml.Linq;

namespace ResxSorter.Core.Sorting;

public interface ISortHandler
{
    Task RunAsync(string[] fileNames, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> CheckAsync(string[] fileNames, CancellationToken cancellationToken = default);
}

public class SortHandler : ISortHandler
{
    public async Task RunAsync(string[] fileNames, CancellationToken cancellationToken = default)
    {
        FrozenSet<string> filePaths = FileHelper.GetFileNamesFromArgs(fileNames);

        foreach (var filePath in filePaths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            XDocument? sortedDoc = null;

            using (var stream = new StreamReader(filePath))
            {
                var doc = await XDocument.LoadAsync(stream, LoadOptions.PreserveWhitespace, cancellationToken);
                sortedDoc = Sorter.SortDataByName(doc);
            }

            using (var stream = new StreamWriter(filePath))
            {
                await sortedDoc.SaveAsync(stream, SaveOptions.None, cancellationToken);
            }
        }
    }

    public async Task<IReadOnlyList<string>> CheckAsync(string[] fileNames, CancellationToken cancellationToken = default)
    {
        FrozenSet<string> filePaths = FileHelper.GetFileNamesFromArgs(fileNames);
        var unsorted = new List<string>();

        foreach (var filePath in filePaths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var stream = new StreamReader(filePath);
            var doc = await XDocument.LoadAsync(stream, LoadOptions.PreserveWhitespace, cancellationToken);
            var sorted = Sorter.SortDataByName(doc);
            if (IsOrderingDifferent(doc, sorted))
            {
                unsorted.Add(filePath);
            }
        }

        return unsorted;
    }

    private static bool IsOrderingDifferent(XDocument original, XDocument sorted)
    {
        static IEnumerable<string> Extract(XDocument doc)
        {
            if (doc.Root is null) return Array.Empty<string>();
            return doc.Root
                .Elements()
                .Where(e => e.Name.LocalName is "assembly" or "metadata" or "data")
                .Select(e => e.Name.LocalName + ":" + (e.Attribute("name")?.Value ?? string.Empty));
        }

        var originalSeq = Extract(original).ToArray();
        var sortedSeq = Extract(sorted).ToArray();
        if (originalSeq.Length != sortedSeq.Length) return true;
        for (int i = 0; i < originalSeq.Length; i++)
        {
            if (!string.Equals(originalSeq[i], sortedSeq[i], StringComparison.Ordinal))
            {
                return true;
            }
        }
        return false;
    }
}