using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniLibreria
{
    internal class Libreria
    {
        public string Nome { get; set; }
        List<Libro> libri = new List<Libro>();

        public Libreria(string nome, Libro libro)
        {
            Nome = nome;
            libri.Add(libro);
        }

        public void AggiungiLibro(Libro libro)
        {
            libri.Add(libro);
        }

        public void RimuoviLibro(Libro libro)
        {
            libri.Remove(libro);
        }

        public List<Libro> ElencoLibri()
        {
            return libri;
        }


    }
}
