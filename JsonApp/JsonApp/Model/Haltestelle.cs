using System.Runtime.InteropServices.JavaScript;

namespace JsonApp.Model;

public class Haltestelle
{
    string Name  { get; set; }
    TimeOnly Zeit { get; set; }

    public Haltestelle(TimeOnly zeit, string name)
    {
        Zeit = zeit;
        Name = name;
    }
}