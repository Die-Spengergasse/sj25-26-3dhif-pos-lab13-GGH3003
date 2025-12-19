namespace JsonApp.Model;

public class Busnetz
{
    public List<Buslinie> Buslinien { get; set; }

    public Busnetz()
    {
    }

    public Busnetz(List<Buslinie> buslinien)
    {
        Buslinien = buslinien;
    }
}