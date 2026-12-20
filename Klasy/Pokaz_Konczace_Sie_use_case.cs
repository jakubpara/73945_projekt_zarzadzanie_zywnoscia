using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Pokaz_Konczace_Sie_use_case
    {
        // działa na tym, co już jest w pamięci, więc baza niby nie jest potrzebna
        public List<Jedzenie> Wykonaj(IEnumerable<Sposob_Przechowywania> miejsca) =>
            miejsca.SelectMany(m => m.Lista_Jedzenia)
                   .Where(j => j.Czy_Przeterminowane() || j.Czy_Konczy_Sie())
                   .OrderBy(j => j.Dni_Do_Przeterminowania())
                   .ToList();
    }
}
