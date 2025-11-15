using System.Collections.Frozen;
using FluentAssertions;
using ResxSorter.Core.Utils;
using Xunit;

namespace ResxSorter.Core.Tests.Utils;

public class FileHelperTests
{
    [Fact]
    public void GetFileNamesFromArgs_ValidArgs_ReturnsFrozenSetWithFileNames()
    {
        string[] args = ["file1.resx", "file2.resx", "file3.resx"];

        FrozenSet<string> result = FileHelper.GetFileNamesFromArgs(args);

        result.Should()
            .HaveCount(3)
            .And.Contain(["file1.resx", "file2.resx", "file3.resx"])
            .And.OnlyContain(x => x.EndsWith(".resx"));
    }

    [Fact]
    public void GetFileNamesFromArgs_EmptyArgs_ReturnsEmptyFrozenSet()
    {
        string[] args = [];

        FrozenSet<string> result = FileHelper.GetFileNamesFromArgs(args);

        result.Should().BeEmpty();
    }

    [Fact]
    public void GetFileNamesFromArgs_DuplicateFilePaths_ReturnsFrozenSetWithUniquePaths()
    {
        string[] args = ["file1.resx", "file1.resx", "file2.resx"];

        FrozenSet<string> result = FileHelper.GetFileNamesFromArgs(args);

        result.Should()
            .HaveCount(2)
            .And.Contain(["file1.resx", "file2.resx"])
            .And.NotContainNulls();
    }

    [Fact]
    public void GetFileNamesFromArgs_NullArgs_ThrowsArgumentNullException()
    {
        string[] args = null!;

        Action getFileNamesFromArgs = () => FileHelper.GetFileNamesFromArgs(args);

        getFileNamesFromArgs.Should().Throw<ArgumentNullException>();
    }
}