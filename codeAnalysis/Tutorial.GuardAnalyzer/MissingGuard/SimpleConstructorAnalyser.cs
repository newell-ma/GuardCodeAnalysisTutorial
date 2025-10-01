using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Linq;

namespace Tutorial.GuardAnalyzer.MissingGuard;

class SimpleConstructorAnalyser : IConstructorAnalyser
{
    public void Analyze(SyntaxNodeAnalysisContext context)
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
                        Desciptors.MissingGuardRule,
                        parameter.Identifier.GetLocation(),
                        ctor.Identifier.Text,
                        parameter.Identifier.Text));
            }
        }
    }
}
