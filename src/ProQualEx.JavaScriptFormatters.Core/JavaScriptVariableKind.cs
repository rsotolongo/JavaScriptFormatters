namespace ProQualEx.JavaScriptFormatters.Core;

/// <summary>
/// The JavaScript variable declaration written in front of the object literal.
/// </summary>
public enum JavaScriptVariableKind
{
    /// <summary>
    /// Write <c language="javascript">const name = ...</c>.
    /// </summary>
    Const = 0,

    /// <summary>
    /// Write <c language="javascript">let name = ...</c>.
    /// </summary>
    Let = 1,

    /// <summary>
    /// Write <c language="javascript">var name = ...</c>.
    /// </summary>
    Var = 2,
}
