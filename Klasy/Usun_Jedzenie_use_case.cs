using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Usun_Jedzenie_use_case
    {
        private readonly Jedzenie_Repozytorium repozytorium;

        public Usun_Jedzenie_use_case(Jedzenie_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
        }

        public void Wykonaj(Jedzenie jedzenie, Sposob_Przechowywania miejsce)
        {
            repozytorium.Usun(jedzenie.Id);        // najpierw baza
            miejsce.Usun_Jedzenie(jedzenie);       // potem pamięć
        }
    }
}
