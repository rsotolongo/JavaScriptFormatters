namespace ProQualEx.JavaScriptFormatters.Core;

internal static class JavaScriptIdentifierPolicy
{
    private static readonly string[] ReservedWords =
    [
        "arguments", "await", "break", "case", "catch", "class", "const", "continue", "debugger",
        "default", "delete", "do", "else", "enum", "eval", "export", "extends", "false", "finally",
        "for", "function", "if", "implements", "import", "in", "instanceof", "interface", "let",
        "new", "null", "package", "private", "protected", "public", "return", "static", "super",
        "switch", "this", "throw", "true", "try", "typeof", "var", "void", "while", "with", "yield",
    ];

    private static readonly string[] PrototypePollutingNames = ["__proto__", "constructor", "prototype"];

    internal static bool IsIdentifier(string name)
    {
        if (name.Length is 0 || IsReserved(name) || !IsStartCharacter(name[0]))
        {
            return false;
        }

        for (int index = 1; index < name.Length; index++)
        {
            if (!IsPartCharacter(name[index]))
            {
                return false;
            }
        }

        return true;
    }

    // Writing { __proto__: value } in a literal replaces the object's prototype instead of adding
    // a property, so those names are emitted as computed keys { ["__proto__"]: value }.
    internal static bool IsPrototypePolluting(string name)
    {
        return Array.IndexOf(PrototypePollutingNames, name) >= 0;
    }

    private static bool IsReserved(string name)
    {
        return Array.IndexOf(ReservedWords, name) >= 0;
    }

    // ASCII letters only: a non-ASCII letter such as "café" is a legal JavaScript identifier, but the
    // formatter quotes it so the payload stays readable in every encoding.
    private static bool IsStartCharacter(char value)
    {
        return char.IsAsciiLetter(value) || value is '_' or '$';
    }

    private static bool IsPartCharacter(char value)
    {
        return IsStartCharacter(value) || char.IsAsciiDigit(value);
    }
}
