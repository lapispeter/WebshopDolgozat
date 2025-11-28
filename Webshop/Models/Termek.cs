using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Webshop.Models
{
    public class Termek
    {
        public int Id { get; set; }
        public string TermekNev { get; set; }
        public int Ar { get; set; } = 0;
        public string Kategoria { get; set; } = "";

        public Termek(int id, string termekNev, int ar, string kategoria)
        {
            Id = id;
            TermekNev = termekNev;
            Ar = ar;
            Kategoria = kategoria;
        }

        public Termek()
        {
        }

        public override string ToString()
        {
            return $"{Id},{TermekNev},{Ar},{Kategoria}";
        }


    }
}
