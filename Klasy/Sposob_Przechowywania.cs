using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal abstract class Sposob_Przechowywania
    {

        public string Nazwa_Sposobu_Przechowywania { get; }

        private List<Jedzenie> _lista_jedzenia = new List<Jedzenie>();

        protected Sposob_Przechowywania(string nazwa)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa nie może być pusta.");
            Nazwa_Sposobu_Przechowywania = nazwa;
        }


        public abstract string Wyswietl_informacje_o_przechowywaniu();

        public abstract bool Czy_Mozna_Przechowac(Jedzenie jedzenie);
    }
}
