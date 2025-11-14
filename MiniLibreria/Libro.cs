using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniLibreria
{
    internal class Libro
    {
        public string Titolo { get; set; }
        public string Autor { get; set; }
        public int Pagine { get; set; }

        public Libro(string titolo, string autor, int pagine)
        {
            Titolo = titolo;
            Autor = autor;
            Pagine = pagine;
        }
        public override string ToString()
        {
            return $"{Titolo} di {Autor}, {Pagine} pagine";
        }
    }
}
