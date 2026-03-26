namespace IanoviciCatalin;

public class carti:informatii
{
    public int NumarPagini { get; protected set; }
    public int Pret { get; protected set; }
    public string Autor { get; protected set; }
    public carti(string titlu, string autor, int zile) : base(titlu, zile)
    {
        Autor = autor;
    }

    public override int calcularepret()
    {
        return Zile* 2;
    }
    
    public override void validare()
    {
        if (Titlu.Length > 40)
        {
            Console.WriteLine("Nu are voie sa fie mai lung de 40 de caractere!");
        }

        if (Autor.Length > 50)
        {
            Console.WriteLine("50 de caractere maxim!");
        }
    }

    public override string tostring()
    {
        return $"Nume carte {Titlu}, autor {Autor}, pret{Pret}";
    }
}