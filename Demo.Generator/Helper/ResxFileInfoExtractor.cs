using System.IO;
using System.Linq;
using System.Threading;
using Demo.Generator.Models;

namespace Demo.Generator.Helper;

public static class ResxFileInfoExtractor
{
    public static ResxFileInfo ExtractFileInfo(Microsoft.CodeAnalysis.AdditionalText file, CancellationToken cancellationToken)
    {
        var name = Path.GetFileNameWithoutExtension(file.Path);
        var parts = name.Split('.');
        string baseName, culture;

        if (parts.Length > 1 && parts.Last().Length == 2)
        {
            culture = parts.Last();
            baseName = string.Join(".", parts.Take(parts.Length - 1));
        }
        else
        {
            baseName = name;
            culture = "neutral";
        }

        var content = file.GetText(cancellationToken)?.ToString() ?? string.Empty;
        return new ResxFileInfo(){BaseName = baseName, Culture = culture, Path = file.Path, Content = content};
    }
}