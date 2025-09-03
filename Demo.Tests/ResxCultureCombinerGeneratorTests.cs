using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Demo.Generator;

namespace Demo.Tests;

public class ResxCultureCombinerGeneratorTests
{
    [Fact]
    public void Generator_WithSimpleResource_GeneratesProperty()
    {
        var resxContent = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="SimpleText" xml:space="preserve">
                    <value>Hello World</value>
                </data>
            </root>
            """;

        var result = RunGenerator("Test.resx", resxContent);
        
        Assert.Contains("public static string SimpleText", result);
        Assert.Contains("\"Hello World\"", result);
    }

    [Fact]
    public void Generator_WithParameterizedResource_GeneratesMethod()
    {
        var resxContent = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="Greeting" xml:space="preserve" params="userName">
                    <value>Hello {0}!</value>
                </data>
            </root>
            """;

        var result = RunGenerator("Test.resx", resxContent);
        
        Assert.Contains("public static string Greeting(object userName)", result);
        Assert.Contains("string.Format(\"Hello {0}!\", userName)", result);
    }

    [Fact]
    public void Generator_WithMultipleParameters_GeneratesMethodWithCorrectParameters()
    {
        var resxContent = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="Message" xml:space="preserve" params="userName, count">
                    <value>{0} has {1} messages</value>
                </data>
            </root>
            """;

        var result = RunGenerator("Test.resx", resxContent);
        
        Assert.Contains("public static string Message(object userName, object count)", result);
        Assert.Contains("string.Format(\"{0} has {1} messages\", userName, count)", result);
    }

    [Fact]
    public void Generator_WithCultureSpecificFiles_GeneratesSwitchExpression()
    {
        var neutralResx = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="Welcome" xml:space="preserve">
                    <value>Welcome</value>
                </data>
            </root>
            """;

        var germanResx = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="Welcome" xml:space="preserve">
                    <value>Willkommen</value>
                </data>
            </root>
            """;

        var result = RunGenerator(
            ("Test.resx", neutralResx),
            ("Test.de.resx", germanResx));
        
        Assert.Contains("\"de\" => \"Willkommen\"", result);
        Assert.Contains("_ => \"Welcome\"", result);
    }


    [Fact]
    public void Generator_WithMalformedXml_SkipsFile()
    {
        var invalidXml = "<invalid><xml>";
        
        var result = RunGenerator("Test.resx", invalidXml);
        
        // Should generate empty class or minimal structure
        Assert.Contains("public static class Test", result);
    }

    [Fact]
    public void Generator_GeneratesXmlDocumentation()
    {
        var resxContent = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="Description" xml:space="preserve">
                    <value>This is a test description</value>
                </data>
            </root>
            """;

        var result = RunGenerator("Test.resx", resxContent);
        
        Assert.Contains("/// <summary>", result);
        Assert.Contains("/// This is a test description", result);
        Assert.Contains("/// </summary>", result);
    }


    [Fact]
    public void Generator_GeneratesCultureProperty()
    {
        var resxContent = """
            <?xml version="1.0" encoding="utf-8"?>
            <root>
                <data name="Test" xml:space="preserve">
                    <value>Test</value>
                </data>
            </root>
            """;

        var result = RunGenerator("Test.resx", resxContent);
        
        Assert.Contains("public static CultureInfo Culture", result);
        Assert.Contains("get => _culture;", result);
        Assert.Contains("set => _culture = value ?? CultureInfo.CurrentCulture;", result);
    }

    private static string RunGenerator(string fileName, string content)
    {
        return RunGenerator((fileName, content));
    }

    private static string RunGenerator(params (string fileName, string content)[] files)
    {
        var compilation = CSharpCompilation.Create("TestAssembly");
        
        var generator = new ResxCultureCombinerGenerator();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

        var additionalTexts = files.Select(f => 
            (AdditionalText)new TestAdditionalText(f.fileName, f.content)).ToImmutableArray();

        driver = driver.AddAdditionalTexts(additionalTexts);
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var outputCompilation, out var diagnostics);

        var result = driver.GetRunResult();
        
        if (result.GeneratedTrees.Length == 0)
            return string.Empty;

        return result.GeneratedTrees[0].GetText().ToString();
    }

    private class TestAdditionalText : AdditionalText
    {
        private readonly string _path;
        private readonly string _content;

        public TestAdditionalText(string path, string content)
        {
            _path = path;
            _content = content;
        }

        public override string Path => _path;

        public override SourceText GetText(CancellationToken cancellationToken = default)
        {
            return SourceText.From(_content, Encoding.UTF8);
        }
    }
}