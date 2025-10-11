using ResxSorter.Core.Utils;
using System.Collections.Frozen;
using System.Xml.Linq;

namespace ResxSorter.Core.Sorting;

public interface ISortHandler
{
    Task RunAsync(string[] fileNames);
}

public class SortHandler : ISortHandler
{

    private static readonly CancellationToken _cancellationToken = new();

    public async Task RunAsync(string[] fileNames)
    {
        FrozenSet<string> filePaths = FileHelper.GetFileNamesFromArgs(fileNames);

        foreach (var filePath in filePaths)
        {
            XDocument? sortedDoc = null;

            using (var stream = new StreamReader(filePath))
            {
                var doc = await XDocument.LoadAsync(stream, LoadOptions.PreserveWhitespace, _cancellationToken);

                sortedDoc = Sorter.SortDataByName(doc);
            }

            using (var stream = new StreamWriter(filePath))
            {
                await sortedDoc.SaveAsync(stream, SaveOptions.None, _cancellationToken);
            }
        }
    }
}