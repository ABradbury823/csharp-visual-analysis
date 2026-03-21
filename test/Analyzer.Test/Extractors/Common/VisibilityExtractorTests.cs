using Analyzer.Extractors.Common;
using Analyzer.Models;
using Microsoft.CodeAnalysis.CSharp;
using Shouldly;

namespace Analyzer.Test.Extractors.Common;

public class VisibilityExtractorTests
{
    [Theory]
    [InlineData(SyntaxKind.PublicKeyword, Visibility.Public)]
    [InlineData(SyntaxKind.PrivateKeyword, Visibility.Private)]
    [InlineData(SyntaxKind.ProtectedKeyword, Visibility.Protected)]
    [InlineData(SyntaxKind.InternalKeyword, Visibility.Internal)]
    public void GetVisibilitySymbol_ReturnsExpectedVisibility_WhenAccessModifierPresent(
        SyntaxKind accessModifier,
        Visibility expectedVisibility)
    {
        // Arrange
        var modifiers = SyntaxFactory.TokenList(
            SyntaxFactory.Token(accessModifier),
            SyntaxFactory.Token(SyntaxKind.StaticKeyword),
            SyntaxFactory.Token(SyntaxKind.ReadOnlyKeyword)
        );

        // Act
        var result = VisibilityExtractor.GetVisibilitySymbol(modifiers);

        // Assert
        result.ShouldBe(expectedVisibility);
    }

    [Fact]
    public void GetVisibilitySymbol_NoDefaultVisGiven_ReturnsPrivate_WhenNoAccessModifierPresent()
    {
        // Arrange
        var modifiers = SyntaxFactory.TokenList(
            SyntaxFactory.Token(SyntaxKind.StaticKeyword),
            SyntaxFactory.Token(SyntaxKind.ReadOnlyKeyword)
        );

        // Act
        var result = VisibilityExtractor.GetVisibilitySymbol(modifiers);

        // Assert
        result.ShouldBe(Visibility.Private);
    }

    [Theory]
    [InlineData(Visibility.Public, SyntaxKind.PublicKeyword)]
    [InlineData(Visibility.Private, SyntaxKind.PrivateKeyword)]
    [InlineData(Visibility.Protected, SyntaxKind.ProtectedKeyword)]
    [InlineData(Visibility.Internal, SyntaxKind.InternalKeyword)]
    public void GetVisibilitySymbol_DefaultVisGiven_ReturnsDefaultVis_WhenNoAccessModifierPresent(
        Visibility defaultVis,
        SyntaxKind defaultSyntaxKind)
    {
        // Arrange
        var modifiers = SyntaxFactory.TokenList(
            SyntaxFactory.Token(defaultSyntaxKind),
            SyntaxFactory.Token(SyntaxKind.StaticKeyword),
            SyntaxFactory.Token(SyntaxKind.ReadOnlyKeyword)
        );

        // Act
        var result = VisibilityExtractor.GetVisibilitySymbol(modifiers, defaultVis);

        // Assert
        result.ShouldBe(defaultVis);
    }

    [Theory]
    [InlineData(SyntaxKind.GetKeyword, AccessorType.Get)]
    [InlineData(SyntaxKind.SetKeyword, AccessorType.Set)]
    [InlineData(SyntaxKind.InitKeyword, AccessorType.Init)]
    public void GetAccessorType_ReturnsExpectedAccessorType_WhenValidModifierGiven(
        SyntaxKind modifierKind,
        AccessorType expectedAccessorType)
    {
        // Arrange
        var modifier = SyntaxFactory.Token(modifierKind);

        // Act
        var result = VisibilityExtractor.GetAccessorType(modifier);

        // Assert
        result.ShouldBe(expectedAccessorType);
    }

    [Fact]
    public void GetAccessorType_ReturnsGet_WhenNoAccessorModifierGiven()
    {
        // Arrange
        var modifier = SyntaxFactory.Token(SyntaxKind.StaticKeyword);

        // Act
        var result = VisibilityExtractor.GetAccessorType(modifier);

        // Assert
        result.ShouldBe(AccessorType.Get);
    }
}