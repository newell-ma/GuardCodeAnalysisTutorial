using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace Tutorial.GuardAnalyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class MissingGuardAnalyzer : DiagnosticAnalyzer
{
    const string DiagnosticId = "DEMO_0001";
    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        id: DiagnosticId,
        title: "Missing guard clause",
        messageFormat: "Constructor '{0}' is missing a guard clause for parameter '{1}'",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "All reference type parameters in constructors should have guard clauses to check for null values.");


    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
    }
}
