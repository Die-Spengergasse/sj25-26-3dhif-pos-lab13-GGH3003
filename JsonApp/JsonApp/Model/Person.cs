using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JsonApp.Model;

public class Person
{
    [JsonPropertyName("name")]
    public string Name { get; set; }
    public int Alter { get; set; }
    public List<string> Hobbys { get; set; }
    public bool Student { get; set; }

    public override string? ToString()
    {
        string back = $"{Name} {Alter} {Student} Hobbys: ";
        foreach (var item in Hobbys)
        {
            back += item.ToString() + " ";

        }
        return back;
    }
}
