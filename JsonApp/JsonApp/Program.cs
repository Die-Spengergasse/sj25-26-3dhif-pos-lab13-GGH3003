using System.Text.Json;
using JsonApp.Model;

public class Program
{
    static void Main(string[] args)
    {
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
        Haltestelle h5 = new Haltestelle("Moedling","07:04");

        List<Haltestelle> hs0 = new List<Haltestelle>();
        hs0.Add(h3);
        hs0.Add(h2);
        List<Haltestelle> hs1 = new List<Haltestelle>();
        hs0.Add(h1);
        hs0.Add(h4);
        List<Haltestelle> hs2 = new List<Haltestelle>();
        hs0.Add(h3);
        hs0.Add(h5);
        List<Haltestelle> hs3 = new List<Haltestelle>();
        hs0.Add(h5);
        hs0.Add(h2);

        Buslinie bl0 = new Buslinie("255","Herr Huber",hs0);
        Buslinie bl1 = new Buslinie("14","Herr Mayer",hs1);
        Buslinie bl2 = new Buslinie("264","Frau Mueller",hs2);
        Buslinie bl3 = new Buslinie("265","Frau abc",hs3);

        List<Buslinie> bls = new List<Buslinie>();
        foreach (Buslinie bl in bFromFile.Buslinien) 
            bls.Add(bl);
        bls.Add(bl0);
        bls.Add(bl1);
        bls.Add(bl2);
        bls.Add(bl3);
        //Buslinie[] bls = new []{bl0, bl1, bl2, bl3};

        Busnetz bn = new Busnetz(bls);

        string newJson = JsonSerializer.Serialize(bn, new JsonSerializerOptions{ WriteIndented = true });
        File.WriteAllText("busnetzNeu.json", newJson);
    }
}

/*}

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

//Console.WriteLine($"Linie {}, Fahrer: {bFromFile.Fahrer}");

/*
pFromFile.Name = "SusiNeu";
string jsonFrom_pFromFile = JsonSerializer.Serialize(pFromFile, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText("personNeu.json", jsonFrom_pFromFile);
*/

