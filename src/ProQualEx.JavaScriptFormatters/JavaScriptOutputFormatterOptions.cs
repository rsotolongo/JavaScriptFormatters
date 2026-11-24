namespace ProQualEx.JavaScriptFormatters;

/// <summary>
/// Configures how <see cref="JavaScriptOutputFormatter"/> writes a JavaScript object literal.
/// </summary>
public class JavaScriptOutputFormatterOptions
{
    /// <summary>
    /// The variable name used when the result type carries no usable name.
    /// </summary>
    public const string FallbackVariableName = "value";

    /// <summary>
    /// Gets or sets a value indicating whether the literal is spread over multiple lines.
    /// </summary>
    public bool WriteIndented { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether every property name is quoted. When false, the
    /// default, a name is written bare only if it is a valid JavaScript identifier.
    /// </summary>
    public bool QuotePropertyNames { get; set; }

    /// <summary>
    /// Gets or sets the declaration written in front of the literal.
    /// </summary>
    public JavaScriptVariableKind VariableKind { get; set; } = JavaScriptVariableKind.Const;

    /// <summary>
    /// Gets or sets the variable name used when the result type has no usable name.
    /// </summary>
    public string DefaultVariableName { get; set; } = FallbackVariableName;

    /// <summary>
    /// Gets or sets a value indicating whether to write <c language="javascript">export default</c> instead of a
    /// declaration, for ES modules. This ignores <see cref="VariableKind"/> and the variable name.
    /// </summary>
    public bool ExportAsDefault { get; set; }
}
