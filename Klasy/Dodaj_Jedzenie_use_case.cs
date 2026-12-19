using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Dodaj_Jedzenie_use_case
    {
        private readonly Jedzenie_Repozytorium repozytorium;

        public Dodaj_Jedzenie_use_case(Jedzenie_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
        }

        // to ma zwrócić false jesli jest ostrzezenie i uzytkownik nie zatwierdził
        public bool Wykonaj(Jedzenie jedzenie, Sposob_Przechowywania miejsce, bool mimo_ostrzezenia = false)
        {
            if (!mimo_ostrzezenia && !miejsce.Czy_Mozna_Przechowac(jedzenie))
                return false;

            repozytorium.Dodaj(jedzenie, miejsce.Id);
            miejsce.Dodaj_Jedzenie(jedzenie);
            return true;
        }
    }

    internal class Pokaz_Konczace_Sie_Przypadek_Uzycia
    {
        // działa na tym, co już jest w pamięci, więc baza niby nie jest potrzebna
        public List<Jedzenie> Wykonaj(IEnumerable<Sposob_Przechowywania> miejsca) =>
            miejsca.SelectMany(m => m.Lista_Jedzenia)
                   .Where(j => j.Czy_Przeterminowane() || j.Czy_Konczy_Sie())
                   .OrderBy(j => j.Dni_Do_Przeterminowania())
                   .ToList();
    }
}
