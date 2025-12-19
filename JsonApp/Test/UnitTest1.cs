using JsonApp.Model;

namespace Test;

public class UnitTest1
{
    
    [Fact]
    public void TestHalteStellenFuerFahrer()
    {
        Busnetz bn = Program0.createBusnetz(null);
        Assert.Equal(2,Program0.allHaltestellenForFahrer("Herr Huber", bn).Count);
        Assert.False(Program0.allHaltestellenForFahrer("Frau abc", bn).Count == 1);
    }

    [Fact]
    public void TestBusnetzContains()
    {
        Busnetz bn = Program0.createBusnetz(null);
        
        Haltestelle h1 = new Haltestelle("Matzleinsdorferplatz", "07:00");
        Haltestelle h2 = new Haltestelle("Liesing", "07:01");
        Haltestelle h5 = new Haltestelle("Moedling", "07:04");
        
        List<Haltestelle> hs3 = new List<Haltestelle>();
        hs3.Add(h5);
        hs3.Add(h2);
        
        //Buslinie bl3 = new Buslinie("265", "Frau abc", hs3);
        //Buslinie bl = new Buslinie("666", "Frau abc", hs3);
        
        Assert.Contains(h2, hs3);
        Assert.Contains(h5, hs3);
        Assert.DoesNotContain(h1,hs3);
        Assert.Contains(bn.Buslinien, bl => bl.LinienNummer == "265" && bl.Fahrer == "Frau abc");
        Assert.DoesNotContain(bn.Buslinien, bl => bl.LinienNummer == "666");
    }
}