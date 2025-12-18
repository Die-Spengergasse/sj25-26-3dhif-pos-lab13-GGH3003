namespace JsonApp.Model;

public class Busnetz
{
    public Buslinie[] Buslinien { get; set; }

    public Busnetz()
    {
    }

    public Busnetz(Buslinie[] buslinien)
    {
        Buslinien = buslinien;
    }
}