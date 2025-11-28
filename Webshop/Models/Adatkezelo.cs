using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webshop.Models;

namespace Webshop.Models
{
    public static class Adatkezelo
    {
        public static List<Termek> BeolvasTermekek(string fajl)
        {
            var lista = new List<Termek>();

            foreach (var sor in File.ReadAllLines(fajl).Skip(1))
            {
                var d = sor.Split(',');

                lista.Add(new Termek
                {
                    Id = int.Parse(d[0]),
                    TermekNev = d[1],
                    Ar = int.Parse(d[2]),
                    Kategoria = d[3]
                });
            }

            return lista;
        }

        public static List<Rendeles> BeolvasRendelesek(string fajl)
        {
            var lista = new List<Rendeles>();

            foreach (var sor in File.ReadAllLines(fajl).Skip(1))
            {
                var d = sor.Split(',');

                lista.Add(new Rendeles
                {
                    Id = int.Parse(d[0]),
                    TermekId = int.Parse(d[1]),
                    Vasarlo = d[2],
                    Datum = DateTime.Parse(d[3]),
                    Mennyiseg = int.Parse(d[4]),

                });
            }

            return lista;
        }

        public static void ListazTermekek(List<Termek> termekek)
        {
            Console.WriteLine("\n--- TERMÉKEK LISTÁJA ---\n");

            foreach (var t in termekek)
            {
                Console.WriteLine(
                    $"ID: {t.Id}   | Név: {t.TermekNev} | Ár: {t.Ar} Ft | Kategória: {t.Kategoria}"
                );
            }

            Console.WriteLine("\n-------------------------\n");
        }

        public static void ListazRendelesek(List<Rendeles> rendelesek)
        {
            Console.WriteLine("\n--- RENDELÉSEK LISTÁJA ---\n");

            foreach (var r in rendelesek)
            {
                Console.WriteLine(
                    $"ID: {r.Id}   | Név: {r.Vasarlo} | Termék Id: {r.TermekId} | Dátum: {r.Datum} | Mennyiség: {r.Mennyiseg}"
                );
            }

            Console.WriteLine("\n-------------------------\n");

        }

        public static void addTermek(List<Termek> termekek)
        {
            
            var utolsoid = termekek.OrderByDescending(x => x.Id).Select(x => x.Id).First();
            //int idd = Convert.ToInt32(utolsoid.Substring(1));
            Console.WriteLine("A következő Id a(z)  " + (utolsoid + 1) + " szám");

            Console.WriteLine("\nÚj Termék");

            Console.Write("\nKérek egy Termék nevet: ");
            string termekNev = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(termekNev))
            {
                Console.WriteLine("A termék név nem lehet üres.");
                return;
            }


            int szam;

            while (true)
            {
                Console.Write("\nKérek egy Termék árat: ");
                string beker = Console.ReadLine();

                if (int.TryParse(beker, out szam))
                {
                    
                    break; // sikerült, kilépünk a ciklusból
                }
                else
                {
                    Console.WriteLine("Hiba: csak számot adhatsz meg!");
                }
            }
            int ar = szam;





            Console.Write("\nKérek egy Termék kategóriát: ");
            string kategoria = Console.ReadLine();
            Console.WriteLine("\n" + "Id:" + (utolsoid + 1) + ", Termék: " + termekNev + ", Ár: " + ar + ", Kategória: " + kategoria);

            Console.Write("\nRögzíthetem a terméket (i/n): ");
            string valasz = Console.ReadLine();
            if (valasz.ToLower() != "i") return;
            termekek.Add(new Termek { Id = utolsoid + 1, TermekNev = termekNev, Ar = ar, Kategoria = kategoria });

        }

        public static void addRendeles(List<Rendeles> rendelesek)
        {
            var utolsoid = rendelesek.OrderByDescending(x => x.Id).Select(x => x.Id).First();
            //int idd = Convert.ToInt32(utolsoid.Substring(1));
            Console.WriteLine("A következő Id a(z)  " + (utolsoid + 1) + " szám");
            Console.WriteLine("\nÚj Rendelés");
            Console.Write("\nKérek egy Vásárló nevet: ");
            string vasarlo = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(vasarlo))
            {
                Console.WriteLine("A vásárló név nem lehet üres.");
                return;
            }
            int szam;
            while (true)
            {
                Console.Write("\nKérek egy Termék Id-t: ");
                string beker = Console.ReadLine();
                if (int.TryParse(beker, out szam))
                {
                    
                    break; // sikerült, kilépünk a ciklusból
                }
                else
                {
                    Console.WriteLine("Hiba: csak számot adhatsz meg!");
                }
            }
            int termekId = szam;


