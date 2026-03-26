namespace IanoviciCatalin;

public class reviste:informatii
{
    public int NumarPagini { get; protected set; }
    public int editie { get; protected set; }
    public reviste(string titlu, int editie, int zile) : base(titlu, zile)
    {
        
    }
    
    public override int calcularepret()
    {
        return Zile* 1;
    }
    
    public override void validare()
    {
        if (Titlu.Length > 40)
        {
            Console.WriteLine("Nu are voie sa fie mai lung de 40 de caractere!");
        }
    }
    
    public override string tostring()
    {
        return $"Nume carte {Titlu}, pagini {NumarPagini}, editie {editie}";
    }
}