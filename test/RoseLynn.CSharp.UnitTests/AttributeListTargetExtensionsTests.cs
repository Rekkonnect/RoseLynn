using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RoseLynn.CSharp.Syntax;

namespace RoseLynn.CSharp.UnitTests;

/// <summary>Tests conversions between <see cref="AttributeListTarget"/> values and Roslyn syntax kinds.</summary>
public class AttributeListTargetExtensionsTests
{
    [Test]
    public async Task CustomTargetDoesNotResolveToTheContainingType()
    {
        var tree = CSharpSyntaxTree.ParseText("[custom: Example] class C { }");
        var list = tree.GetRoot().DescendantNodes().OfType<AttributeListSyntax>().Single();

        await Assert.That(list.GetTarget()).IsEqualTo(AttributeListTarget.Custom);
        await Assert.That(list.GetResolvedTarget()).IsEqualTo(AttributeListTarget.Custom);
        await Assert.That(list.HasTarget(AttributeListTarget.Custom)).IsTrue();
        await Assert.That(list.HasResolvedTarget(AttributeListTarget.Type)).IsFalse();
        await Assert.That(list.Target!.Identifier.ValueText).IsEqualTo("custom");
    }

    [Test]
    public async Task ImplicitTargetStillResolvesToTheContainingType()
    {
        var tree = CSharpSyntaxTree.ParseText("[Example] class C { }");
        var list = tree.GetRoot().DescendantNodes().OfType<AttributeListSyntax>().Single();

        await Assert.That(list.GetTarget()).IsEqualTo(AttributeListTarget.Default);
        await Assert.That(list.GetResolvedTarget()).IsEqualTo(AttributeListTarget.Type);
        await Assert.That(list.HasTarget(AttributeListTarget.Custom)).IsFalse();
    }

    [Test]
    public async Task ExplicitReturnTargetDoesNotResolveToTheMethod()
    {
        var tree = CSharpSyntaxTree.ParseText("class C { [return: Example] int M() => 0; }");
        var list = tree.GetRoot().DescendantNodes().OfType<AttributeListSyntax>().Single();

        await Assert.That(list.GetResolvedTarget()).IsEqualTo(AttributeListTarget.Return);
        await Assert.That(list.HasResolvedTarget(AttributeListTarget.Return)).IsTrue();
        await Assert.That(list.HasResolvedTarget(AttributeListTarget.Method)).IsFalse();
    }

    [Test]
    public async Task GetSyntaxKind()
    {
        await Assert.That(AttributeListTarget.Module.GetSyntaxKind()).IsEqualTo(SyntaxKind.ModuleKeyword);
    }
}
