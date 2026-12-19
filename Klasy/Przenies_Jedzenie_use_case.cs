using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Przenies_Jedzenie_use_case
    {
        private readonly Jedzenie_Repozytorium repozytorium;

        public Przenies_Jedzenie_use_case(Jedzenie_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
        }

        public void Wykonaj(Jedzenie jedzenie, Sposob_Przechowywania zrodlo, Sposob_Przechowywania cel)
        {
            if (zrodlo == cel) return;

            repozytorium.Przenies(jedzenie.Id, cel.Id);   // w bazie zmienia sie id przy jedzeniu
            zrodlo.Usun_Jedzenie(jedzenie);               // 2. w pamieci z miejscem sie usuwa z jednej
            cel.Dodaj_Jedzenie(jedzenie);                 // 3. w pamieci sie wklada do drugiej
        }
    }
}
