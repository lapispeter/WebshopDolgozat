using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Webshop.Models;

namespace Webshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Termek> termekLista = Adatkezelo.BeolvasTermekek(@"Data\termekek.csv");
            List<Rendeles> rendelesLista = Adatkezelo.BeolvasRendelesek(@"Data\rendelesek.csv");
            string termekekCsv = @"Data\termekek.csv";
            var termekek = Adatkezelo.BeolvasTermekek(termekekCsv);
            string rendelesekCsv = @"Data\rendelesek.csv";
            var rendelesek = Adatkezelo.BeolvasRendelesek(rendelesekCsv);


            string choice = " ";
            string valasztas = " ";
            while (choice != "8" && choice!="9")
            {
                Console.WriteLine("\nWEBSHOP ADATBÁZIS\n");
                Console.WriteLine("1. Termékek listázása");
                Console.WriteLine("2. Új termék hozzáadása");
                Console.WriteLine("3. Termék törlése");
                Console.WriteLine("4. Rendelések listázása");
                Console.WriteLine("5. Új rendelés hozzáadás");
                Console.WriteLine("6. Rendelés törlése");
                Console.WriteLine("7. Lekérdezések");
                Console.WriteLine("8. Kilépés és mentés!!!");
                Console.WriteLine("9. Kilépés mentés nélkül!!!");
                Console.Write("\nVálasztás: ");

                choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Összes termék:");
                        Adatkezelo.ListazTermekek(termekek);
                        break;

                    case "2":
                        Console.WriteLine("Új termék hozzáadása:");
                        Adatkezelo.addTermek(termekek);
                        break;

                    case "3":
                        Console.WriteLine("Termék törlése:");
                        Adatkezelo.deleteTermek(termekek);
                        break;

                    case "4":
                        Console.WriteLine("Összes rendelés:");
                        Adatkezelo.ListazRendelesek(rendelesek);
                        break;

                    case "5":
                        Console.WriteLine("Rendelések rögzítése:");
                        Adatkezelo.addRendeles(rendelesek);
                        break;

                    case "6":
                        Console.WriteLine("Rendelés törlése:");
                        Adatkezelo.deleteRendeles(rendelesek);
                        break;

                    case "7":
                        while (valasztas != "10")
                        {
                            Console.Clear();
                            Console.WriteLine("ELŐRE ELKÉSZÍTETT KIMUTATÁSOK");
                            Console.WriteLine(" 1. Listázza ki azokat a termékeket, amelyek ára meghaladja a 2000 Ft - ot!");
                            Console.WriteLine(" 2. Számolja meg, hány rendelés történt!");
                            Console.WriteLine(" 3. Írassa ki a rendelések részleteit a termék nevével együtt!");
                            Console.WriteLine(" 4. Csoportosítsa a termékeket kategóriánként, és számolja meg, hány termék van egy-egy kategóriában!");
                            Console.WriteLine(" 5. Számolja ki a termékek átlagárát kategóriánként!");
                            Console.WriteLine(" 6. Írassa ki azokat a vásárlókat, akik legalább kétszer rendeltek!");
                            Console.WriteLine(" 7. Listázza ki a februári rendeléseket(2024.február)!");
                            Console.WriteLine(" 8. Számolja ki a rendelések végösszegét(ár* mennyiség)!");
                            Console.WriteLine(" 9. Írassa ki azokat a rendeléseket, amelyeknél a mennyiség legalább 2!");
                            Console.WriteLine("10. Kilépés!");
                            Console.Write("\nVálasztás: ");

                            valasztas = Console.ReadLine();
                            Console.Clear();

                            switch (valasztas)
                            {
                                case "1": Lekerdezesek.Lekerdezes1(termekLista); Console.ReadKey(); break;

                                case "2": Lekerdezesek.Lekerdezes2(rendelesLista); Console.ReadKey(); break;
                                case "3": Lekerdezesek.Lekerdezes3(rendelesLista, termekLista); Console.ReadKey(); break;
                                case "4": Lekerdezesek.Lekerdezes4(termekLista); Console.ReadKey(); break;
                                case "5": Lekerdezesek.Lekerdezes5(termekLista); Console.ReadKey(); break;
                                case "6": Lekerdezesek.Lekerdezes6(rendelesLista); Console.ReadKey(); break;
                                case "7": Lekerdezesek.Lekerdezes7(rendelesLista); Console.ReadKey(); break;
                                case "8": Lekerdezesek.Lekerdezes8(rendelesLista, termekLista); Console.ReadKey(); break;
                                case "9": Lekerdezesek.Lekerdezes9(rendelesLista); Console.ReadKey(); break;
                                case "10":Console.Clear(); Console.WriteLine("Kilépés a lekérdezésekből..."); break;
                                default: Console.WriteLine("Érvénytelen választás."); break;

                            }
                        };
                        valasztas = " ";
                        break;
                    case "8":
                        Adatkezelo.MentTermekek(termekekCsv, termekek);
                        Adatkezelo.MentRendelesek(rendelesekCsv, rendelesek);

                        Console.Clear();
                        Console.WriteLine("Mentés ....."+"\n\n Köszönöm, hogy használta a programot!");
                        System.Threading.Thread.Sleep(2000);
                        break;

                    case "9":
                        Console.Clear();
                        Console.WriteLine("Kilépés mentés nélkül ....." + "\n\n Köszönöm, hogy használta a programot!");
                        System.Threading.Thread.Sleep(2000);
                        break;



                    default: Console.WriteLine("Érvénytelen választás."); break;
                }
            }


        }
    }
}
