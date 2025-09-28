using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Tutorial.GuardAnalyzer.MissingGuard;

class ComplexConstructorAnalyser : IConstructorAnalyser
{
    public void Analyze(SyntaxNodeAnalysisContext context)
    {
        var ctor = (ConstructorDeclarationSyntax)context.Node;
        if (ctor.Body == null) return; // ignore expression-bodied ctors

        var semanticModel = context.SemanticModel;

        foreach (var parameter in ctor.ParameterList.Parameters)
        {
            var paramSymbol = semanticModel.GetDeclaredSymbol(parameter, context.CancellationToken) as IParameterSymbol;
            if (paramSymbol == null)
                continue;

            var nullAnnotation = paramSymbol.Type.NullableAnnotation;

            bool hasGuard = false;

            foreach (var statement in ctor.Body.Statements)
            {
                // Look at invocations
                if (statement is ExpressionStatementSyntax exprStmt &&
                    exprStmt.Expression is InvocationExpressionSyntax invocation)
                {
                    var invokedSymbol = semanticModel.GetSymbolInfo(invocation, context.CancellationToken).Symbol as IMethodSymbol;
                    if (invokedSymbol == null) continue;

                    // Check for ArgumentNullException.ThrowIfNull(param)
                    if (invokedSymbol.ContainingType.ToDisplayString() == "System.ArgumentNullException" &&
                        invokedSymbol.Name == "ThrowIfNull" &&
                        ReferencesParameter(invocation.ArgumentList.Arguments.FirstOrDefault(), paramSymbol, semanticModel))
                    {
                        hasGuard = true;
                        break;
                    }

                    // Check for Guard.Against.Null(param, ...)
                    if (invokedSymbol.ContainingType.Name == "Guard" &&
                        invokedSymbol.Name == "Against" &&
                        invocation.ToString().Contains(paramSymbol.Name))
                    {
                        hasGuard = true;
                        break;
                    }
                }

                // Look at if-statements
                if (statement is IfStatementSyntax ifStmt)
                {
                    if (ifStmt.Condition.ToString().Contains(paramSymbol.Name) &&
                        ifStmt.Statement.ToString().Contains("ArgumentNullException"))
                    {
                        hasGuard = true;
                        break;
                    }
                }
            }

            if (!hasGuard)
            {
                context.ReportDiagnostic(

                    Diagnostic.Create(Desciptors.MissingGuardRule, parameter.Identifier.GetLocation(), ctor.Identifier.Text, parameter.Identifier.Text));
            }
        }

    }

    private bool ReferencesParameter(ArgumentSyntax? arg, ISymbol paramSymbol, SemanticModel model)
    {
        if (arg == null) return false;

        var argSymbol = model.GetSymbolInfo(arg.Expression).Symbol;
        return SymbolEqualityComparer.Default.Equals(argSymbol, paramSymbol);
    }

}