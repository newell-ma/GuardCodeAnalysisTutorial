using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Tutorial.GuardAnalyzer.MissingGuard;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(CodeFix))]
public class CodeFix : CodeFixProvider
{
    private static readonly ImmutableArray<string> _fixableDiagnosticIds = ["DEMO_0001"];
    public sealed override ImmutableArray<string> FixableDiagnosticIds
        => _fixableDiagnosticIds;

    public override FixAllProvider? GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken);
        if (root == null)
        {
            return;
        }
        var diagnostic = context.Diagnostics.First();
        var diagnosticSpan = diagnostic.Location.SourceSpan;

        // Find the parameter that triggered the diagnostic
        if (root.FindNode(diagnosticSpan) is not ParameterSyntax parameterNode)
        {
            return;
        }

        // Register the code action (light bulb item)
        context.RegisterCodeFix(
            CodeAction.Create(
                title: $"Add guard clause for '{parameterNode.Identifier.Text}'",
                createChangedDocument: c => AddGuardClauseAsync(context.Document, parameterNode, c),
                equivalenceKey: "AddGuardClause"),
            diagnostic);
    }

    private async Task<Document> AddGuardClauseAsync(Document document, ParameterSyntax parameter, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken);

        // Locate the constructor
        var ctor = parameter.Ancestors().OfType<ConstructorDeclarationSyntax>().First();
        if (ctor.Body == null) return document; // skip if expression-bodied

        var indent = GetIndent(ctor.Body);

        // Use `indent` when generating your guard statement
        var guardStatement = SyntaxFactory.ParseStatement(
            $"{indent}if ({parameter.Identifier.Text} is null){{throw new ArgumentNullException(nameof({parameter.Identifier.Text}));}}\r\n");

        // Insert it at the top of the constructor body
        var newCtor = ctor.WithBody(ctor.Body.WithStatements(
            ctor.Body.Statements.Insert(0, guardStatement)));
        if (root != null && ctor != null && newCtor != null)
        {
            var newRoot = root.ReplaceNode(ctor, newCtor);
            return document.WithSyntaxRoot(newRoot);
        }
        return document;
    }

    private static string GetIndent(BlockSyntax ctorBody)
    {
        var firstToken = ctorBody.OpenBraceToken.GetNextToken();
        var leadingTrivia = firstToken.LeadingTrivia.ToFullString();

        // Find the last line of trivia (usually the indent)
        var lines = leadingTrivia.Split('\n');
        var lastLine = lines.LastOrDefault()?.TrimEnd('\r') ?? "";
        return lastLine;
    }
}
