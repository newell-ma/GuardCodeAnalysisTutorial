using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Testing;
using Tutorial.GuardAnalyzer.MissingGuard;

namespace Tutorial.GuardAnalyser.Tests;

public class When_analysing_MissingGuard_with_simple_strategy
{
    [Test]
    public async Task ReportsDiagnostic_WhenParameterIsNotGuarded_WithSpan()
    {
        var testCode = """
            public class Foo
            {
                public Foo(string bar)
                {
                    // No guard clause
                }
            }
            """;
        var expected = new DiagnosticResult(Desciptors.MissingGuardRule)
            .WithSpan(3, 23, 3, 26) // Line/column for 'bar' parameter
            .WithArguments("Foo", "bar");

        await VerifyAnalyzerAsync(testCode, expected);
    }

    [Test]
    public async Task ReportsDiagnostic_WhenParameterIsNotGuarded()
    {
        var testCode = """
            public class Foo
            {
                public Foo(string [|bar|])
                {
                    // No guard clause
                }
            }
            """;
        await VerifyAnalyzerAsync(testCode);
    }


    [Test]
    public async Task DoesNotReportDiagnostic_WhenParameterIsGuarded()
    {
        var testCode = """
            public class Foo
            {
                public Foo(string bar)
                {
                    if (bar == null) throw new System.ArgumentNullException(nameof(bar));
                }
            }
            """;
        await VerifyAnalyzerAsync(testCode);
    }

    private static async Task VerifyAnalyzerAsync(string source, params DiagnosticResult[] expected)
    {
        var test = new CSharpAnalyzerTest<CodeAnalyzer, DefaultVerifier>
        {
            TestCode = source
        };
        string fileContent = """
            [*.cs]
            dotnet_diagnostic.DEMO_0001.strategy = simple
            """;
        test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", fileContent));
        test.ExpectedDiagnostics.AddRange(expected);
        await test.RunAsync();
    }
}