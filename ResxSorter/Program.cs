using ConsoleAppFramework;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ZLogger;
using ResxSorter.Logging;
using ResxSorter.Core.Sorting;

var app = ConsoleApp.Create();

app.ConfigureServices(x =>
{
    x.AddScoped<ISortHandler, SortHandler>();
});

app.ConfigureLogging(x =>
{
    x.ClearProviders();
    x.SetMinimumLevel(LogLevel.Trace);
    x.AddZLoggerConsole(options => { options.UseCustomPlainTextFormatter(); });
    x.AddZLoggerFile((options, _) =>
    {
        options.UseCustomPlainTextFormatter();
        return "log.txt";
    });
});

app.Run(args);
