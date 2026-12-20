using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Zaproponuj_Danie_use_case
    {
        public List<Danie> Wykonaj(IEnumerable<Danie> dania, IEnumerable<Jedzenie> mamy) =>
            dania.Where(d => d.Czy_Mozna_Ugotowac(mamy))
                 .OrderBy(d => d.Czas_Minuty)
                 .ToList();
    }
}
