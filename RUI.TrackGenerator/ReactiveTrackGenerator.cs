using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RUI.TrackGenerator;

[Generator]
public sealed class ReactiveTrackGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var candidates = context.SyntaxProvider
            .CreateSyntaxProvider(
                static (node, _) => node is ClassDeclarationSyntax { AttributeLists.Count: > 0 } || node is ClassDeclarationSyntax,
                static (ctx, _) => ctx.Node is ClassDeclarationSyntax cds ? ctx.SemanticModel.GetDeclaredSymbol(cds) as INamedTypeSymbol : null)
            .Where(static s => s is not null)!;

        var combined = context.CompilationProvider.Combine(candidates.Collect());

        context.RegisterSourceOutput(combined, static (spc, source) =>
        {
            var compilation = source.Left;
            var classes = source.Right.Distinct(SymbolEqualityComparer.Default).OfType<INamedTypeSymbol>();

            var layoutAttr = compilation.GetTypeByMetadataName("RUI.Reactivity.LayoutPropertyAttribute");
            var paintAttr = compilation.GetTypeByMetadataName("RUI.Reactivity.PaintPropertyAttribute");

            if (layoutAttr is null && paintAttr is null)
                return;

            var registrations = new StringBuilder();

            foreach (var type in classes)
            {
                if (!ReactiveTrackGenerator.DerivesFromVisualElement(type))
                    continue;

                var layoutProps = new List<string>();
                var paintProps = new List<string>();

                foreach (var member in type.GetMembers().OfType<IPropertySymbol>())
                {
                    if (!ReactiveTrackGenerator.IsReactiveProperty(member.Type))
                        continue;

                    var hasLayout = member.GetAttributes().Any(a => layoutAttr is not null && SymbolEqualityComparer.Default.Equals(a.AttributeClass, layoutAttr));
                    var hasPaint = member.GetAttributes().Any(a => paintAttr is not null && SymbolEqualityComparer.Default.Equals(a.AttributeClass, paintAttr));

                    if (hasLayout)
                        layoutProps.Add(member.Name);
                    else if (hasPaint)
                        paintProps.Add(member.Name);
                }

                if (layoutProps.Count == 0 && paintProps.Count == 0)
                    continue;

                var typeName = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                registrations.AppendLine($"        global::RUI.Reactivity.GeneratedTrackRegistry.Register<{typeName}>(static e =>");
                registrations.AppendLine("        {");

                foreach (var prop in layoutProps)
                    registrations.AppendLine($"            e.TrackGeneratedLayout(e.{prop});");

                foreach (var prop in paintProps)
                    registrations.AppendLine($"            e.TrackGeneratedPaint(e.{prop});");

                registrations.AppendLine("        });");
            }

            var sourceText = $$"""
using System.Runtime.CompilerServices;

namespace RUI.Reactivity;

internal static class GeneratedTrackExtensions
{
    [ModuleInitializer]
    internal static void Initialize()
    {
{{registrations}}    }
}
""";

            spc.AddSource("GeneratedTrackExtensions.g.cs", SourceText.From(sourceText, Encoding.UTF8));
        });
    }

    private static bool DerivesFromVisualElement(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (current.ToDisplayString() == "RUI.Core.VisualElement")
                return true;
        }

        return false;
    }

    private static bool IsReactiveProperty(ITypeSymbol type)
    {
        return type is INamedTypeSymbol named
               && named.IsGenericType
               && named.Name == "ReactiveProperty"
               && named.ContainingNamespace.ToDisplayString() == "RUI.Reactivity";
    }
}
