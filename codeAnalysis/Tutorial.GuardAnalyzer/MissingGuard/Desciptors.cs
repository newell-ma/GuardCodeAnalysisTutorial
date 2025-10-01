using Microsoft.CodeAnalysis;

namespace Tutorial.GuardAnalyzer.MissingGuard;

public class Desciptors
{
    public static readonly DiagnosticDescriptor MissingGuardRule = new DiagnosticDescriptor(
        id: "DEMO_0001",
        title: "Missing guard clause",
        messageFormat: "Constructor '{0}' is missing a guard clause for parameter '{1}'",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "All reference type parameters in constructors should have guard clauses to check for null values.");
}
