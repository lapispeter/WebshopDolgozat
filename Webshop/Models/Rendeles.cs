using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Webshop.Models
{
    public class Rendeles
    {
        public int Id { get; set; }
        public int TermekId { get; set; }
        public string Vasarlo { get; set; }
        public DateTime Datum { get; set; } = DateTime.Now;
        public int Mennyiseg { get; set; } = 0;

        public Rendeles(int id, int termekId, string vasarlo, DateTime datum, int mennyiseg)
        {
            Id = id;
            TermekId = termekId;
            Vasarlo = vasarlo;
            Datum = datum;
            Mennyiseg = mennyiseg;
           
        }
        public Rendeles()
        {
        }
        public override string ToString()
        {
            return $"{Id},{TermekId},{Vasarlo},{Datum.ToString("yyyy-MM-dd")},{Mennyiseg}";
        }
    }
}
