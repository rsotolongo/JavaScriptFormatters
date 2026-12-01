using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace ProQualEx.JavaScriptFormatters.Core;

internal sealed class JavaScriptObjectWriter
{
    private const char _newLine = '\n';
    private const int _indentSize = 4;
    private static readonly string LineSeparator = char.ConvertFromUtf32(0x2028);
    private static readonly string ParagraphSeparator = char.ConvertFromUtf32(0x2029);
    private readonly StringBuilder _builder = new();
    private readonly JavaScriptOutputFormatterOptions _formatterOptions;
    private readonly JsonSerializerOptions _serializerOptions;

    internal JavaScriptObjectWriter(JavaScriptOutputFormatterOptions formatterOptions, JsonSerializerOptions serializerOptions)
    {
        _formatterOptions = formatterOptions;
        _serializerOptions = serializerOptions;
    }

    internal string Write(string declaration, JsonElement root)
    {
        _builder.Clear().Append(declaration);
        Visit(root, 0);
        _builder.Append(';');

        return _builder.ToString();
    }

    private void Visit(JsonElement element, int depth)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                {
                    WriteObject(element, depth);
                    break;
                }

            case JsonValueKind.Array:
                {
                    WriteArray(element, depth);
                    break;
                }

            case JsonValueKind.String:
                {
                    _builder.Append(Literal(element.GetString() ?? string.Empty));
                    break;
                }

            case JsonValueKind.Number:
                {
                    // Raw text keeps the exact digits the JSON serializer produced, so no precision is lost.
                    _builder.Append(element.GetRawText());
                    break;
                }

            case JsonValueKind.True:
                {
                    _builder.Append("true");
                    break;
                }

            case JsonValueKind.False:
                {
                    _builder.Append("false");
                    break;
                }

            case JsonValueKind.Null:
            case JsonValueKind.Undefined:
                {
                    _builder.Append("null");
                    break;
                }

            default:
                // Every JsonValueKind is covered above, so this is reachable only from a corrupted element.
                throw new UnreachableException();
        }
    }

    private void WriteObject(JsonElement element, int depth)
    {
        _builder.Append('{');
        int childDepth = depth + 1;
        bool wroteProperty = false;

        foreach (JsonProperty property in element.EnumerateObject())
        {
            if (wroteProperty)
            {
                _builder.Append(',');
            }

            wroteProperty = true;
            WriteNewLine(childDepth);
            WritePropertyName(property.Name);
            WriteValueSeparator();
            Visit(property.Value, childDepth);
        }

        if (wroteProperty)
        {
            WriteNewLine(depth);
        }

        _builder.Append('}');
    }

    private void WriteArray(JsonElement element, int depth)
    {
        _builder.Append('[');
        int childDepth = depth + 1;
        bool wroteItem = false;

        foreach (JsonElement item in element.EnumerateArray())
        {
            if (wroteItem)
            {
                _builder.Append(',');
            }

            wroteItem = true;
            WriteNewLine(childDepth);
            Visit(item, childDepth);
        }

        if (wroteItem)
        {
            WriteNewLine(depth);
        }

        _builder.Append(']');
    }

    private void WritePropertyName(string name)
    {
        if (JavaScriptIdentifierPolicy.IsPrototypePolluting(name))
        {
            _builder.Append('[').Append(Literal(name)).Append(']');
            return;
        }

        if (!_formatterOptions.QuotePropertyNames && JavaScriptIdentifierPolicy.IsIdentifier(name))
        {
            _builder.Append(name);
            return;
        }

        _builder.Append(Literal(name));
    }

    private void WriteNewLine(int depth)
    {
        if (_formatterOptions.WriteCompacted)
        {
            return;
        }

        _builder.Append(_newLine).Append(' ', _indentSize * depth);
    }

    private void WriteValueSeparator()
    {
        if (!_formatterOptions.WriteCompacted)
        {
            _builder.Append(": ");
            return;
        }

        _builder.Append(':');
    }

    private string Literal(string value)
    {
        // JSON string escaping is a subset of JavaScript's. Three sequences still need attention:
        // "</string" could close an enclosing <script> block, and the two separators ended lines in
        // engines predating ES2019. Quotes and backslashes are already escaped by System.Text.Json.
        return JsonSerializer.Serialize(value, _serializerOptions)
            .Replace("</", "<\\/", StringComparison.Ordinal)
            .Replace(LineSeparator, "\\u2028", StringComparison.Ordinal)
            .Replace(ParagraphSeparator, "\\u2029", StringComparison.Ordinal);
    }
}
