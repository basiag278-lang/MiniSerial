using System.Globalization;
using System.Reflection;
using System.Text;

namespace MiniSerial.Serialization;

public static class Serializer
{
    // TODO (zadanie 2): zwroc tekst, linia na skladowa, w formacie "klucz=wartosc".
    public static string Serialize(object obj)
    {
        var type = obj.GetType();
        var prop = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        var result = new List<(int Order, string Key, string Value)>();

        foreach (var p in prop)
        {
            
            var attr = p.GetCustomAttribute<SerializeAttribute>();

            if (attr != null)
            {
                var key = attr?.Name ?? p.Name;
                var value = p.GetValue(obj)?.ToString() ?? "";

                result.Add((attr.Order, key, value));
            }
        }
        var sb = new StringBuilder();
        foreach (var e in result.OrderBy(e => e.Order).ThenBy(e => e.Key, StringComparer.Ordinal))
            sb.AppendLine($"{e.Key}={e.Value}");

        return sb.ToString();

    }

    // TODO (zadanie 3): odtworz obiekt T z tekstu.
    public static T Deserialize<T>(string text) where T : new()
    {
        var result = new T();
        var type = typeof(T);
        var props = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        var map = new Dictionary<string, MemberInfo>();

        foreach (var p in props)
        {
            var attr = p.GetCustomAttribute<SerializeAttribute>();
            if (attr != null)
                map[attr.Name ?? p.Name] = p;
        }

        foreach (var f in fields)
        {
            var attr = f.GetCustomAttribute<SerializeAttribute>();
            if (attr != null)
                map[attr.Name ?? f.Name] = f;
        }

        foreach (var line in text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var sep = line.IndexOf('=');
            if (sep < 0)
                throw new ArgumentException($"Zla linia: {line}");

            var key = line.Substring(0, sep);
            var raw = line.Substring(sep + 1);

            if (!map.TryGetValue(key, out var member))
                throw new ArgumentException($"Nieznany klucz: {key}");

            if (member is PropertyInfo pi)
                pi.SetValue(result, ConvertValue(raw, pi.PropertyType));
            else if (member is FieldInfo fi)
                fi.SetValue(result, ConvertValue(raw, fi.FieldType));
        }

        return result;
    }

    private static object ConvertValue(string raw, Type target)
    {
        if (target == typeof(string))
            return raw;

        if (target == typeof(int))
        {
            if (!int.TryParse(raw, out var i))
                throw new ArgumentException($"Nie mozna zamienic '{raw}' na int.");
            return i;
        }

        if (target == typeof(double))
        {
            if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var d))
                throw new ArgumentException($"Nie mozna zamienic '{raw}' na double.");
            return d;
        }

        if (target == typeof(bool))
        {
            if (!bool.TryParse(raw, out var b))
                throw new ArgumentException($"Nie mozna zamienic '{raw}' na bool.");
            return b;
        }

        if (target.IsEnum)
        {
            if (!Enum.TryParse(target, raw, ignoreCase: true, out var e)
                || e is null
                || !Enum.IsDefined(target, e))
                throw new ArgumentException($"Nieznana wartosc '{raw}' dla {target.Name}.");
            return e;
        }

        throw new NotSupportedException($"Nieobslugiwany typ: {target.Name}");
    }
}
