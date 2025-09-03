using System;
using System.Linq;
using Demo.Generator.Helper;
using Microsoft.CodeAnalysis;

namespace Demo.Generator;

// Use of File & Path in this case performance tested
#pragma warning disable RS1036
[Generator]
public class ResxCultureCombinerGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var resxFiles = context.AdditionalTextsProvider
            .Where(f => f.Path.EndsWith(".resx", StringComparison.OrdinalIgnoreCase));

        var resxInfo = resxFiles.Select((file, ct) => ResxFileInfoExtractor.ExtractFileInfo(file, ct));

        var grouped = resxInfo.Collect();

        context.RegisterSourceOutput(grouped, (spc, files) =>
        {
            var groups = files.GroupBy(f => f.BaseName);

            foreach (var group in groups)
            {
                var baseName = group.Key;
                var hintName = $"{baseName}.Designer.g.cs";

                var (resourceEntries, parameterNames) = ResxParser.ParseResxFiles(group);
                var source = CodeGenerator.GenerateClass(baseName, resourceEntries, parameterNames);

                spc.AddSource(hintName, source);
            }
        });
    }

}
