using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace IVSoftware.OnePage.Portable.Mappable.Analyzers
{
    /// <summary>
    /// Checks interface-only method arguments without loading the runtime library.
    /// </summary>
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class InterfaceOnlyAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "OPMAP001";
        private const string AttributeMetadataName =
            "IVSoftware.OnePage.Portable.Interface.Mappable.Attributes.InterfaceOnlyAttribute";

        private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            DiagnosticId,
            "Generic type argument must be an interface",
            "Type argument '{0}' must be an interface or an [InterfaceOnly] forwarding parameter for '{1}'",
            "Usage",
            DiagnosticSeverity.Error,
            isEnabledByDefault: true,
            description: "InterfaceOnly marks a generic method parameter whose arguments must themselves be interfaces. An interface constraint alone also permits concrete implementations.");

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.EnableConcurrentExecution();
            context.RegisterCompilationStartAction(start =>
            {
                var marker = start.Compilation.GetTypeByMetadataName(AttributeMetadataName);
                if (marker is null) return;
                // Simple names cover invocation, reduced/static extension syntax and method groups.
                // Inspecting only the bound name avoids duplicate reports for invocation operations.
                start.RegisterSyntaxNodeAction(node => AnalyzeName(node, marker),
                    SyntaxKind.IdentifierName, SyntaxKind.GenericName);
            });
        }

        private static void AnalyzeName(SyntaxNodeAnalysisContext context, INamedTypeSymbol marker)
        {
            var name = (SimpleNameSyntax)context.Node;
            // nameof observes a symbol; it neither calls nor captures a constructed method.
            if (IsInsideNameof(name)) return;
            var info = context.SemanticModel.GetSymbolInfo(name, context.CancellationToken);
            ImmutableArray<ITypeSymbol> arguments;
            ImmutableArray<ITypeParameterSymbol> parameters;
            if (info.Symbol is IMethodSymbol method && method.IsGenericMethod)
            {
                arguments = method.TypeArguments;
                // Reduced extension symbols retain the original generic parameter annotations.
                parameters = (method.ReducedFrom ?? method).OriginalDefinition.TypeParameters;
            }
            else if (info.Symbol is INamedTypeSymbol type && type.IsGenericType && !type.IsUnboundGenericType)
            {
                // Marked containing-type parameters must not become a forwarding loophole.
                arguments = type.TypeArguments;
                parameters = type.OriginalDefinition.TypeParameters;
            }
            else return;
            if (arguments.Length != parameters.Length) return;
            for (var index = 0; index < arguments.Length; index++)
            {
                if (!HasMarker(parameters[index], marker)) continue;
                var argument = arguments[index];
                if (argument.TypeKind == TypeKind.Error || argument.TypeKind == TypeKind.Interface) continue;
                if (argument is ITypeParameterSymbol parameter && HasMarker(parameter, marker)) continue;
                var location = name is GenericNameSyntax generic && generic.TypeArgumentList.Arguments.Count > index
                    ? generic.TypeArgumentList.Arguments[index].GetLocation()
                    : name.GetLocation();
                context.ReportDiagnostic(Diagnostic.Create(Rule, location,
                    argument.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
                    parameters[index].Name));
            }
        }

        private static bool HasMarker(ITypeParameterSymbol parameter, INamedTypeSymbol marker)
        {
            foreach (var attribute in parameter.GetAttributes())
                if (SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, marker)) return true;
            return false;
        }

        private static bool IsInsideNameof(SyntaxNode node)
        {
            for (var parent = node.Parent; parent is not null; parent = parent.Parent)
                if (parent is InvocationExpressionSyntax invocation &&
                    invocation.Expression is IdentifierNameSyntax identifier && identifier.Identifier.ValueText == "nameof")
                    return true;
            return false;
        }
    }
}
