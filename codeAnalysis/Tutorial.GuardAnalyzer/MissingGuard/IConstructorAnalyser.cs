using Microsoft.CodeAnalysis.Diagnostics;

namespace Tutorial.GuardAnalyzer.MissingGuard;
internal interface IConstructorAnalyser
{
    void Analyze(SyntaxNodeAnalysisContext synaxNode);
}
