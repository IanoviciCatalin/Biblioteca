namespace IanoviciCatalin;

public abstract class informatii
{
    public string Titlu { get; protected set; }
    public int Zile{get; protected set;}

    public informatii(string titlu, int zile)
    {
        Titlu = titlu;
        Zile = zile;
    }

    public abstract int calcularepret();

    public abstract void validare();

    public abstract string tostring();
}