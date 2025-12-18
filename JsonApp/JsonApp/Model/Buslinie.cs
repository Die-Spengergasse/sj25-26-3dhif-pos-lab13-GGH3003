namespace JsonApp.Model;

public class Buslinie
{
    public string LinienNummer { get; set; }

    public string Fahrer { get; set; }

    public Haltestelle[] Haltestellen { get; set; }
}