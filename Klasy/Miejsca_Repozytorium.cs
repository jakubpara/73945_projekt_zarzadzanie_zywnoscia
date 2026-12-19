using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Miejsca_Repozytorium
    {
        private readonly Jedzenie_Repozytorium jedzenie_repozytorium;

        public Miejsca_Repozytorium(Jedzenie_Repozytorium jedzenie_repozytorium)
        {
            this.jedzenie_repozytorium = jedzenie_repozytorium;
        }

        // zwraca 4 miejsca, każde z własną listą jedzenia
        public List<Sposob_Przechowywania> Wczytaj_Miejsca(Katalog_Kategorii katalog)
        {
            var miejsca = new Dictionary<int, Sposob_Przechowywania>();

            using (var polaczenie = BazaDanych.Otworz_Polaczenie())
            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.CommandText = "SELECT Id, Typ FROM Miejsca ORDER BY Id";
                using var czytnik = komenda.ExecuteReader();
                while (czytnik.Read())
                {
                    var miejsce = Utworz(czytnik.GetString(1));
                    miejsce.Id = czytnik.GetInt32(0);
                    miejsca[miejsce.Id] = miejsce;
                }
            }

            foreach (var (jedzenie, miejsce_id) in jedzenie_repozytorium.Pobierz_Wszystkie(katalog))
            {
                if (miejsca.TryGetValue(miejsce_id, out var miejsce))
                    miejsce.Dodaj_Jedzenie(jedzenie);
            }//tutaj jest rozwiązany problem z kluczem obcym w jedzenie a lista zwraca sie jakoi element miejsca

            return miejsca.Values.ToList();
        }

        // fabryka: tekst z bazy -> właściwa klasa potomna (polimorfizm w akcji)
        private static Sposob_Przechowywania Utworz(string typ) => typ switch
        {
            "Lodowka" => new Lodowka(),
            "Zamrazarka" => new Zamrazarka(),
            "Spizarka" => new Spizarka(),
            "Piwnica" => new Piwnica(),
            _ => throw new ArgumentException($"Nieznany typ miejsca: {typ}")
        };
    }
}
