using FluentAssertions;
using ResxSorter.Core.Sorting;
using ResxSorter.Core.Utils;
using System.Collections.Frozen;
using System.Text;
using System.Xml.Linq;

namespace ResxSorter.Tests.Sorting;

public class SortHandlerTests
{
    [Fact]
    public async Task RunAsync_SingleFile_SortsAndSavesCorrectly()
    {
        // Arrange
        var inputXml = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
              <!-- Comment 1 -->
              <schema />
              <resheader name="version">1.0</resheader>
              <data name="ZData"><value>TestZ</value></data>
              <data name="AData"><value>TestA</value></data>
            </root>
            """;
        var expectedXml = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
              <!-- Comment 1 -->
              <schema />
              <resheader name="version">1.0</resheader>
              <data name="AData"><value>TestA</value></data>
              <data name="ZData"><value>TestZ</value></data>
            </root>
            """;

        var fileName = "test.resx";
        var outputStream = new MemoryStream();
        var inputStream = new MemoryStream(Encoding.UTF8.GetBytes(inputXml));

        var sortHandler = new TestableSortHandler(
            readFunc: _ => new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(inputXml))),
            writeFunc: _ => new StreamWriter(outputStream, leaveOpen: true));

        await sortHandler.RunAsync([fileName]);

        outputStream.Position = 0;
        var outputXml = await XDocument.LoadAsync(new StreamReader(outputStream), LoadOptions.None, default);
        var expectedDoc = XDocument.Parse(expectedXml);

        outputXml.ToString(SaveOptions.None)
            .Should()
            .BeEquivalentTo(expectedDoc.ToString(SaveOptions.None));

        outputXml.Root!.Elements("data")
            .Select(e => e.Attribute("name")!.Value)
            .Should()
            .Equal("AData", "ZData");
    }

    [Fact]
    public async Task RunAsync_MultipleFiles_ProcessesAllFiles()
    {
        var inputXml = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
              <data name="ZData"><value>Test</value></data>
              <data name="AData"><value>Test</value></data>
            </root>
            """;
        string[] fileNames = ["file1.resx", "file2.resx"];
        var outputStreams = new Dictionary<string, MemoryStream>
        {
            { "file1.resx", new MemoryStream() },
            { "file2.resx", new MemoryStream() }
        };

        var sortHandler = new TestableSortHandler(
            readFunc: _ => new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(inputXml))),
            writeFunc: fileName => new StreamWriter(outputStreams[fileName], leaveOpen: true));

        await sortHandler.RunAsync(fileNames);

        foreach (var stream in outputStreams.Values)
        {
            stream.Position = 0;
            var outputXml = await XDocument.LoadAsync(new StreamReader(stream), LoadOptions.PreserveWhitespace, default);
            outputXml.Root!.Elements("data")
                .Select(e => e.Attribute("name")!.Value)
                .Should()
                .Equal("AData", "ZData");
        }
    }

    [Fact]
    public async Task RunAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        var cts = new CancellationTokenSource();
        var sortHandler = new TestableSortHandler(
            readFunc: _ => new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("<root></root>"))),
            writeFunc: _ => new StreamWriter(new MemoryStream(), leaveOpen: true));

        cts.Cancel();

        Func<Task> act = () => sortHandler.RunAsync(["test.resx"], cts.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task RunAsync_EmptyFileNames_DoesNotThrow()
    {
        var sortHandler = new SortHandler();

        Func<Task> runAsync = () => sortHandler.RunAsync([]);

        await runAsync.Should().NotThrowAsync();
    }

    [Fact]
    public async Task RunAsync_NullFileNames_ThrowsArgumentNullException()
    {
        var sortHandler = new SortHandler();

        Func<Task> runAsync = () => sortHandler.RunAsync(null!);

        await runAsync.Should().ThrowAsync<ArgumentNullException>();
    }
}

public class TestableSortHandler(Func<string, StreamReader> readFunc, Func<string, StreamWriter> writeFunc) : ISortHandler
{
    private readonly Func<string, StreamReader> _readFunc = readFunc;
    private readonly Func<string, StreamWriter> _writeFunc = writeFunc;

    public async Task RunAsync(string[] fileNames, CancellationToken cancellationToken = default)
    {
        FrozenSet<string> filePaths = FileHelper.GetFileNamesFromArgs(fileNames);

        foreach (var filePath in filePaths)
        {
            XDocument? sortedDoc = null;

            using (var stream = _readFunc(filePath))
            {
                var doc = await XDocument.LoadAsync(stream, LoadOptions.PreserveWhitespace, cancellationToken);
                sortedDoc = Sorter.SortDataByName(doc);
            }

            using (var stream = _writeFunc(filePath))
            {
                await sortedDoc.SaveAsync(stream, SaveOptions.None, cancellationToken);
                await stream.FlushAsync(cancellationToken);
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
            using var stream = _readFunc(filePath);
            var doc = await XDocument.LoadAsync(stream, LoadOptions.PreserveWhitespace, cancellationToken);
            var sorted = Sorter.SortDataByName(doc);
            if (!XNode.DeepEquals(doc, sorted))
            {
                unsorted.Add(filePath);
            }
        }
        return unsorted;
    }
}