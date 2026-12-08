
using Cykeluthyrning;

HyraHantering hantering = new HyraHantering();
bool korKod = true;
while(korKod)
{
    Console.WriteLine("\n=== Kajens Cykeluthyrning ===");
    Console.WriteLine("1. Visa fordon  2. Registrera kund  3. Hyr ut");
    Console.WriteLine("4. Lämna tillbaka  5. Ladda  6. Avsluta");
    Console.Write("Val: ");

    string val = Console.ReadLine()!;
    switch(val)
    {
        case "1":
            hantering.VisaFordon();
            break;
        case "2":
            //Registrera kund
            hantering.RegistreraKund();
            break;
        case "3":
            //Hyr ut
            hantering.HyrUt();
            break;
        case "4":
            //Lämna tillbaka
            hantering.LamnaTillbaka();
            break;
        case "5":
            //Ladda
            hantering.LaddaElcykel();
            break;
        case "6":
            korKod = false;
            break;
        default:
            Console.WriteLine("Ogiltigt val. Välj mellan 1 och 6");
            break;
    }
}