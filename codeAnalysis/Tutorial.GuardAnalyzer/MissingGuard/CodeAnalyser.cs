using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;
using System.Linq;

namespace Tutorial.GuardAnalyzer.MissingGuard;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class CodeAnalyser : DiagnosticAnalyzer
{
    const string DiagnosticId = "DEMO_0001";
    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        id: DiagnosticId,
        title: "Missing guard clause",
        messageFormat: "Constructor '{0}' is missing a guard clause for parameter '{1}'",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "All reference type parameters in constructors should have guard clauses to check for null values.");


    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {

        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        //context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(Analyse, SyntaxKind.ConstructorDeclaration);
    }

    private void Analyse(SyntaxNodeAnalysisContext context)
    {
        var ctor = (ConstructorDeclarationSyntax)context.Node;
        foreach (var parameter in ctor.ParameterList.Parameters)
        {
            // naive check: see if parameter name is in any if-statement
            var hasGuard = ctor.Body?.Statements
                .OfType<IfStatementSyntax>()
                .Any(s => s.Condition.ToString().Contains(parameter.Identifier.Text)) ?? false;
            if (!hasGuard)
            {
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        Rule,
                        parameter.Identifier.GetLocation(),
                        ctor.Identifier.Text,
                        parameter.Identifier.Text));
            }
        }
    }
}
