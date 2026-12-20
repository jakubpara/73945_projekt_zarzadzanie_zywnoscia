using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Dania_Repozytorium
    {
        public int Dodaj(Danie danie)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var transakcja = polaczenie.BeginTransaction();

            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = transakcja;
            komenda.CommandText = @"
                INSERT INTO Dania (Nazwa, Opis, Czas_Minuty) VALUES ($n, $o, $c);
                SELECT last_insert_rowid();";
            komenda.Parameters.AddWithValue("$n", danie.Nazwa);
            komenda.Parameters.AddWithValue("$o", danie.Opis);
            komenda.Parameters.AddWithValue("$c", danie.Czas_Minuty);

            int id = Convert.ToInt32(komenda.ExecuteScalar());   
            Zapisz_Skladniki(polaczenie, transakcja, id, danie.Skladniki);

            transakcja.Commit();
            return id;
        }

        private static void Zapisz_Skladniki(SqliteConnection polaczenie, SqliteTransaction transakcja,
                                           int danie_id, IEnumerable<Skladnik_Dania> skladniki)
        {
            foreach (var s in skladniki)
            {
                using var komenda = polaczenie.CreateCommand();
                komenda.Transaction = transakcja;
                komenda.CommandText = @"
                    INSERT INTO Skladniki_Dania (Danie_Id, Nazwa_Skladnika, Ilosc, Jednostka)
                    VALUES ($d, $n, $i, $j)";
                komenda.Parameters.AddWithValue("$d", danie_id);
                komenda.Parameters.AddWithValue("$n", s.Nazwa_Skladnika);
                komenda.Parameters.AddWithValue("$i", s.Ilosc);
                komenda.Parameters.AddWithValue("$j", s.Jednostka);
                komenda.ExecuteNonQuery();
            }
        }

        // READ: wszystkie dania razem ze składnikami (dwa zapytania zamiast N+1)
        public List<Danie> Pobierz_Wszystkie()
        {
            var dania = new Dictionary<int, Danie>();

            using var polaczenie = BazaDanych.Otworz_Polaczenie();

            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.CommandText = "SELECT Id, Nazwa, Opis, Czas_Minuty FROM Dania ORDER BY Nazwa";
                using var czytnik = komenda.ExecuteReader();
                while (czytnik.Read())
                {
                    int id = czytnik.GetInt32(0);
                    string opis = czytnik.IsDBNull(2) ? "" : czytnik.GetString(2);
                    dania[id] = new Danie(czytnik.GetString(1), opis, czytnik.GetInt32(3), id);
                }
            }

            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.CommandText = "SELECT Id, Danie_Id, Nazwa_Skladnika, Ilosc, Jednostka FROM Skladniki_Dania";
                using var czytnik = komenda.ExecuteReader();
                while (czytnik.Read())
                {
                    int danieId = czytnik.GetInt32(1);
                    if (dania.TryGetValue(danieId, out var danie))
                        danie.Dodaj_Skladnik(new Skladnik_Dania(
                            czytnik.GetString(2), czytnik.GetDouble(3), czytnik.GetString(4), czytnik.GetInt32(0)));
                }
            }

            return dania.Values.ToList();
        }

        // aktualizujesz danie i składniki sie auomatycznie usuwają, raczej ma sens 
        public void Aktualizuj(Danie danie)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var transakcja = polaczenie.BeginTransaction();

            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.Transaction = transakcja;
                komenda.CommandText = "UPDATE Dania SET Nazwa = $n, Opis = $o, Czas_Minuty = $c WHERE Id = $id";
                komenda.Parameters.AddWithValue("$n", danie.Nazwa);
                komenda.Parameters.AddWithValue("$o", danie.Opis);
                komenda.Parameters.AddWithValue("$c", danie.Czas_Minuty);
                komenda.Parameters.AddWithValue("$id", danie.Id);
                komenda.ExecuteNonQuery();
            }

            using (var komenda = polaczenie.CreateCommand())
            {
                komenda.Transaction = transakcja;
                komenda.CommandText = "DELETE FROM Skladniki_Dania WHERE Danie_Id = $id";
                komenda.Parameters.AddWithValue("$id", danie.Id);
                komenda.ExecuteNonQuery();
            }

            Zapisz_Skladniki(polaczenie, transakcja, danie.Id, danie.Skladniki);
            transakcja.Commit();
        }

       //tu powinny od razu zniknac wszystkie skladniki bo w bazie danych jest delete cascade
        public void Usun(int id)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var komenda = polaczenie.CreateCommand();
            komenda.CommandText = "DELETE FROM Dania WHERE Id = $id";
            komenda.Parameters.AddWithValue("$id", id);
            komenda.ExecuteNonQuery();
        }

      
    }
}