            while (true)
            {
                Console.Write("\nKérek egy Mennyiséget: ");
                string beker = Console.ReadLine();
                if (int.TryParse(beker, out szam))
                {
                    
                    break; // sikerült, kilépünk a ciklusból
                }
                else
                {
                    Console.WriteLine("Hiba: csak számot adhatsz meg!");
                }
            }

            int mennyiseg = szam;

            DateTime datum = DateTime.Now;
            Console.WriteLine("\n" + "Id:" + (utolsoid + 1) + ", Vásárló: " + vasarlo + ", Termék Id: " + termekId + ", Dátum: " + datum + ", Mennyiség: " + mennyiseg);
            Console.Write("\nRögzíthetem a rendelést (i/n): ");
            string valasz = Console.ReadLine();
            if (valasz.ToLower() != "i") return;
            rendelesek.Add(new Rendeles { Id = utolsoid + 1, Vasarlo = vasarlo, TermekId = termekId, Datum = datum, Mennyiseg = mennyiseg });
        }

        public static void MentTermekek(string fajl, List<Termek> termekek)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,TermekNev,Ar,Kategoria");
            foreach (var t in termekek)
            {
                sb.AppendLine(t.ToString());
            }
            File.WriteAllText(fajl, sb.ToString());
        }
        public static void MentRendelesek(string fajl, List<Rendeles> rendelesek)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,TermekId,Vasarlo,Datum,Mennyiseg");
            foreach (var r in rendelesek)
            {
                sb.AppendLine(r.ToString());
            }
            File.WriteAllText(fajl, sb.ToString());
        }

        public static void deleteTermek(List<Termek> termekek)
        {
            Console.Write("\nKérem a törlendő termék Id-ját: ");
            int torlendoId = Convert.ToInt32(Console.ReadLine());
            var torlendoTermek = termekek.FirstOrDefault(t => t.Id == torlendoId);
            try 
            {
                if (torlendoId <= 0)
                {
                    Console.WriteLine("A termék Id nem lehet nulla vagy negatív.");
                    return;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("A termék Id-nak számnak kell lennie.");
                return;
            }
            if (torlendoTermek != null)
            {
                termekek.Remove(torlendoTermek);
                Console.WriteLine("A termék, amit törölni akar:");
                Console.WriteLine(
                    $"ID: {torlendoTermek.Id}   | Név: {torlendoTermek.TermekNev} | Ár: {torlendoTermek.Ar} Ft | Kategória: {torlendoTermek.Kategoria}"
                );
                Console.Write("\nTörölhetem a terméket (i/n): ");
                string valasz = Console.ReadLine();
                if (valasz.ToLower() != "i") return;

                Console.WriteLine($"A(z) {torlendoId} Id-jú termék sikeresen törölve.");
            }
            else
            {
                Console.WriteLine($"Nincs ilyen Id-jú termék: {torlendoId}");
            }
        }

        public static void deleteRendeles(List<Rendeles> rendelesek)
        {
            Console.Write("\nKérem a törlendő rendelés Id-ját: ");
            int torlendoId = Convert.ToInt32(Console.ReadLine());
            var torlendoRendeles = rendelesek.FirstOrDefault(r => r.Id == torlendoId);
            if (torlendoRendeles != null)
            {
                rendelesek.Remove(torlendoRendeles);
                Console.WriteLine("A rendelés, amit törölni akar:");
                Console.WriteLine(
                    $"ID: {torlendoRendeles.Id}   | Név: {torlendoRendeles.Vasarlo} | Termék Id: {torlendoRendeles.TermekId} | Dátum: {torlendoRendeles.Datum} | Mennyiség: {torlendoRendeles.Mennyiseg}"
                );
                Console.Write("\nTörölhetem a rendelést (i/n): ");
                string valasz = Console.ReadLine();
                if (valasz.ToLower() != "i") return;

                Console.WriteLine($"A(z) {torlendoId} Id-jú rendelés sikeresen törölve.");
            }
            else
            {
                Console.WriteLine($"Nincs ilyen Id-jú rendelés: {torlendoId}");
            }
        }
    }
}
