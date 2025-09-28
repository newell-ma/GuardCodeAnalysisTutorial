using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Linq;

namespace Tutorial.GuardAnalyzer.MissingGuard;
internal class DynamicConstructorAnalyser : IConstructorAnalyser
{
    public void Analyze(SyntaxNodeAnalysisContext context)
    {
        const string NullMessage = "Parameter is null";
        var options = context.Options.AnalyzerConfigOptionsProvider;
        var syntaxTreeOptions = options.GetOptions(context.Node.SyntaxTree);

        if (!syntaxTreeOptions.TryGetValue("dotnet_diagnostic.DEMO_0001.strategy", out var strategy))
        {
            strategy = "default";
        }
        bool isFramework = IsFrameworkType(syntaxTreeOptions);
        SelectAnalyser(strategy, isFramework).Analyze(context);
    }

    IConstructorAnalyser SelectAnalyser(string strategy, bool isFramework)
    {

        return strategy switch
        {
            "default" => new NeverConstructorAnalyser(),
            "always" => new AlwaysConstructorAnalyser(),
            "never" => new NeverConstructorAnalyser(),
            "simple" => new SimpleConstructorAnalyser(),
            "complex" => new ComplexConstructorAnalyser(),
            "framework" => isFramework ? new AlwaysConstructorAnalyser() : new NeverConstructorAnalyser(),
            _ => new NeverConstructorAnalyser(),
        };
    }

    bool IsFrameworkType(SyntaxNodeAnalysisContext context)
    {
        var compilation = context.SemanticModel.Compilation;
        return compilation.ReferencedAssemblyNames.Any(a => a.Name == "mscorlib");
    }

    bool IsFrameworkType(AnalyzerConfigOptions options)
    {
        if (options.TryGetValue("build_property.targetframework", out var targetFrame) && targetFrame is not null)
        {
            return !targetFrame.Contains(".");
        }
        return true;
    }

}
