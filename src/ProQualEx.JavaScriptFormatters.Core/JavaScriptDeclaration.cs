namespace ProQualEx.JavaScriptFormatters.Core;

internal static class JavaScriptDeclaration
{
    internal static string Build(JavaScriptOutputFormatterOptions options, Type? objectType)
    {
        if (options.ExportAsDefault)
        {
            return "export default ";
        }

        string keyword = options.VariableKind switch
        {
            JavaScriptVariableKind.Const => "const",
            JavaScriptVariableKind.Let => "let",
            JavaScriptVariableKind.Var => "var",
            _ => "const",
        };

        string name = JavaScriptVariableName.Get(objectType, options.DefaultVariableName);

        return $"{keyword} {name} = ";
    }
}
