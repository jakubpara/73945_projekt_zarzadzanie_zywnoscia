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

        protected Sposob_Przechowywania(string nazwa, IEnumerable<Jedzenie> lista_jedzenia)
       : this(nazwa)
        {
            _lista_jedzenia.AddRange(lista_jedzenia);
        }


        public void Dodaj_Jedzenie(Jedzenie jedzenie)
        {
            _lista_jedzenia.Add(jedzenie);

            Console.WriteLine("Dodano jedzenie do sposobu przechowywania");
        }

        public void UsunJedzenie(Jedzenie jedzenie)
        {
            _lista_jedzenia.Remove(jedzenie);
            Console.WriteLine("Usunięto jedzenie z sposobu przechowywania");
        }

        public void Wyswietl_Produkty()
        {
            Console.WriteLine("Lista jedzenia w sposobie przechowywania:");
            foreach (var jedzenie in _lista_jedzenia)
            {
                Console.WriteLine($"Nazwa: {jedzenie.Nazwa_Jedzenia}, Kategoria: {jedzenie.Kategoria_Jedzenia}");
            }
        }

        public abstract string Wyswietl_informacje_o_przechowywaniu();

        public abstract bool Czy_Mozna_Przechowac(Jedzenie jedzenie);
    }
}
