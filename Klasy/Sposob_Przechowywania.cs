using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal abstract class Sposob_Przechowywania
    {
        private readonly ObservableCollection<Jedzenie> lista_jedzenia = new();

        public int Id { get; internal set; }   // numer z bazy, ustawia go w repozytorium potem w bazie
        public string Nazwa_Sposobu_Przechowywania { get; }
        public ReadOnlyObservableCollection<Jedzenie> Lista_Jedzenia { get; }

        protected Sposob_Przechowywania(string nazwa)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa nie może być pusta.");

            Nazwa_Sposobu_Przechowywania = nazwa.Trim();
            Lista_Jedzenia = new ReadOnlyObservableCollection<Jedzenie>(lista_jedzenia);
        }

        public void Dodaj_Jedzenie(Jedzenie jedzenie)
        {
            ArgumentNullException.ThrowIfNull(jedzenie);
            lista_jedzenia.Add(jedzenie);
        }

        public bool Usun_Jedzenie(Jedzenie jedzenie) => lista_jedzenia.Remove(jedzenie);

        // kazda klasa potomna to musi ogarnąć
        public abstract bool Czy_Mozna_Przechowac(Jedzenie jedzenie);
        public abstract string Pobierz_Informacje_O_Przechowywaniu();

        //  kategorie wlasne zostawiamy
        protected static bool Kategoria_Pasuje(Jedzenie jedzenie, params string[] pasujace) =>
            jedzenie.Kategoria.Wlasna ||
            pasujace.Any(kategoria => string.Equals(jedzenie.Kategoria.Nazwa, kategoria, StringComparison.OrdinalIgnoreCase));

        public override string ToString() => Nazwa_Sposobu_Przechowywania;
    }
}
