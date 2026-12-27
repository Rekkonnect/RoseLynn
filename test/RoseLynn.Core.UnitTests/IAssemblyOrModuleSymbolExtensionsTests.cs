using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace RoseLynn.Core.UnitTests;

public sealed class IAssemblyOrModuleSymbolExtensionsTests
{
    [Test]
    public async Task AssemblyAndModule_EnumerateDefinedNamespacesAndTypes()
    {
        var tree = CSharpSyntaxTree.ParseText("""
            class Root { class Inner { class Deep {} } }
            namespace A.B { class Item {} }
            namespace A.C { struct Other {} }
            namespace A.B { interface More {} }
            """);
        var compilation = CSharpCompilation.Create("Example", [tree],
            [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        foreach (ISymbol symbol in new ISymbol[] { compilation.Assembly, compilation.SourceModule })
        {
            IEnumerable<INamespaceSymbol> namespaces = symbol.AllDefinedNamespaces();
            IEnumerable<ITypeSymbol> types = symbol.AllDefinedTypes();

            await Assert.That(namespaces.Select(n => n.ToDisplayString()).ToArray())
                .IsEquivalentTo(["A", "A.B", "A.C"]);
            await Assert.That(types.Select(t => t.ToDisplayString()).ToArray())
                .IsEquivalentTo(["Root", "Root.Inner", "Root.Inner.Deep", "A.B.Item", "A.B.More", "A.C.Other"]);
        }
    }

    [Test]
    public async Task NullAndOtherSymbols_ReturnEmptySequences()
    {
        foreach (var symbol in new ISymbol?[] { null, CSharpCompilation.Create("Empty").GlobalNamespace })
        {
            await Assert.That(symbol.AllDefinedNamespaces()).IsEmpty();
            await Assert.That(symbol.AllDefinedTypes()).IsEmpty();
        }
    }
}
