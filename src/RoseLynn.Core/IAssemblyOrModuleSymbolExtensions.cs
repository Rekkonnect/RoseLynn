using Microsoft.CodeAnalysis;

namespace RoseLynn.Core;

/// <summary>Provides extensions for the <seealso cref="IAssemblySymbol"/> and <seealso cref="IModuleSymbol"/> types.</summary>
public static class IAssemblyOrModuleSymbolExtensions
{
    /// <summary>Gets the global namespace of the <seealso cref="IAssemblySymbol"/> or <seealso cref="IModuleSymbol"/>.</summary>
    /// <param name="symbol">The <seealso cref="IAssemblySymbol"/> or <seealso cref="IModuleSymbol"/> whose global namespace to get.</param>
    /// <returns>
    /// The value of the <seealso cref="IAssemblySymbol.GlobalNamespace"/> or <seealso cref="IModuleSymbol.GlobalNamespace"/> property,
    /// otherwise <see langword="null"/> if the <seealso cref="ISymbol"/> is not an <seealso cref="IAssemblySymbol"/> or <seealso cref="IModuleSymbol"/>.
    /// </returns>
    public static INamespaceSymbol? GetGlobalNamespace(this ISymbol? symbol)
    {
        return symbol switch
        {
            IAssemblySymbol assemblySymbol => assemblySymbol.GlobalNamespace,
            IModuleSymbol moduleSymbol => moduleSymbol.GlobalNamespace,

            _ => null,
        };
    }

    /// <summary>Enumerates the named namespaces defined in an assembly or module, excluding the global namespace.</summary>
    /// <returns>An empty sequence for other symbols or <see langword="null"/>.</returns>
    public static IEnumerable<INamespaceSymbol> AllDefinedNamespaces(this ISymbol? symbol)
    {
        if (symbol.GetGlobalNamespace() is not { } root)
            yield break;

        foreach (var child in Descendants(root))
            yield return child;

        static IEnumerable<INamespaceSymbol> Descendants(INamespaceSymbol parent)
        {
            foreach (var child in parent.GetNamespaceMembers())
            {
                yield return child;
                foreach (var descendant in Descendants(child))
                    yield return descendant;
            }
        }
    }

    /// <summary>Enumerates types defined in an assembly or module, including global and nested types.</summary>
    /// <returns>An empty sequence for other symbols or <see langword="null"/>.</returns>
    public static IEnumerable<ITypeSymbol> AllDefinedTypes(this ISymbol? symbol)
    {
        if (symbol.GetGlobalNamespace() is not { } root)
            yield break;

        foreach (var type in root.GetAllContainedTypes().SelectMany(TypesIncludingSelf))
            yield return type;

        static IEnumerable<INamedTypeSymbol> TypesIncludingSelf(INamedTypeSymbol type)
        {
            yield return type;
            foreach (var nested in type.GetTypeMembers().SelectMany(TypesIncludingSelf))
                yield return nested;
        }
    }
}
