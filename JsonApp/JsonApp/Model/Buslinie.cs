namespace JsonApp.Model;

public class Buslinie
{
    int Liniennummer { get; set; }
    string Name { get; set; }
    List<Haltestelle> Haltestellen { get; set; }

    public Buslinie(string name, int liniennummer,  List<Haltestelle> haltestellen)
    {
        Name = name;
        Liniennummer = liniennummer;
        Haltestellen = haltestellen;
    }
}