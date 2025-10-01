using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace Tutorial.GuardAnalyzer.MissingGuard;


[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class CodeAnalyzer : DiagnosticAnalyzer
{

    private readonly IConstructorAnalyser _analyser;
    private static readonly ImmutableArray<DiagnosticDescriptor> _supportedDiagnostics;

    static CodeAnalyzer()
    {
        _supportedDiagnostics = [Desciptors.MissingGuardRule];
    }

    public CodeAnalyzer()
    {
        _analyser = new DynamicConstructorAnalyser();
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [Desciptors.MissingGuardRule];

    public override void Initialize(AnalysisContext context)
    {

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        //context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(_analyser.Analyze, SyntaxKind.ConstructorDeclaration);
    }
}
