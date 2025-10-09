public class SortHandler
{
    // passed in from the git hook
    public required string[] Files { get; init; } = [];

    private static readonly CancellationToken _calcellationToken = new();

    public async Task RunAsync()
    {
        FrozenSet<string> filePaths = FileHelper.GetFileNamesFromArgs(Files);

        foreach (var filePath in filePaths)
        {
            try
            {
                XDocument? sortedDoc = null;

                using (var stream = new StreamReader(filePath))
                {
                    var doc = await XDocument.LoadAsync(stream, LoadOptions.PreserveWhitespace, _calcellationToken);

                    sortedDoc = ResxSorter.SortDataByName(doc);
                }

                using (var stream = new StreamWriter(filePath))
                {
                    await sortedDoc.SaveAsync(stream, SaveOptions.None, _calcellationToken);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }
        }

        await Task.CompletedTask;
    }
}
