using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Tutorial.GuardAnalyzer.MissingGuard;
internal class AlwaysConstructorAnalyser : IConstructorAnalyser
{
    public void Analyze(SyntaxNodeAnalysisContext context)
    {
        var ctor = (ConstructorDeclarationSyntax)context.Node;
        context.ReportDiagnostic(Diagnostic.Create(Desciptors.MissingGuardRule, context.Node.GetLocation(), ctor.Identifier.Text, "param"));
    }
}

internal class NeverConstructorAnalyser : IConstructorAnalyser
{
    public void Analyze(SyntaxNodeAnalysisContext synaxNode)
    {
        // Do nothing
    }
}