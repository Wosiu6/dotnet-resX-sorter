using System.Xml.Linq;
using FluentAssertions;
using ResxSorter.Core.Sorting;
using Xunit;

namespace ResxSorter.Core.Tests.Sorting;

public class SorterTests
{
    [Fact]
    public void SortDataByName_ValidResxWithUnsortedElements_ReturnsSortedDocument()
    {
        var xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
              <!-- Comment 1 -->
              <schema />
              <resheader name="version">1.0</resheader>
              <assembly name="ZAssembly" />
              <assembly name="AAssembly" />
              <metadata name="ZMeta" />
              <metadata name="AMeta" />
              <data name="ZData" />
              <data name="AData" />
              <!-- Comment 2 -->
            </root>
            """;
        var inputDoc = XDocument.Parse(xml);

        var result = Sorter.SortDataByName(inputDoc);

        var root = result.Root;
        root.Should().NotBeNull();

        var nodes = root!.Nodes().ToList();
        var elements = root!.Elements().ToList();

        nodes.OfType<XComment>().Select(c => c.Value.Trim()).Should().Equal("Comment 1", "Comment 2");

        elements.Select(e => e.Name.LocalName).Should().Equal(
            "schema",
            "resheader",
            "assembly", "assembly",
            "metadata", "metadata",
            "data", "data");

        elements.Where(e => e.Name.LocalName == "assembly")
            .Select(e => e.Attribute("name")!.Value)
            .Should().Equal("AAssembly", "ZAssembly");

        elements.Where(e => e.Name.LocalName == "metadata")
            .Select(e => e.Attribute("name")!.Value)
            .Should().Equal("AMeta", "ZMeta");

        elements.Where(e => e.Name.LocalName == "data")
            .Select(e => e.Attribute("name")!.Value)
            .Should().Equal("AData", "ZData");
    }

    [Fact]
    public void SortDataByName_NullRoot_ReturnsOriginalDocument()
    {
        var inputDoc = new XDocument();

        var result = Sorter.SortDataByName(inputDoc);

        result.Should().BeSameAs(inputDoc);
        result.Root.Should().BeNull();
    }

    [Fact]
    public void SortDataByName_EmptyRoot_ReturnsDocumentWithEmptyRoot()
    {
        var xml = "<root></root>";
        var inputDoc = XDocument.Parse(xml);

        var result = Sorter.SortDataByName(inputDoc);

        result.Root.Should().NotBeNull();
        result.Root!.Elements().Should().BeEmpty();
        result.Root!.Nodes().Should().BeEmpty();
    }

    [Fact]
    public void SortDataByName_MixedCaseNames_SortsCaseInsensitive()
    {
        var xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
              <data name="zData" />
              <data name="AData" />
              <data name="bData" />
            </root>
            """;
        var inputDoc = XDocument.Parse(xml);

        var result = Sorter.SortDataByName(inputDoc);

        var dataElements = result.Root!.Elements("data").ToList();
        dataElements.Select(e => e.Attribute("name")!.Value)
            .Should().Equal("AData", "bData", "zData");
    }

    [Fact]
    public void SortDataByName_NoSortableElements_PreservesCommentsAndOthers()
    {
        var xml = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
              <!-- Comment 1 -->
              <schema />
              <resheader name="version">1.0</resheader>
              <!-- Comment 2 -->
            </root>
            """;
        var inputDoc = XDocument.Parse(xml);

        var result = Sorter.SortDataByName(inputDoc);

        var root = result.Root;
        root.Should().NotBeNull();

        var nodes = root!.Nodes().ToList();
        nodes.OfType<XComment>().Select(c => c.Value.Trim()).Should().Equal("Comment 1", "Comment 2");

        var elements = root!.Elements().ToList();
        elements.Select(e => e.Name.LocalName).Should().Equal("schema", "resheader");
    }
}