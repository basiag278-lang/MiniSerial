using MiniSerial.Model;
using MiniSerial.Serialization;

var person = new Person
{
    FirstName = "Anna",
    LastName = "Nowak",
    Age = 23,
    Role = Role.Admin
};
person.SetActive(false);

Console.WriteLine("== Serializacja ==");
var text = Serializer.Serialize(person);
Console.WriteLine(text);

Console.WriteLine("== Deserializacja ==");
var back = Serializer.Deserialize<Person>(text);
Console.WriteLine($"{back.FirstName} {back.LastName}, wiek={back.Age}, rola={back.Role}, aktywny={back.IsActive}");
Console.WriteLine($"Notatka (nieserializowana): {back.Notatka}");
