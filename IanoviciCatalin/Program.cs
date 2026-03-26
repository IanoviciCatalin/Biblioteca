namespace IanoviciCatalin;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduceti numele: ");
        string numeb = Console.ReadLine();
        Console.WriteLine("Introduceti o adresa: ");
        string adresa = Console.ReadLine();
        var Biblioteca = new biblioteca(numeb, adresa);

        while (true)
        {
            Console.WriteLine("\n Meniu ");
            Console.WriteLine("1. Introduceti revista ");
            Console.WriteLine("2. Introduceti carte ");
            Console.WriteLine("3. Afisati toate publicatiile ");
            Console.WriteLine("4. Exit");
            int.TryParse(Console.ReadLine(), out int optiune);
            switch (optiune)
            {
                case 1:addRevista();
                    break;
                case 2:addCarte();
                    break;
                case 3:Biblioteca.afisare();
                    break;
                case 4:
                    return;
                default:
                    Console.WriteLine("Optiune non valida!");
                    break;
            }
        }
    }

    static void addCarte()
    {
        Console.WriteLine("Introduceti numele cartii: ");
        string numeb = Console.ReadLine();
        Console.WriteLine("Introduceti o autorul: ");
        string autor = Console.ReadLine();
        Console.WriteLine("Introduceti numarul de pagini: ");
        int.TryParse(Console.ReadLine(), out int pagina);
        var carti = new carti(numeb, autor, pagina); 
    }
    
    static void addRevista()
    {
        Console.WriteLine("Introduceti numele revistei: ");
        string numeb = Console.ReadLine();
        Console.WriteLine("Introduceti numarul de editie: ");
        int.TryParse(Console.ReadLine(), out int editie);
        Console.WriteLine("Introduceti numarul de pagini: ");
        int.TryParse(Console.ReadLine(), out int pagina);
        var carti = new reviste(numeb, editie, pagina);
    }

    
}