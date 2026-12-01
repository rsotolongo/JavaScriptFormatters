namespace ProQualEx.JavaScriptFormatters.Core;

internal static class JavaScriptDeclaration
{
    internal static string Build(JavaScriptOutputFormatterOptions formatterOptions, Type? objectType)
    {
        if (formatterOptions.ExportAsDefault)
        {
            return "export default ";
        }

        string keyword = formatterOptions.DeclarationKind switch
        {
            JavaScriptDeclarationKind.Const => "const",
            JavaScriptDeclarationKind.Let => "let",
            JavaScriptDeclarationKind.Var => "var",
            _ => "const",
        };

        string name = JavaScriptBindingName.Get(objectType, formatterOptions.BindingName);

        return $"{keyword} {name} = ";
    }
}
