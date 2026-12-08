using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Cykeluthyrning
{
    internal class HyraHantering
    {
        private List<Fordon> fordonLista = new List<Fordon>();
        private List<KundInfo> kundLista = new List<KundInfo>();
        private List<HyraUt> aktivaUthyrningar = new List<HyraUt>();

        public HyraHantering()
        {
            
            fordonLista.Add(new Cykel(1));
            fordonLista.Add(new Cykel(2));
            fordonLista.Add(new Elcykel(3, 80));
            fordonLista.Add(new Elcykel(4, 25));
        }

        public void VisaFordon()
        {
            Console.WriteLine("Nr\tTyp\tStatus\tBatteri");
            foreach (Fordon fordon in fordonLista)
            {
                string status;
                if (fordon.ArUthyrd)
                {
                    status = "uthyrd";
                }
                else
                {
                    status = "ledig";
                }
              
                string batteriInfo = "";

                if (fordon is Elcykel elcykel)
                {
                    batteriInfo = $"{elcykel.Batteriniva}%";
                }
                Console.WriteLine($"{fordon.Nummer}\t{fordon.Typ}\t{status}\t{batteriInfo}");
            }
        }

        public void RegistreraKund()
        {
            Console.Write("Namn: ");
            string namn = Console.ReadLine()!;
            if(string.IsNullOrWhiteSpace(namn))
            {
                Console.WriteLine("Var snäll och ange ett namn. ");
                return;
            }
            Console.Write("Ålder: ");
            if (!int.TryParse(Console.ReadLine(), out int alder) || alder <=0)
            {
                Console.WriteLine("Ange en giltig ålder.");
                return;
            }
            bool rattSvar = false;
            bool medlem = false;
            while(!rattSvar)
            {
                Console.Write("Medlem (j/n): ");

                ConsoleKeyInfo tangent = Console.ReadKey();
                Console.WriteLine();
                if (tangent.Key == ConsoleKey.J)
                {
                    medlem = true;
                    rattSvar = true;
                }
                else if (tangent.Key == ConsoleKey.N)
                {
                    medlem = false;
                    rattSvar = true;
                }
                else
                {
                    Console.WriteLine("Ogiltigt svar. ");
                }
                
            }

            kundLista.Add(new KundInfo(namn, alder, medlem));
            Console.WriteLine($"{namn} är registrerad.");

        }

        public void HyrUt()
        {
            Console.Write("Kund: ");
            string kundNamn = Console.ReadLine()!;
            KundInfo? kund = kundLista.FirstOrDefault(k => k.Namn.Equals(kundNamn, StringComparison.OrdinalIgnoreCase));

            if (kund == null)
            {
                Console.WriteLine("Kunden hittades inte.");
                return;
            }

            Console.Write("Fordonsnummer: ");
            if (!int.TryParse(Console.ReadLine(), out int fordonNr))
            {
                Console.WriteLine("Ange ett korrekt fordonsnummer.");
                return;
            }

            Fordon? fordon = fordonLista.FirstOrDefault(f => f.Nummer == fordonNr);

            if (fordon == null)
            {
                Console.WriteLine("Fordonet finns inte.");
                return;
            }

            if (fordon.ArUthyrd)
            {
                Console.WriteLine("Fordonet är redan uthyrt.");
                return;
            }

            if (fordon is Cykel && kund.Alder < 15)
            {
                Console.WriteLine("Kunden måste vara minst 15 år för att hyra en cykel.");
                return;
            }

            if (fordon is Elcykel elcykel)
            {
                if (kund.Alder < 18)
                {
                    Console.WriteLine("Kunden måste vara minst 18 år för att hyra en elcykel.");
                    return;
                }
                if (elcykel.Batteriniva < 30)
                {
                    Console.WriteLine($"{fordon.Typ} {fordon.Nummer} har för lite batteri ({elcykel.Batteriniva}%). Ladda den först.");
                    return;
                }
            }

            Console.Write("Antal timmar: ");
            if (!int.TryParse(Console.ReadLine(), out int timmar) || timmar <=0)
            {
                Console.WriteLine("Ange ett giltigt antal timmar.");
                return;
            }

            fordon.ArUthyrd = true;
            aktivaUthyrningar.Add(new HyraUt(kund, fordon, timmar));
            Console.WriteLine($"{kund.Namn} hyr {fordon.Typ} {fordon.Nummer} i {timmar} timmar.");
        }

        public void LamnaTillbaka()
        {
            Console.Write("Fordonsnummer: ");
            if (!int.TryParse(Console.ReadLine(), out int fordonNr))
            {
                Console.WriteLine("Ange ett korrekt fordonsnummer.");
                return;
            }

            HyraUt? uthyrning = aktivaUthyrningar.FirstOrDefault(u => u.Fordon.Nummer == fordonNr);
            if (uthyrning == null)
            {
                Console.WriteLine("Fordonet är inte uthyrt.");
                return;
            }

            Fordon fordon = uthyrning.Fordon;
            int timmar = uthyrning.AntalTimmar;
            decimal bruttoPris = fordon.Timpris * timmar;
            decimal rabatt = 0m;
            if (uthyrning.Kundinfo.Medlemskap)
            {
                rabatt = bruttoPris * 0.10m;
            }
            decimal totalPris = bruttoPris - rabatt;

            if (fordon is Elcykel elcykel)
            {
                elcykel.BatteriAnvand(timmar);
            }

            fordon.ArUthyrd = false;
            aktivaUthyrningar.Remove(uthyrning);

            Console.WriteLine("KVITTO");
            Console.WriteLine($"{fordon.Typ}, {timmar} timmar à {fordon.Timpris} kr");
            if (rabatt > 0)
            {
                Console.WriteLine($"Medlemsrabatt (10%)\t-{rabatt:F2} kr");
            }
            Console.WriteLine($"Att betala\t\t{totalPris:F2} kr");
        }

        public void LaddaElcykel()
        {
            Console.Write("Fordonsnummer: ");
            if (!int.TryParse(Console.ReadLine(), out int fordonNr))
            {
                Console.WriteLine("Ange ett korrekt fordonsnummer.");
                return;
            }

            Fordon? fordon = fordonLista.FirstOrDefault(f => f.Nummer == fordonNr);
            if (fordon is Elcykel elcykel)
            {
                if (elcykel.ArUthyrd)
                {
                    Console.WriteLine("Elcykeln är uthyrd och kan inte laddas.");
                    return;
                }
                elcykel.Ladda();
                Console.WriteLine($"Elcykel {elcykel.Nummer} är nu fulladdad.");
            }
            else if (fordon is Cykel)
            {
                Console.WriteLine("Vanliga cyklar behöver inte laddas.");
            }
            else
            {
                Console.WriteLine("Fordonet hittades inte.");
            }
        }
    }
}
