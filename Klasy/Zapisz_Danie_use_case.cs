using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Zapisz_Danie_use_case
    {
        private readonly Dania_Repozytorium repozytorium;

        public Zapisz_Danie_use_case(Dania_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
        }

        // Id == 0 to nowe danie, Id > 0 to edycja istniejącego
        public void Wykonaj(Danie danie)
        {
            if (danie.Skladniki.Count == 0)
                throw new InvalidOperationException("Danie musi mieć co najmniej jeden składnik.");

            if (danie.Id == 0)
                repozytorium.Dodaj(danie);
            else
                repozytorium.Aktualizuj(danie);
        }
    }
}
