using MiniSerial.Serialization;

namespace MiniSerial.Model;

public enum Role { User, Admin, Guest }

// Nie zmieniaj tej klasy.
public class Person
{
    [Serialize("imie")]
    public string FirstName { get; set; } = "";

    [Serialize("nazwisko")]
    public string LastName { get; set; } = "";

    [Serialize]                       // bez nazwy -> uzyj nazwy skladowej
    public int Age { get; set; }

    [Serialize("rola")]
    public Role Role { get; set; } = Role.User;

    [Serialize("aktywny")]
    private bool _active = true;      // prywatne POLE, nie wlasciwosc

    public string Notatka { get; set; } = "to sie nie zapisuje";

    public void SetActive(bool value) => _active = value;
    public bool IsActive => _active;
}
