namespace JsonApp.Model;

public class Buslinie
{
    public string LinienNummer { get; set; }

    public string Fahrer { get; set; }

    public List<Haltestelle> Haltestellen { get; set; }

    public Buslinie()
    {
    }

    public Buslinie(string linienNummer, string fahrer, List<Haltestelle> haltestelle)
    {
        LinienNummer = linienNummer;
        Fahrer = fahrer;
        Haltestellen = haltestelle;
    }
}