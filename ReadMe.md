# Intention
This is a proof of concept to replace the default ResXGenerator that comes preconfigured with Visual Studio and Rider with something were we have full control over the resulting strongly typed class. 
A few of the possibilities have already been implemented in the POC:
- translation strings that come with string parameters {0}, {1}, etc. are converted into methods with the same amount of parameters
- optionally it is possible in the .resx files to give aliases to those positional parameters, resulting in less error potential for developers and adding more safety to the workflow

Other feats of the current solution:

- Source generation is quite instant even when working with 15 000 entries spread over files and cultures
- .resx files need to be marked as additional files in the .csproj to be picked up by the Roslyn Source Generator
- Projects containing the .resx files need to reference the Generator project
- Runtime lookup is almost instant no ResourceManager involved
- CultureProvider is over-writeable for UnitTesting and can easily be swapped with a project specific solution in the generator
- Generated code can be checked in into version control for reference
- .resx entries are hard-coded playing well into obfuscation
- In the future can be extended to use complex grammar rules by extending the methods:

  - using SmartFormat, requires the translators to understand the syntax
  - or just explicitly ask for all plural forms from the translators and include another switch over it

# Dependencies
The generator project need to be netstandard2.0 and uses the following nuget packages:

- Microsoft.CodeAnalysis.Analyzers
- Microsoft.CodeAnalysis.CSharp

# Running it
How to ensure it works, what are you expected to see?
Compiling the Domain project will re-generate the strongly typed classes, for testing purposes a timestamp is included, so you can be assured your files are up-to-date. But also editing the for example the Resource1.resx file should result in a direct re-generation of the strongly typed classes, if done so in an IDE where the Roslyn Analyzer can pick up the changes.

# How to read the sample
Which files and folders are important to understand this proof of concept?

- **Demo.Generator/ResxCultureCombinerGenerator.cs** is the actual generator that is invoked when additional files change
- **Demo.Generator/Helper/CodeGenerator.cs** is the entry point for the generation of the strongly typed class contents
- **Demo.Generator/Demo.Generator.csproj** shows how to set up a Roslyn Analyzer project
- **Demo.Domain/Demo.Domain.csproj** shows how to consume the Roslyn Analyzer and how to reference the .resx files to be picked up by the generator, also how to emit generated code into the files system and thus version control and prevent this duplicated code to interfere with compilation
- **Demo.Domain/Generated/** contains the duplicated code for version control, it is not the one used in the compilation process, how to see the original generated code depends on your IDE

# Todos & improvements
Input validation is still a todo, as we need to ensure no user input can break the generated file or produce the equivalent of an SQL injection in our code base.
For production the timestamp should be removed form the generated classes, as it causes unnecessary git diffs.