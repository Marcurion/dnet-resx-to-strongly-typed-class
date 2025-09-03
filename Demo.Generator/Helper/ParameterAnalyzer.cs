using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Demo.Generator.Helper;

public static class ParameterAnalyzer
{
    private static readonly Regex ParameterRegex = new Regex(@"\{(\d+)\}", RegexOptions.Compiled);

    public static int GetMaxParameterCount(Dictionary<string, string> cultureValues)
    {
        var maxCount = 0;
        foreach (var value in cultureValues.Values)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var matches = ParameterRegex.Matches(value);
                if (matches.Count > 0)
                {
                    var maxParam = matches.Cast<Match>()
                        .Select(m => int.Parse(m.Groups[1].Value))
                        .DefaultIfEmpty(-1)
                        .Max();
                    maxCount = Math.Max(maxCount, maxParam + 1);
                }
            }
        }
        return maxCount;
    }

    public static string[] GetParameterNames(string resourceName, int paramCount, Dictionary<string, string[]> parameterNames)
    {
        if (parameterNames.ContainsKey(resourceName))
        {
            var customNames = parameterNames[resourceName];
            var result = new string[paramCount];

            for (int i = 0; i < paramCount; i++)
            {
                result[i] = i < customNames.Length ? customNames[i] : $"p{i}";
            }

            return result;
        }

        return Enumerable.Range(0, paramCount).Select(i => $"p{i}").ToArray();
    }
}