using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Demo.Generator.Models;

namespace Demo.Generator.Helper;

public static class ResxParser
{
    public static (Dictionary<string, Dictionary<string, string>>, Dictionary<string, string[]>) ParseResxFiles(
        IGrouping<string, ResxFileInfo> group)
    {
        var resourceEntries = new Dictionary<string, Dictionary<string, string>>();
        var parameterNames = new Dictionary<string, string[]>();

        foreach (var file in group)
        {
            try
            {
                var doc = XDocument.Parse(file.Content);
                var dataElements = doc.Descendants("data");

                foreach (var dataElement in dataElements)
                {
                    var name = dataElement.Attribute("name")?.Value;
                    var value = dataElement.Element("value")?.Value ?? string.Empty;
                    var paramsAttribute = dataElement.Attribute("params")?.Value;

                    if (!string.IsNullOrEmpty(name))
                    {
                        ProcessResourceEntry(resourceEntries, name!, value, file.Culture);
                        ProcessParameterNames(parameterNames, name!, paramsAttribute, file.Culture);
                    }
                }
            }
            catch
            {
                // Skip malformed XML files
            }
        }

        return (resourceEntries, parameterNames);
    }

    private static void ProcessResourceEntry(
        Dictionary<string, Dictionary<string, string>> resourceEntries,
        string name,
        string value,
        string culture)
    {
        if (!resourceEntries.ContainsKey(name))
        {
            resourceEntries[name] = new Dictionary<string, string>();
        }
        resourceEntries[name][culture] = value;
    }

    private static void ProcessParameterNames(
        Dictionary<string, string[]> parameterNames,
        string name,
        string? paramsAttribute,
        string culture)
    {
        if (!string.IsNullOrEmpty(paramsAttribute) && culture == "neutral")
        {
            var paramNames = paramsAttribute!.Split(',')
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrEmpty(p) && ParameterValidator.IsValidParameterName(p))
                .ToArray();

            if (paramNames.Length > 0)
            {
                parameterNames[name] = paramNames;
            }
        }
    }
}