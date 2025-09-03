namespace Demo.Generator.Helper;

public static class StringEscapeHelper
{
    public static string EscapeXmlComment(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return input.Replace("&", "&amp;")
                   .Replace("<", "&lt;")
                   .Replace(">", "&gt;")
                   .Replace("\"", "&quot;")
                   .Replace("'", "&apos;");
    }

    public static string EscapeString(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        return input.Replace("\"", "\\\"")
                   .Replace("\\", "\\\\")
                   .Replace("\r", "\\r")
                   .Replace("\n", "\\n")
                   .Replace("\t", "\\t");
    }
}