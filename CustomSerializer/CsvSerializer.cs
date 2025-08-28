using System.Reflection;
using System.Text;

namespace Reflection;

public class CsvSerializer
{
    private const string Quotes = "&nbsp;";
    private const BindingFlags BindingFlags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;

    public string SerializeObjectToCsv(object f)
    {
        var stringBuilder = new StringBuilder();

        var fields = f.GetType().GetFields(bindingAttr: BindingFlags);
        foreach (var field in fields)
        {
            var name = field.Name;
            var value = field.GetValue(f)?.ToString()?.Replace("\"", Quotes);

            stringBuilder.Append($",\"{name}\":\"{value}\"");
        }

        return stringBuilder.ToString().TrimStart(',');
    }

    public object? DeserializeObjectFromCsv(string file)
    {
        var fields = file.Split("\",\"", StringSplitOptions.RemoveEmptyEntries);
        if (fields.Length == 0) return null;

        var f = new F();

        for (var i = 1; i < fields.Length; i++)
        {
            var parts = fields[i].Split("\":\"", StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) continue;

            var fieldName = parts[0];
            var fieldValue = parts[1].Replace("\"", "").Replace(Quotes, "\"");
            var field = f.GetType().GetField(name: fieldName, bindingAttr: BindingFlags);

            var value = Convert.ChangeType(fieldValue, field?.FieldType);
            field.SetValue(obj: f, value: value);
        }

        return f;
    }
}