using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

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

    public void Analyse(SyntaxNodeAnalysisContext context)
    {
        var ctor = (ConstructorDeclarationSyntax)context.Node;
        if (ctor.Body == null) return; // ignore expression-bodied ctors

        var semanticModel = context.SemanticModel;

        // https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/get-started/semantic-analysis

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

                    // Check for Guard.IsNotNull(param, ...)
                    if (invokedSymbol.ContainingType.Name == "Guard" &&
                        invokedSymbol.Name == "IsNotNull" &&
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

                    Diagnostic.Create(Rule, parameter.Identifier.GetLocation(), ctor.Identifier.Text, parameter.Identifier.Text));
            }
        }

    }

    private bool ReferencesParameter(ArgumentSyntax? arg, ISymbol paramSymbol, SemanticModel model)
    {
        if (arg == null) return false;

        var argSymbol = model.GetSymbolInfo(arg.Expression).Symbol;
        return SymbolEqualityComparer.Default.Equals(argSymbol, paramSymbol);
    }

    /*
     * A symbol is a representation of an entity within a program, such as a property or method. 
     * Symbols are essential for obtaining information about the entity itself and its type. 
     * They can be divided into two categories: symbols for getting information about the entity itself 
     * and symbols for getting information about the entity type. 
     * Each symbol contains information about the type and namespace of the element, 
     * whether it was defined in the source code or an external library, 
     * and details about its static, virtual, or other attributes. 
     * This information is crucial for analyzing the semantics of the program and understanding the 
     * relationships between different elements.
     */
}
