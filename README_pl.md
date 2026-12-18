# MiniSerial - serializacja sterowana atrybutami

Zaimplementuj prosty serializator tekstowy. Klasa `Person` opisuje atrybutami `[Serialize]`, ktore skladowe maja trafic do tekstu i pod jaka nazwa. Nie zmieniaj `Person.cs` ani `Program.cs`.

Format docelowy to jedna linia na skladowa:

```
imie=Anna
nazwisko=Nowak
Age=23
rola=Admin
aktywny=False
```

## Zadania

### 1. `SerializeAttribute` (1 pkt)
- Atrybut dozwolony na **wlasciwosciach i polach** (dwa cele naraz, polacz je operatorem `|`).
- Konstruktor z opcjonalnym parametrem nazwy, tak by dzialalo zarowno `[Serialize]`, jak i `[Serialize("imie")]`.
- `Name` tylko do odczytu, moze byc `null`.
- `Order` (int, domyslnie 0) do sortowania linii.

### 2. `Serializer.Serialize(object obj)` (2 pkt)
- Pobierz rzeczywisty typ obiektu.
- Zbierz **wlasciwosci i pola** oznaczone `[Serialize]`, w tym **prywatne** (odpowiednie `BindingFlags`).
- Klucz to `Name` z atrybutu, a gdy jest `null` - nazwa skladowej.
- Linie posortuj po `Order`, a przy rownym `Order` po kluczu.
- Wartosc zamien na tekst przez `ToString()`. `null` zapisz jako pusty tekst.
- Skladowe bez atrybutu pomijaj.

### 3. `Serializer.Deserialize<T>(string text)` (2 pkt)
- Utworz `T` przez `new()`.
- Podziel tekst na linie, kazda na klucz i wartosc po pierwszym znaku `=`.
- Znajdz skladowa o tym kluczu. Nieznany klucz -> `ArgumentException`.
- Zamien tekst na typ skladowej: `string`, `int`, `double`, `bool`, `enum` (bez rozrozniania wielkosci liter). Inny typ -> `NotSupportedException`.
- Ustaw wartosc, takze w prywatnym polu.
- Puste linie pomijaj.

### 4. Bonus (nieoceniany)
- Dodaj `[Serialize(Order = 1)]` do kilku skladowych i sprawdz, czy kolejnosc linii sie zmienia.
- Obsluz typy `Nullable<int>` (czyli `int?`).

## Podpowiedzi

`AttributeTargets.Property | AttributeTargets.Field`, `Type.GetProperties(...)`, `Type.GetFields(...)`,
`BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic`,
`MemberInfo.Name`, `PropertyInfo.PropertyType` / `FieldInfo.FieldType`,
`PropertyInfo.GetValue/SetValue`, `FieldInfo.GetValue/SetValue`,
`string.Split`, `Enum.TryParse(Type, string, bool, out object?)`, `Enum.IsDefined`.

**Uwaga na wspolny typ.** `PropertyInfo` i `FieldInfo` to dwie rozne klasy, ale obie dziedzicza po `MemberInfo`. Zeby nie pisac dwa razy tej samej logiki, warto zebrac je do jednej listy `MemberInfo` i w jednym miejscu rozgalezic sie na odczyt typu i wartosci.

## Uruchomienie

```
dotnet run
```
