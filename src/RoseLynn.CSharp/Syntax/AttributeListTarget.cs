using Garyon.DataStructures;
using Microsoft.CodeAnalysis.CSharp;
using RoseLynn.Core.Utilities;

namespace RoseLynn.CSharp.Syntax;

/// <summary>Represents a target in an attribute list.</summary>
public enum AttributeListTarget
{
    /// <summary>
    /// Represents no attribute list target, meaning there is no
    /// attributable member the attribute can be applied to.
    /// </summary>
    None = -1,

    /// <summary>Represents the default target, that is, the attribute list has no target identifier.</summary>
    Default = 0,

    /// <summary>Represents the <see langword="assembly"/> target.</summary>
    Assembly,
    /// <summary>Represents the <see langword="module"/> target.</summary>
    Module,
    /// <summary>Represents the <see langword="field"/> target.</summary>
    Field,
    /// <summary>Represents the <see langword="event"/> target.</summary>
    Event,
    /// <summary>Represents the <see langword="method"/> target.</summary>
    Method,
    /// <summary>Represents the <see langword="param"/> target.</summary>
    Param,
    /// <summary>Represents the <see langword="property"/> target.</summary>
    Property,
    /// <summary>Represents the <see langword="return"/> target.</summary>
    Return,
    /// <summary>Represents the <see langword="type"/> target.</summary>
    Type,
    /// <summary>Represents the <see langword="typevar"/> target.</summary>
    TypeVar,
    /// <summary>
    /// Represents a user-defined target identifier. The original spelling is available
    /// from the attribute list's <c>Target.Identifier</c> token.
    /// </summary>
    Custom,
}

/// <summary>Provides extension methods for the <seealso cref="AttributeListTarget"/> enum.</summary>
public static class AttributeListTargetExtensions
{
    /// <summary>Gets the <seealso cref="SyntaxKind"/> representing the provided <seealso cref="AttributeListTarget"/>.</summary>
    /// <param name="attributeListTarget">The <see cref="AttributeListTarget"/> to be represented by the respective <seealso cref="SyntaxKind"/>.</param>
    /// <returns>The appropriate <seealso cref="SyntaxKind"/> if <paramref name="attributeListTarget"/> is not <seealso cref="AttributeListTarget.Default"/>, otherwise <see langword="default"/>.</returns>
    public static SyntaxKind GetSyntaxKind(this AttributeListTarget attributeListTarget)
    {
        return AttributeListTargetCache.SyntaxKindInterlinks.ValueOrDefault(attributeListTarget);
    }
    /// <summary>Gets the <seealso cref="AttributeListTarget"/> represented by the provided <seealso cref="SyntaxKind"/>.</summary>
    /// <param name="syntaxKind">The <see cref="SyntaxKind"/> representing an <seealso cref="AttributeListTarget"/>.</param>
    /// <returns>The appropriate <seealso cref="AttributeListTarget"/> for a target keyword or identifier, otherwise <seealso cref="AttributeListTarget.Default"/>.</returns>
    public static AttributeListTarget GetAttributeListTarget(this SyntaxKind syntaxKind)
    {
        return AttributeListTargetCache.SyntaxKindInterlinks.ValueOrDefault(syntaxKind);
    }

    /// <summary>Caches the bidirectional mapping between attribute-list targets and their syntax keywords.</summary>
    internal static class AttributeListTargetCache
    {
        public static readonly InterlinkedDictionary<AttributeListTarget, SyntaxKind> SyntaxKindInterlinks = new();

        static AttributeListTargetCache()
        {
            var values = EnumHelpers.GetValues<AttributeListTarget>();
            foreach (var targetValue in values)
            {
                if (targetValue <= AttributeListTarget.Default)
                    continue;

                var syntaxKindValue = targetValue == AttributeListTarget.Custom
                    ? SyntaxKind.IdentifierToken
                    : EnumHelpers.Parse<SyntaxKind>($"{targetValue}Keyword");
                SyntaxKindInterlinks.Add(targetValue, syntaxKindValue);
            }
        }
    }
}
