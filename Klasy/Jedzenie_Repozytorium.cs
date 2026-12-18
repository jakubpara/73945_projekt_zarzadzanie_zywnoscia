using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Jedzenie_Repozytorium
    {
        public int Dodaj(Jedzenie jedzenie)
        {
            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var transakcja = polaczenie.BeginTransaction();

            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = transakcja;
            komenda.CommandText = @"
                INSERT INTO  Jedzenie (Nazwa, Kategoria_Id, Miejsce_Id, Ilosc, Jednostka, Data_Waznosci)
    VALUES ($n, $k, $m, $i, $j, $d);";
            komenda.Parameters.AddWithValue("$n", jedzenie.Nazwa_Jedzenia);
            komenda.Parameters.AddWithValue("$k", jedzenie.Kategoria);
            komenda.Parameters.AddWithValue("$m", jedzenie.Miejsce);
            komenda.Parameters.AddWithValue("i", jedzenie.Ilosc);
            komenda.Parameters.AddWithValue("$j", jedzenie.Jednostka);
            komenda.Parameters.AddWithValue("d", jedzenie.Data_Przydatnosci);

            int id = Convert.ToInt32(komenda.ExecuteScalar());   // numer, który baza nadała daniu

            transakcja.Commit();
            return id;
        }

        //to całe trzeba było zrobić żeby móc zrobić metode czy można przechować żeby móc miec jedzenie.kategoria.nazwa
        //niby mozna to zrobić po kategorii ale parametr jedzenie niech zostanie

        public static List<Jedzenie> Pobierz_Jedzenie()
        {
            var lista = new List<Jedzenie>();

            using var polaczenie = BazaDanych.Otworz_Polaczenie();
            using var transakcja = polaczenie.BeginTransaction();
            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = transakcja;
            komenda.CommandText = @"
        SELECT 
            j.Id, j.Nazwa, j.Ilosc, j.Jednostka, j.Data_Waznosci,
            k.Id AS Kategoria_Id, k.Nazwa AS Kategoria_Nazwa, k.Wlasna,
            m.Id AS Miejsce_Id, m.Nazwa AS Miejsce_Nazwa, m.Typ
        FROM Jedzenie j
        INNER JOIN Kategorie k ON j.Kategoria_Id = k.Id
        INNER JOIN Miejsca   m ON j.Miejsce_Id   = m.Id;";

            using var reader = komenda.ExecuteReader();
            while (reader.Read())
            {
                var jedzenie = new Jedzenie
                {
                    Id = reader.GetInt32(0),
                    Nazwa_Jedzenia = reader.GetString(1),
                    Ilosc = reader.GetDouble(2),
                    Jednostka = reader.GetString(3),
                    Data_Waznosci = reader.GetString(4),
                    Kategoria = new Kategoria_Jedzenia
                    {
                        Id = reader.GetInt32(5),
                        Nazwa = reader.GetString(6),
                        Wlasna = reader.GetInt32(7) != 0
                    },
                    Miejsce = new Miejsce
                    {
                        Id = reader.GetInt32(8),
                        Nazwa = reader.GetString(9),
                        Typ = reader.GetString(10)
                    }
                };
                lista.Add(jedzenie);
            }
            return lista;
        }

    }
}
