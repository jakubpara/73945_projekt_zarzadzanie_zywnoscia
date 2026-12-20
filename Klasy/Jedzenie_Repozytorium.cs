using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Jedzenie_Repozytorium
    {
        private const string Format_Daty = "yyyy-MM-dd";

        // CREATE: zwraca nowy Id i od razu ustawia go w obiekcie
        public int Dodaj(Jedzenie jedzenie, int miejsce_id)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = @"
                INSERT INTO Jedzenie
                    (Nazwa, Kategoria_Id, Miejsce_Id, Ilosc, Jednostka, Data_Waznosci, Dni_Ostrzezenia, Data_Dodania)
                VALUES ($n, $k, $m, $i, $j, $d, $o, $dd);
                SELECT last_insert_rowid();";
            komenda.Parameters.AddWithValue("$n", jedzenie.Nazwa_Jedzenia);
            komenda.Parameters.AddWithValue("$k", jedzenie.Kategoria.Id);
            komenda.Parameters.AddWithValue("$m", miejsce_id);
            komenda.Parameters.AddWithValue("$i", jedzenie.Ilosc);
            komenda.Parameters.AddWithValue("$j", jedzenie.Jednostka);
            komenda.Parameters.AddWithValue("$d", jedzenie.Data_Przydatnosci.ToString(Format_Daty, CultureInfo.InvariantCulture));
            komenda.Parameters.AddWithValue("$o", (object?)jedzenie.Wlasne_Dni_Ostrzezenia ?? DBNull.Value);
            komenda.Parameters.AddWithValue("$dd", jedzenie.Data_Dodania.ToString(Format_Daty, CultureInfo.InvariantCulture));

            int id = Convert.ToInt32(komenda.ExecuteScalar());
            jedzenie.Ustaw_Id(id);
            return id;
        }

        // pobieranie jedzenie z tym gdzie lezy
        public List<(Jedzenie jedzenie, int miejsce_id)> Pobierz_Wszystkie(Katalog_Kategorii katalog)
        {
            var wynik = new List<(Jedzenie, int)>();

            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = @"
                SELECT Id, Nazwa, Ilosc, Jednostka, Data_Waznosci,
                       Dni_Ostrzezenia, Data_Dodania, Kategoria_Id, Miejsce_Id
                FROM Jedzenie
                ORDER BY Data_Waznosci";
            using var czytnik = komenda.ExecuteReader();

            while (czytnik.Read())
            {
                int kategoria_id = czytnik.GetInt32(7);
                var kategoria = katalog.Znajdz_Po_Id(kategoria_id)
                    ?? throw new InvalidOperationException($"Brak kategorii o Id {kategoria_id}.");

                int? dni = czytnik.IsDBNull(5) ? null : czytnik.GetInt32(5);

                var jedzenie = new Jedzenie(
                    nazwa_jedzenia: czytnik.GetString(1),
                    ilosc: czytnik.GetDouble(2),
                    jednostka: czytnik.GetString(3),
                    data_przydatnosci: DateTime.ParseExact(czytnik.GetString(4), Format_Daty, CultureInfo.InvariantCulture),
                    kategoria: kategoria,
                    wlasne_dni_ostrzezenia: dni,
                    data_dodania: DateTime.ParseExact(czytnik.GetString(6), Format_Daty, CultureInfo.InvariantCulture),
                    id: czytnik.GetInt32(0));

                wynik.Add((jedzenie, czytnik.GetInt32(8)));
            }
            return wynik;
        }//to zwraca pary jedzenie i miejsce bo jedzenie nie wie gdzie leży tylko jakby to wie miejsce

        //tutaj update zwykły
        public void Aktualizuj(Jedzenie jedzenie)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = @"
                UPDATE Jedzenie
                SET Nazwa = $n, Kategoria_Id = $k, Ilosc = $i, Jednostka = $j,
                    Data_Waznosci = $d, Dni_Ostrzezenia = $o
                WHERE Id = $id";
            komenda.Parameters.AddWithValue("$n", jedzenie.Nazwa_Jedzenia);
            komenda.Parameters.AddWithValue("$k", jedzenie.Kategoria.Id);
            komenda.Parameters.AddWithValue("$i", jedzenie.Ilosc);
            komenda.Parameters.AddWithValue("$j", jedzenie.Jednostka);
            komenda.Parameters.AddWithValue("$d", jedzenie.Data_Przydatnosci.ToString(Format_Daty, CultureInfo.InvariantCulture));
            komenda.Parameters.AddWithValue("$o", (object?)jedzenie.Wlasne_Dni_Ostrzezenia ?? DBNull.Value);
            komenda.Parameters.AddWithValue("$id", jedzenie.Id);
            komenda.ExecuteNonQuery();
        }

        public void Przenies(int jedzenie_id, int nowe_miejsce_id)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = "UPDATE Jedzenie SET Miejsce_Id = $m WHERE Id = $id";
            komenda.Parameters.AddWithValue("$m", nowe_miejsce_id);
            komenda.Parameters.AddWithValue("$id", jedzenie_id);
            komenda.ExecuteNonQuery();
        }

        // usuwanie z bazy jedzenia
        public void Usun(int id)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = "DELETE FROM Jedzenie WHERE Id = $id";
            komenda.Parameters.AddWithValue("$id", id);
            komenda.ExecuteNonQuery();
        }

    }
}
