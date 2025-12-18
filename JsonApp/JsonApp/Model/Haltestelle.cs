using System.Runtime.InteropServices.JavaScript;
namespace JsonApp.Model;

public class Haltestelle
{
    public string Name  { get; set; }
    public string Zeit { get; set; }

    public Haltestelle()
    { }

    public Haltestelle(string name, string zeit)
    {
        Zeit = zeit;
        Name = name;
    }
}
