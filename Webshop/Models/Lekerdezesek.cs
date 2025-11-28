using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webshop.Models;

namespace Webshop.Models
{
    internal class Lekerdezesek
    {

        public static void Lekerdezes1(List<Termek> termekLista)
        {
            var eredmeny = termekLista.Where(t => t.Ar > 2000).ToList();
            Console.WriteLine("2000 Ft feletti termékek:");
            foreach (var termek in eredmeny)
            {
                Console.WriteLine($"ID: {termek.Id} | Név: {termek.TermekNev} | Ár: {termek.Ar} Ft | Kategória: {termek.Kategoria}");
            }
        }
        public static void Lekerdezes2(List<Rendeles> rendelesLista)
        {
            int rendelesSzam = rendelesLista.Count();
            Console.WriteLine($"Összes rendelés száma: {rendelesSzam}");
        }

        public static void Lekerdezes3(List<Rendeles> rendelesLista, List<Termek> termekLista)
        {
            var eredmeny = from r in rendelesLista
                           join t in termekLista on r.TermekId equals t.Id
                           select new
                           {
                               RendelésId = r.Id,
                               Vásárló = r.Vasarlo,
                               TermékNév = t.TermekNev,
                               Dátum = r.Datum,
                               Mennyiség = r.Mennyiseg
                           };
            Console.WriteLine("Rendelések részletei termék névvel:");
            foreach (var item in eredmeny)
            {
                Console.WriteLine($"Rendelés ID: {item.RendelésId} | Vásárló: {item.Vásárló} | Termék Név: {item.TermékNév} | Dátum: {item.Dátum.ToString("yyyy-MM-dd")} | Mennyiség: {item.Mennyiség}");
            }
        }

        public static void Lekerdezes4(List<Termek> termekLista)
        {
            var eredmeny = termekLista
                .GroupBy(t => t.Kategoria)
                .Select(g => new
                {
                    Kategoria = g.Key,
                    TermekSzam = g.Count()
                });
            Console.WriteLine("Termékek kategóriánként:");
            foreach (var item in eredmeny)
            {
                Console.WriteLine($"Kategória: {item.Kategoria} | Termékek száma: {item.TermekSzam}");
            }
        }

        public static void Lekerdezes5(List<Termek> termekLista)
        {
            var eredmeny = termekLista
                .GroupBy(t => t.Kategoria)
                .Select(g => new
                {
                    Kategoria = g.Key,
                    AtlagAr = g.Average(t => t.Ar)
                });
            Console.WriteLine("Termékek átlagára kategóriánként:");
            foreach (var item in eredmeny)
            {
                Console.WriteLine($"Kategória: {item.Kategoria} | Átlag Ár: {item.AtlagAr:F2} Ft");
            }
        }

        public static void Lekerdezes6(List<Rendeles> rendelesLista)
        {
            var eredmeny = rendelesLista
                .GroupBy(r => r.Vasarlo)
                .Where(g => g.Count() >= 2)
                .Select(g => g.Key);
            Console.WriteLine("Vásárlók, akik legalább kétszer rendeltek:");
            foreach (var vasarlo in eredmeny)
            {
                Console.WriteLine(vasarlo);
            }
        }

        public static void Lekerdezes7(List<Rendeles> rendelesLista)
        {
            var eredmeny = rendelesLista
                .Where(r => r.Datum.Year == 2024 && r.Datum.Month == 2)
                .ToList();
            Console.WriteLine("2024 februári rendelések:");
            foreach (var rendeles in eredmeny)
            {
                Console.WriteLine($"Rendelés ID: {rendeles.Id} | Vásárló: {rendeles.Vasarlo} | Termék ID: {rendeles.TermekId} | Dátum: {rendeles.Datum.ToString("yyyy-MM-dd")} | Mennyiség: {rendeles.Mennyiseg}");
            }
        }

        public static void Lekerdezes8(List<Rendeles> rendelesLista, List<Termek> termekLista)
        {
            var eredmeny = from r in rendelesLista
                           join t in termekLista on r.TermekId equals t.Id
                           select r.Mennyiseg * t.Ar;
            int vegosszeg = eredmeny.Sum();
            Console.WriteLine($"A rendelések végösszege: {vegosszeg} Ft");
        }
        public static void Lekerdezes9(List<Rendeles> rendelesLista)
        {
            var eredmeny = rendelesLista
                .Where(r => r.Mennyiseg >= 2)
                .ToList();
            Console.WriteLine("A rendelések, amelyeknél a mennyiség legalább 2");
            foreach (var rendeles in eredmeny)
            {
                Console.WriteLine($"Rendelés ID: {rendeles.Id} | Vásárló: {rendeles.Vasarlo} | Termék ID: {rendeles.TermekId} | Dátum: {rendeles.Datum.ToString("yyyy-MM-dd")} | Mennyiség: {rendeles.Mennyiseg}");
            }



        }
    }
}
