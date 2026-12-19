using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Katalog_Kategorii
    {
        private readonly Kategorie_Repozytorium repozytorium;
        private readonly ObservableCollection<Kategoria_Jedzenia> kategorie = new();

        public ReadOnlyObservableCollection<Kategoria_Jedzenia> Kategorie { get; }

        public Katalog_Kategorii(Kategorie_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
            Kategorie = new ReadOnlyObservableCollection<Kategoria_Jedzenia>(kategorie);

            foreach (var k in repozytorium.Pobierz_Wszystkie())
                kategorie.Add(k);
        }

        public Kategoria_Jedzenia? Znajdz(string nazwa) =>
            kategorie.FirstOrDefault(k => string.Equals(k.Nazwa, nazwa.Trim(), StringComparison.OrdinalIgnoreCase));

        public Kategoria_Jedzenia? Znajdz_Po_Id(int id) => kategorie.FirstOrDefault(k => k.Id == id);

        public Kategoria_Jedzenia Dodaj_Wlasna(string nazwa)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa kategorii nie może być pusta.");
            if (Znajdz(nazwa) is not null)
                throw new InvalidOperationException("Taka kategoria już istnieje.");

            var nowa = repozytorium.Dodaj_Wlasna(nazwa);   // zapis w bazie, wraca obiekt z Id
            kategorie.Add(nowa);
            return nowa;
        }

        public bool Usun_Wlasna(Kategoria_Jedzenia kategoria)
        {
            if (!kategoria.Wlasna) return false;
            repozytorium.Usun_Wlasna(kategoria.Id);
            return kategorie.Remove(kategoria);// po tym miejsce w oamieci jedzenie dalej wskazuje na usunieta kategorie to pasuje zrobić wczytaj
        }
    }
}
