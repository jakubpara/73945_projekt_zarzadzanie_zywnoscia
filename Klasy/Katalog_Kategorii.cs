using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Katalog_Kategorii
    {
        private readonly ObservableCollection<Kategoria_Jedzenia> kategorie = new();

        public ReadOnlyObservableCollection<Kategoria_Jedzenia> Kategorie { get; } // to ma referencje do odczytu 

        public Katalog_Kategorii() 
        {
            Kategorie = new ReadOnlyObservableCollection<Kategoria_Jedzenia>(kategorie);

            kategorie.Add(new Kategoria_Jedzenia("Mięso", 2));
            kategorie.Add(new Kategoria_Jedzenia("Ryby", 5));
            kategorie.Add(new Kategoria_Jedzenia("Jajka", 5));
            kategorie.Add(new Kategoria_Jedzenia("Nabiał", 3));
            kategorie.Add(new Kategoria_Jedzenia("Tłuszcze", 30));
            kategorie.Add(new Kategoria_Jedzenia("Napoje", 60));
            kategorie.Add(new Kategoria_Jedzenia("Owoce i warzywa", 7));
            kategorie.Add(new Kategoria_Jedzenia("Produkty zbożowe", 20));
            kategorie.Add(new Kategoria_Jedzenia("Cukry", 120));
            kategorie.Add(new Kategoria_Jedzenia("Inne", 14));
        }

        public Kategoria_Jedzenia? Znajdz(string nazwa)
        {
            foreach (var kategoria in kategorie)
            {
                if (kategoria.Nazwa == nazwa)
                {
                    return kategoria;
                }
            }
            return null;
        }

        public Kategoria_Jedzenia Dodaj_Wlasna(string nazwa, int dni_ostrzezenia)
        {
            if (Znajdz(nazwa) != null)
                throw new InvalidOperationException("Taka kategoria już istnieje.");

            var nowa = new Kategoria_Jedzenia(nazwa, dni_ostrzezenia, wlasna: true);
            kategorie.Add(nowa);
            return nowa;
        }

        public bool Usun_Wlasna(Kategoria_Jedzenia kategoria)
        {
            if (!kategoria.Wlasna) return false;
             kategorie.Remove(kategoria);
            return true;
        }
    }
}
