# Code Analysis

## Environment Configuration for code analysis.

.Net Compiler Platform Sdk must be installed prior to developing code analysis tools.
The sdk can be installed from the visual studio installer.
Search ```Individual Components``` for complier.
The .net compiler platform sdk will be the first entry in the list.

## Restarting Visual Studio

Roslyn analyzers are agressively cached by visual studio. 
This means that changes to the analyzer project may not be picked up unless visual studio is restarted.
An [extension](https://marketplace.visualstudio.com/items?itemName=pedoc.RestartVisualStudioforvs2022preview) is available which makes restarting visual studio easier.

## Setting up projects

```
md codeAnalysis
cd codeAnalysis
dotnet new classlib -f netstandard2.0 --langVersion latest -n Tutorial.GuardAnalyzer
```

Add required references

```
dotnet add Tutorial.GuardAnalyzer package Microsoft.CodeAnalysis.CSharp
dotnet add Tutorial.GuardAnalyzer package Microsoft.CodeAnalysis.Analyzers
```

and add project to solution
```
cd ..
dotnet sln add .\codeAnalysis\Tutorial.GuardAnalyzer\Tutorial.GuardAnalyzer.csproj
```

There are a few more properties to add to the project file and package references to make this look like an analyzer project.



```xml
<Project Sdk="Microsoft.NET.Sdk">
<!-- This is a Roslyn analyser project-->
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <IsRoslynComponent>true</IsRoslynComponent>
    <EnforceExendedAnalyzerRules>true</EnforceExendedAnalyzerRules>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.Analyzers" Version="3.11.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.14.0"/>
  </ItemGroup>

</Project>
```

Add a reference to the analyzer project in the project you want to analyze.

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference 
      Include="..\..\codeAnalysis\Tutorial.GuardAnalyzer\Tutorial.GuardAnalyzer.csproj" 
      OutputItemType="Analyzer" 
      ReferenceOutputAssembly="false" 
      PrivateAssets="All" />
  </ItemGroup>

</Project>

```

  - OutputItemType="Analyzer": Required to ensure the project is treated as an analyzer.
  - ReferenceOutputAssembly="false":  Prevents the referenced project’s assembly from being added to your project’s normal reference list.
→ Without this, you’d also get a normal project reference (as if you were going to call its types).
We only want it as an analyzer, not as a runtime dependency.
  - Prevents the referenced project’s assembly from being added to your project’s normal reference list.
→ Without this, you’d also get a normal project reference (as if you were going to call its types).
Here, you only want it as an analyzer, not as a runtime dependency.

The referenced analyzer will now be present under the Analyzers node in solution explorer.