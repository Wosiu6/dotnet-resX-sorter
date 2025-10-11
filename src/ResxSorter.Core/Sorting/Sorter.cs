using System.Xml;
using System.Xml.Linq;

namespace ResxSorter.Core.Sorting;

public class Sorter
{
    public static XDocument SortDataByName(XDocument resxDocument)
    {
        if (resxDocument.Root is null)
        {
            return resxDocument;
        }

        return new XDocument(
            new XElement(resxDocument.Root.Name,
                resxDocument.Root.Nodes().Where(comment => comment.NodeType == XmlNodeType.Comment),
                resxDocument.Root.Elements().Where(_ => _.Name.LocalName == "schema"),
                resxDocument.Root.Elements("resheader"),
                resxDocument.Root.Elements("assembly").OrderBy(Name, StringComparer.OrdinalIgnoreCase),
                resxDocument.Root.Elements("metadata").OrderBy(Name, StringComparer.OrdinalIgnoreCase),
                resxDocument.Root.Elements("data").OrderBy(Name, StringComparer.OrdinalIgnoreCase)));

        static string? Name(XElement _) => (string?)_.Attribute("name");
    }
}