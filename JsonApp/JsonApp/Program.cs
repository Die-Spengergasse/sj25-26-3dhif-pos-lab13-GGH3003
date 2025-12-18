using System.Text.Json;
using JsonApp.Model;


string text = "Er sagte: \"Hallo\"";
Console.WriteLine(text);
string text1 = @"Er sagte: ""Hallo""";
Console.WriteLine(text1);


/*

string json = "{ " +
    "\"name\": \"Max\", " +
    "\"Alter\": 25, " +
    "\"Hobbys\": [\"Fußball\", \"Lesen\"], " +
    "\"Student\": true " +
"}";

string json1 = @"{
    ""name"": ""Max"",
    ""Alter"": 25,
    ""Hobbys"": [""Fußball"", ""Lesen""],
    ""Student"": true
}";



Person p = JsonSerializer.Deserialize<Person>(json1);

Console.WriteLine(p.Name);   // Max
Console.WriteLine(p.Alter);  // 25

*/

/*

Person p1 = new Person
{
    Name = "Lisa",
    Alter = 30,
    Hobbys = new List<string> { "Kochen", "Reisen" },
    Student = false
};

string jsonFromPerson = JsonSerializer.Serialize(p1, new JsonSerializerOptions { WriteIndented = false });
Console.WriteLine(jsonFromPerson);

*/


 
string jsonFromFile = File.ReadAllText("busnetz.json");
Busnetz bFromFile = JsonSerializer.Deserialize<Busnetz>(jsonFromFile);
foreach (Buslinie b in bFromFile.Buslinien)
{
    Console.WriteLine(b.Fahrer);
    Console.WriteLine(b.LinienNummer);
    foreach (Haltestelle h in b.Haltestellen)
    {
        Console.WriteLine(h.Name);
        Console.WriteLine(h.Zeit);
    }
}

Haltestelle h1 = new Haltestelle("Matzleinsdorferplatz","07:00");
Haltestelle h2 = new Haltestelle("Liesing","07:01");
Haltestelle h3 = new Haltestelle("Kaltenleutgeben am Brand","07:02");
Haltestelle h4 = new Haltestelle("Stephansplatz","07:03");

Haltestelle[] hs1 = new []{h3, h2};
Haltestelle[] hs2 = new []{h1, h4};

Buslinie bl1 = new Buslinie("255","Herr Huber",hs1);
//Console.WriteLine($"Linie {}, Fahrer: {bFromFile.Fahrer}");

/*
pFromFile.Name = "SusiNeu";
string jsonFrom_pFromFile = JsonSerializer.Serialize(pFromFile, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText("personNeu.json", jsonFrom_pFromFile);
*/

