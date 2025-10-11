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
    /// 
    /// </summary>
    /// <param name="fileNames">-f, List of .resx files to sort.</param>
    /// <returns></returns>
    [Command("")]
    public async Task SortCommitedResxFiles([Argument] string[] fileNames)
    {
        _logger.ZLogInformation($"Sorting all committed resx files.");

        await _sortHandler.RunAsync(fileNames);

        _logger.ZLogInformation($"All resx files successfully sorted and committed.");
    }

    [Command("test")]
    public async Task Test()
    {
        _logger.ZLogInformation($"Test command executed.");
        await Task.CompletedTask;
    }
}