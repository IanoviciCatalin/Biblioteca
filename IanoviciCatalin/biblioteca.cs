namespace IanoviciCatalin;

public class biblioteca
{
    public List<reviste> Reviste = new List<reviste>();
    public List<carti> Carti = new List<carti>();
    public string NumeBiblioteca { get; protected set; }
    public string AdresaBiblioteca { get; protected set; }

    public biblioteca(string numebiblioteca, string adresabiblioteca)
    {
        NumeBiblioteca = numebiblioteca;
        AdresaBiblioteca = adresabiblioteca;
    }

    public void AddReviste(reviste reviste)
    {
        Reviste.Add(reviste);
    }

    public void addCarti(carti carti)
    {
        addCarti(carti);
    }

    public void afisare()
    {
        foreach (reviste reviste in Reviste)
        {
            Console.WriteLine(reviste + " ");
        }

        foreach (carti carti in Carti)
        {
            Console.WriteLine(carti + " ");
        }
    }
}