using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Kategorie_Repozytorium
    {
        public List<Kategoria_Jedzenia> Pobierz_Wszystkie()
        {
            var wynik = new List<Kategoria_Jedzenia>();

            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = "SELECT Id, Nazwa, Dni_Ostrzezenia, Wlasna FROM Kategorie ORDER BY Wlasna, Id";
            using var czytnik = komenda.ExecuteReader();

            while (czytnik.Read())
            {
                int? dni = czytnik.IsDBNull(2) ? null : czytnik.GetInt32(2);
                wynik.Add(new Kategoria_Jedzenia(
                    czytnik.GetString(1), dni, czytnik.GetInt32(3) == 1, czytnik.GetInt32(0)));
            }
            return wynik;
        }

        public Kategoria_Jedzenia Dodaj_Wlasna(string nazwa)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = @"
                INSERT INTO Kategorie (Nazwa, Dni_Ostrzezenia, Wlasna) VALUES ($n, NULL, 1);
                SELECT last_insert_rowid();";
            komenda.Parameters.AddWithValue("$n", nazwa.Trim());

            int id = Convert.ToInt32(komenda.ExecuteScalar());
            return new Kategoria_Jedzenia(nazwa, null, wlasna: true, id: id);//tu zwraca kategorie
        }

        
        public void Usun_Wlasna(int id)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var transakcja = polaczenie.BeginTransaction();

            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.Transaction = transakcja;
                komenda.CommandText = @"
                    UPDATE Jedzenie
                    SET Kategoria_Id = (SELECT Id FROM Kategorie WHERE Nazwa = 'Inne')
                    WHERE Kategoria_Id = $id";
                komenda.Parameters.AddWithValue("$id", id);
                komenda.ExecuteNonQuery(); // tą kategorie którą chcemy usunąć to trzeba jedzenie przenieść do kategorii inne
            }

            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.Transaction = transakcja;
                komenda.CommandText = "DELETE FROM Kategorie WHERE Id = $id AND Wlasna = 1";
                komenda.Parameters.AddWithValue("$id", id);
                komenda.ExecuteNonQuery();
            }

            transakcja.Commit();
        }
    }
}
