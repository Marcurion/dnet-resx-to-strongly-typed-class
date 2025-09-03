using System.Collections.Generic;
using System.Linq;

namespace Demo.Generator.Helper;

public static class ResourceValueHelper
{
    public static string GetDefaultValue(Dictionary<string, string> cultureValues)
    {
        if (cultureValues.ContainsKey("neutral") && !string.IsNullOrEmpty(cultureValues["neutral"]))
        {
            return cultureValues["neutral"];
        }

        var nonEmptyValue = cultureValues.Values.FirstOrDefault(v => !string.IsNullOrEmpty(v));
        return nonEmptyValue ?? "[Missing]";
    }
}