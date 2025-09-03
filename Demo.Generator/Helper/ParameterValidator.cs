using System.Linq;

namespace Demo.Generator.Helper;

public static class ParameterValidator
{
    public static bool IsValidParameterName(string name)
    {
        if (string.IsNullOrEmpty(name) || !char.IsLetter(name[0]) && name[0] != '_')
            return false;

        return name.All(c => char.IsLetterOrDigit(c) || c == '_');
    }
}