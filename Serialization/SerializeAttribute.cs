namespace MiniSerial.Serialization;

// TODO (zadanie 1): atrybut [Serialize] na WLASCIWOSCIACH i POLACH.
// Konstruktor przyjmuje opcjonalna nazwe: [Serialize] albo [Serialize("imie")].
// Wlasciwosci: Name (string?, tylko odczyt), Order (int, domyslnie 0).
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class SerializeAttribute : Attribute
{
    public string? Name { get; }
    public int Order { get; set; } = 0;

    public SerializeAttribute(string? name = null)
    {
        Name = name;
    }
}
