using Analyzer.Models;
using Microsoft.CodeAnalysis;

namespace Analyzer.Extractors.Common
{
    public static class VisibilityExtractor
    {
        /// <summary>
        /// Determines the visibility level based on the specified list of syntax modifiers.
        /// </summary>
        /// <param name="modifiers">A list of syntax tokens representing access modifiers to evaluate. Typically contains tokens such as "public",
        /// "private", "protected", or "internal".</param>
        /// <param name="defaultVis">The default visibility to return if no recognized access modifier is present in the list. Defaults to <see
        /// cref="Visibility.Private"/>.</param>
        /// <returns>A <see cref="Visibility"/> value corresponding to the first recognized access modifier in the list, or the
        /// specified default visibility if none are found.</returns>
        public static Visibility GetVisibilitySymbol(SyntaxTokenList modifiers, Visibility defaultVis = Visibility.Private)
        {
            if (modifiers.Any(m => m.Text == "public"))
                return Visibility.Public;
            else if (modifiers.Any(m => m.Text == "private"))
                return Visibility.Private;
            else if (modifiers.Any(m => m.Text == "protected"))
                return Visibility.Protected;
            else if (modifiers.Any(m => m.Text == "internal"))
                return Visibility.Internal;

            return defaultVis;
        }

        /// <summary>
        /// Determines the accessor type represented by the specified syntax token.
        /// </summary>
        /// <param name="modifier">The syntax token to evaluate. The token's text should be "get", "set", or "init" to correspond to a property
        /// accessor.</param>
        /// <returns>An AccessorType value that corresponds to the specified modifier. Returns AccessorType.Get if the modifier does
        /// not match a known accessor.</returns>
        public static AccessorType GetAccessorType(SyntaxToken modifier)
        {
            if (modifier.Text == "get")
                return AccessorType.Get;
            else if (modifier.Text == "set")
                return AccessorType.Set;
            else if (modifier.Text == "init")
                return AccessorType.Init;

            return AccessorType.Get; // default to get
        }
    }
}