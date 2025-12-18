namespace JsonApp.Model;

public class Busnetz
{
    List<Buslinie> Buslinien { get; set; }

    public Busnetz(List<Buslinie> buslinien)
    {
        Buslinien = buslinien;
    }
}