using ConsoleAppFramework;
using Microsoft.Extensions.Logging;
using ResxSorter.Core.Sorting;
using ZLogger;

namespace ResxSorter.Commands;

[RegisterCommands]
public class ResxSorterCommands(
    ILogger<ResxSorterCommands> logger,
    ISortHandler sortHandler)
{
    private readonly ILogger<ResxSorterCommands> _logger = logger;
    private readonly ISortHandler _sortHandler = sortHandler;

    /// <summary>
    /// Sorts the provided .resx files.
    /// </summary>
    /// <param name="fileNames">-f, List of .resx files to sort.</param>
    /// <returns>Exit code indicating success or failure.</returns>
    [Command("")]
    public async Task<int> SortCommitedResxFiles([Argument] string[] fileNames = null!)
    {
        _logger.ZLogInformation($"Sorting {fileNames.Length} .resx file(s).");
        await _sortHandler.RunAsync(fileNames);
        _logger.ZLogInformation($"Sorting complete.");
        return 0;
    }

    /// <summary>
    /// Checks if the provided .resx files are sorted.
    /// </summary>
    /// <param name="fileNames">-f, List of .resx files to check.</param>
    /// <returns>Exit code indicating if any files are unsorted.</returns>
    [Command("check")]
    public async Task<int> CheckResxFiles([Argument] string[] fileNames = null!)
    {
        _logger.ZLogInformation($"Checking {fileNames.Length} .resx file(s).");
        var unsorted = await _sortHandler.CheckAsync(fileNames);
        
        if (unsorted.Count > 0)
        {
            foreach (var file in unsorted)
            {
                _logger.ZLogError($"Unsorted: {file}");
            }
            _logger.ZLogError($"{unsorted.Count} unsorted file(s) detected.");
            return 1;
        }
        
        _logger.ZLogInformation($"All files are sorted.");
        return 0;
    }

    [Command("test")]
    public async Task Test()
    {
        _logger.ZLogInformation($"Test command executed.");
        await Task.CompletedTask;
    }
}