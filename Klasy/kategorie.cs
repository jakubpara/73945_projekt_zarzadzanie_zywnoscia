using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    class Kategorie_Jedzenia
    {
        private bool wlasna_kategoria;
        private string nazwa_kategorii;

        private string Kategoria;

        List<string> kategorie_jedzenia = new List<string>
        {
            "Mieso",
            "Ryby",
            "Jajka",
            "Nabial",
            "Tluszcze",
            "Napoje",
            "Owoce_i_Warzywa",
            "Produkty_zbozowe",
            "Cukry",
            "Inne"
        };

        public Kategorie_Jedzenia(List<string> kategoria)
        {
            this.kategorie_jedzenia = kategoria;
        }

        public Kategorie_Jedzenia( string nazwa_kategorii, bool wlasna_kategoria)
        { 
            this.nazwa_kategorii = nazwa_kategorii;
            this.wlasna_kategoria = wlasna_kategoria;
        }

        public Kategorie_Jedzenia(List<string> kategoria, string nazwa_kategorii, bool wlasna_kategoria)
        {
            this.kategorie_jedzenia = kategoria;
            this.nazwa_kategorii = nazwa_kategorii;
            this.wlasna_kategoria = wlasna_kategoria;


            //to nie wiem czy nie bedzie przeniesione do warstwy prezentacji, bo to raczej nie jest logika biznesowa, ale nie wiem jeszcze jak to zrobic, wiec zostawiam tu na razie
            if (this.Kategoria == kategorie_jedzenia[kategorie_jedzenia.Count - 1] && this.wlasna_kategoria == true)
            {
                this.Kategoria = nazwa_kategorii;
            }
        }

    }
}
