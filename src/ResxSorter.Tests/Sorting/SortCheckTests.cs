using System.IO;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using ResxSorter.Core.Sorting;
using Xunit;

namespace ResxSorter.Core.Tests.Sorting;

public class SortCheckTests
{
    [Fact]
    public async Task CheckAsync_UnsortedFile_ReturnsFileName()
    {
                var unsortedXml = """
                        <?xml version="1.0" encoding="utf-8"?>
                        <root>
                            <data name="ZData"><value>TestZ</value></data>
                            <data name="AData"><value>TestA</value></data>
                        </root>
                        """;

        var tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".resx");
        await File.WriteAllTextAsync(tempPath, unsortedXml, Encoding.UTF8);

        var handler = new SortHandler();
        var result = await handler.CheckAsync([tempPath]);

        result.Should().ContainSingle().Which.Should().Be(tempPath);

        File.Delete(tempPath);
    }

    [Fact]
    public async Task CheckAsync_SortedFile_ReturnsEmpty()
    {
                var sortedXml = """
                        <?xml version="1.0" encoding="utf-8"?>
                        <root>
                            <data name="AData"><value>TestA</value></data>
                            <data name="ZData"><value>TestZ</value></data>
                        </root>
                        """;

        var tempPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".resx");
        await File.WriteAllTextAsync(tempPath, sortedXml, Encoding.UTF8);

        var handler = new SortHandler();
        var result = await handler.CheckAsync([tempPath]);

        result.Should().BeEmpty();

        File.Delete(tempPath);
    }
}
