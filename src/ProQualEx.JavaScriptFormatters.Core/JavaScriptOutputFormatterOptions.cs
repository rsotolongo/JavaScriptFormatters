namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// Configures how a JavaScript object literal is written.
/// </summary>
public class JavaScriptOutputFormatterOptions
{
    /// <summary>
    /// The binding name used when neither <see cref="BindingName"/> nor the result type provides a usable one.
    /// </summary>
    public const string FallbackBindingName = "value";

    /// <summary>
    /// Gets or sets the binding name written in front of the literal, used regardless of the result type. When null,
    /// the default, the name is derived from the type, and <see cref="FallbackBindingName"/> is used when the type
    /// has none. A name that is not a valid JavaScript identifier is ignored.
    /// </summary>
    public string? BindingName { get; set; }

    /// <summary>
    /// Gets or sets the declaration written in front of the literal.
    /// </summary>
    public JavaScriptDeclarationKind DeclarationKind { get; set; } = JavaScriptDeclarationKind.Const;

    /// <summary>
    /// Gets or sets a value indicating whether to write <c language="javascript">export default</c> instead of a
    /// declaration, for ES modules. This ignores <see cref="DeclarationKind"/> and the binding name.
    /// </summary>
    public bool ExportAsDefault { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether every property name is quoted. When false, the
    /// default, a name is written bare only if it is a valid JavaScript identifier.
    /// </summary>
    public bool QuotePropertyNames { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the literal is written on a single line without whitespace.
    /// When false, the default, it is spread over multiple lines with 4-space indentation.
    /// </summary>
    public bool WriteCompacted { get; set; }
}
