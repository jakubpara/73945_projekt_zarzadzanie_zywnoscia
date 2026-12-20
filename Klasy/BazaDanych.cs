using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Documents;
using System.Windows.Input;
using System.Xml;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class BazaDanych
    {
        //ExecuteNonQuery() - do wstawiania, usuwania i aktualizowania danych ExecuteReader() - do pobierania danych, ExecuteScalar() - do pobierania pojedynczej wartości


        // sciezka pliku sie tworzy automatycznie wiec na razie niech będzie private readonly
        //nie używam tego Data Source=:memory: zeby mi to zostało w pamięci po zamknięciu  

        private static readonly string sciezka_pliku =
            Path.Combine(AppContext.BaseDirectory, "BazaDanych.db");

        public static SqliteConnection Otworz_Polaczenie()
        {
            SqliteConnection polaczenie = new SqliteConnection($"Data Source={sciezka_pliku}");
            polaczenie.Open();

            //using var zastępuje mi zamykanie, aby nie pisać Close() i Dispose()
            using var pragma = polaczenie.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON;"; // jakby pilnowanie kluczy obcych 
            pragma.ExecuteNonQuery();

            return polaczenie;
        }

        //!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!trzeba zrobic cos zeby sprawdzać czy tabela w bazie jest pusta
        private static bool Tabela_Pusta(SqliteConnection polaczenie, SqliteTransaction transakcja, string tabela)
        {
            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = transakcja;
            komenda.CommandText = $"SELECT COUNT(*) FROM {tabela}";
            return Convert.ToInt32(komenda.ExecuteScalar()) == 0;
        }


        //w jednym miejscu tworzenie wszystkich tabel
        public static void Zamknij_Polaczenie(SqliteConnection polaczenie)
        {
            polaczenie.Close();
            polaczenie.Dispose();
        }

        public static void InitializeDatabase()
        {
            using var polaczenie = Otworz_Polaczenie();
            using var tranzakcja = polaczenie.BeginTransaction();


            
            Stworz_Tabele(polaczenie, tranzakcja);


            bool nowa_baza = Tabela_Pusta(polaczenie, tranzakcja, "Kategorie");   // sprawdzamy PRZED wstawieniem kategorii

            Wstaw_Domyslne_Kategorie(polaczenie, tranzakcja);
            Wstaw_Miejsca(polaczenie, tranzakcja);

            if (nowa_baza)
            {
                Wstaw_Przykladowe_Jedzenie(polaczenie, tranzakcja);
                Wstaw_Przykladowe_Dania(polaczenie, tranzakcja);
            }

            tranzakcja.Commit();
        }

        public static void Stworz_Tabele(SqliteConnection polaczenie, SqliteTransaction tranzakcja)
        {
            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = tranzakcja;
            komenda.CommandText = @" CREATE TABLE IF NOT EXISTS Miejsca(
                    Id    INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nazwa TEXT NOT NULL UNIQUE,
                    Typ   TEXT NOT NULL
                );";
            komenda.ExecuteNonQuery();


            komenda.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Kategorie (
                     Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nazwa           TEXT NOT NULL UNIQUE COLLATE NOCASE,
                    Dni_Ostrzezenia INTEGER,
                    Wlasna          INTEGER NOT NULL DEFAULT 0
                );";
            komenda.ExecuteNonQuery();

            komenda.CommandText = @"
    CREATE TABLE IF NOT EXISTS Jedzenie (
        Id            INTEGER PRIMARY KEY AUTOINCREMENT,
        Nazwa         TEXT NOT NULL COLLATE NOCASE,
        Kategoria_Id  INTEGER NOT NULL,
        Miejsce_Id    INTEGER NOT NULL,
        Ilosc         REAL NOT NULL,
        Jednostka     TEXT NOT NULL,
        Data_Waznosci TEXT NOT NULL,
        Dni_Ostrzezenia INTEGER,
        Data_Dodania    TEXT NOT NULL DEFAULT (date('now')),
        FOREIGN KEY (Kategoria_Id) REFERENCES Kategorie(Id),
        FOREIGN KEY (Miejsce_Id)   REFERENCES Miejsca(Id)
    );";
            komenda.ExecuteNonQuery();

            komenda.CommandText = @"
    CREATE TABLE IF NOT EXISTS Dania (
        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
        Nazwa       TEXT NOT NULL UNIQUE,
        Opis        TEXT,
        Czas_Minuty INTEGER NOT NULL
    );";
            komenda.ExecuteNonQuery();

            // tu co prawda jesr relacja jeden do wielu i jeden produkt może być w jednym daniu ale bedzie trzeba to sie doda kolejny
            // wiersz a żeby zmniejszyc ilość w jednym wierszu to sie zrobi tak żeby sie zmniejszała we wszystkich i nie będzie problemu
            //jak użytkownik wpisze z literówka to se będzie miał problem
            komenda.CommandText = @"CREATE TABLE IF NOT EXISTS Skladniki_Dania(
        Id              INTEGER PRIMARY KEY AUTOINCREMENT,
        Danie_Id        INTEGER NOT NULL,
        Nazwa_Skladnika TEXT NOT NULL COLLATE NOCASE,
        Ilosc           REAL NOT NULL,
        Jednostka       TEXT NOT NULL,
        FOREIGN KEY(Danie_Id) REFERENCES Dania(Id) ON DELETE CASCADE
    ); ";
            komenda.ExecuteNonQuery();
        }


        // Tu sie konczą polecenia tworzenia tabel i lecą przykładowe dane

        public static void Wstaw_Domyslne_Kategorie(SqliteConnection polaczenie, SqliteTransaction transakcja)
        {
            (string nazwa, int dni)[] kategorie =
            {
        ("Mięso", 2), ("Ryby", 5), ("Jajka", 5), ("Nabiał", 3), ("Tłuszcze", 30),
        ("Napoje", 60), ("Owoce i warzywa", 7), ("Produkty zbożowe", 20), ("Cukry", 120), ("Inne", 14)
    };

            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = transakcja;

            foreach (var (nazwa, dni) in kategorie)
            {
                komenda.Parameters.Clear();
                komenda.CommandText = "INSERT OR IGNORE INTO Kategorie (Nazwa, Dni_Ostrzezenia, Wlasna) VALUES ($n, $d, 0)";
                komenda.Parameters.AddWithValue("$n", nazwa);
                komenda.Parameters.AddWithValue("$d", dni);
                komenda.ExecuteNonQuery();
            }
        }


        public static void Wstaw_Miejsca(SqliteConnection polaczenie, SqliteTransaction tranzakcja)
        {
            (string nazwa, string typ)[] miejsca =
            {
                ("Lodówka", "Lodowka"),
                ("Zamrażarka", "Zamrazarka"),
                ("Spiżarka", "Spizarka"),
                ("Piwnica", "Piwnica")
            };

            using var komenda = polaczenie.CreateCommand();
            komenda.Transaction = tranzakcja;
            foreach (var (nazwa, typ) in miejsca)
            {
                komenda.Parameters.Clear();
                komenda.CommandText = "INSERT OR IGNORE INTO Miejsca (Nazwa, Typ) VALUES ($n, $t)";
                komenda.Parameters.AddWithValue("$n", nazwa);
                komenda.Parameters.AddWithValue("$t", typ);
                komenda.ExecuteNonQuery();
            }
            
        }

        private static void Wstaw_Przykladowe_Jedzenie(SqliteConnection p, SqliteTransaction t)
        {
            if (!Tabela_Pusta(p, t, "Jedzenie")) return;

            (string nazwa, string kategoria, string miejsce, double ilosc, string jednostka, int dni)[] jedzenie =
            {
        ("Mleko",            "Nabiał",           "Lodówka",    2,    "l",    3),
        ("Jajka",            "Jajka",            "Lodówka",    10,   "szt.", 2),
        ("Kurczak",          "Mięso",            "Lodówka",    0.5,  "kg",   2),
        ("Masło",            "Tłuszcze",         "Lodówka",    0.25, "kg",   40),
        ("Ser żółty",        "Nabiał",           "Lodówka",    0.3,  "kg",   14),
        ("Łosoś",            "Ryby",             "Zamrażarka", 0.4,  "kg",   90),
        ("Makaron",          "Produkty zbożowe", "Spiżarka",   1,    "kg",   300),
        ("Ryż",              "Produkty zbożowe", "Spiżarka",   1,    "kg",   300),
        ("Mąka",             "Produkty zbożowe", "Spiżarka",   1,    "kg",   200),
        ("Cukier",           "Cukry",            "Spiżarka",   1,    "kg",   500),
        ("Olej rzepakowy",   "Tłuszcze",         "Spiżarka",   1,    "l",    180),
        ("Pomidor",          "Owoce i warzywa",  "Spiżarka",   0.5,  "kg",   4),
        ("Ziemniaki",        "Owoce i warzywa",  "Piwnica",    5,    "kg",   30),
        ("Cebula",           "Owoce i warzywa",  "Piwnica",    1,    "kg",   45),
        ("Marchew",          "Owoce i warzywa",  "Piwnica",    1,    "kg",   20)
    };//tu jest hardcoded narazie bo to są przykładowe dane

            using var komenda = p.CreateCommand();
            komenda.Transaction = t;

            foreach (var (nazwa, kategoria, miejsce, ilosc, jednostka, dni) in jedzenie)
            {
                komenda.Parameters.Clear();
                komenda.CommandText = @"
                INSERT INTO Jedzenie (Nazwa, Kategoria_Id, Miejsce_Id, Ilosc, Jednostka, Data_Waznosci)
                VALUES ($n,
                    (SELECT Id FROM Kategorie WHERE Nazwa = $k),
                    (SELECT Id FROM Miejsca WHERE Nazwa = $m),
                    $i, $j, $d)";
                    komenda.Parameters.AddWithValue("$n", nazwa);
                    komenda.Parameters.AddWithValue("$k", kategoria);
                    komenda.Parameters.AddWithValue("$m", miejsce);
                    komenda.Parameters.AddWithValue("$i", ilosc);
                    komenda.Parameters.AddWithValue("$j", jednostka);
                    komenda.Parameters.AddWithValue("$d", DateTime.Today.AddDays(dni).ToString("yyyy-MM-dd")); // tu jest hardcoded narazie bo to są przykładowe dane
                komenda.ExecuteNonQuery();

            }
        }


        private static void Wstaw_Przykladowe_Dania(SqliteConnection p, SqliteTransaction t)
        {
            if (!Tabela_Pusta(p, t, "Dania")) return;

            Dodaj_Danie(p, t, "Omlet", "Wymieszaj jajka z mlekiem i usmaż na maśle.", 10,
                ("Jajka", 3, "szt."), ("Mleko", 0.1, "l"), ("Masło", 0.01, "kg"));

            Dodaj_Danie(p, t, "Makaron z sosem pomidorowym", "Ugotuj makaron, podsmaż cebulę z pomidorami.", 25,
                ("Makaron", 0.2, "kg"), ("Pomidor", 0.5, "kg"), ("Cebula", 0.1, "kg"));

            Dodaj_Danie(p, t, "Kurczak z ryżem", "Ugotuj ryż, usmaż kurczaka z cebulą.", 40,
                ("Kurczak", 0.5, "kg"), ("Ryż", 0.2, "kg"), ("Cebula", 0.1, "kg"));
        }

        private static void Dodaj_Danie(SqliteConnection p, SqliteTransaction t, string nazwa,
                                        string opis, int czas,
                                        params (string skladnik, double ilosc, string jednostka)[] skladniki)
        {
            using var komenda = p.CreateCommand();
            komenda.Transaction = t;
            komenda.CommandText = "INSERT INTO Dania (Nazwa, Opis, Czas_Minuty) VALUES ($n, $o, $c)";
            komenda.Parameters.AddWithValue("$n", nazwa);
            komenda.Parameters.AddWithValue("$o", opis);
            komenda.Parameters.AddWithValue("$c", czas);
            komenda.ExecuteNonQuery();

            foreach (var (skladnik, ilosc, jednostka) in skladniki)
            {
                komenda.Parameters.Clear();
                komenda.CommandText = @"
            INSERT INTO Skladniki_Dania (Danie_Id, Nazwa_Skladnika, Ilosc, Jednostka)
            VALUES ((SELECT Id FROM Dania WHERE Nazwa = $d), $s, $i, $j)";
                komenda.Parameters.AddWithValue("$d", nazwa);
                komenda.Parameters.AddWithValue("$s", skladnik);
                komenda.Parameters.AddWithValue("$i", ilosc);
                komenda.Parameters.AddWithValue("$j", jednostka);
                komenda.ExecuteNonQuery();
            }
        }
    
        //dorobić obsługe wyjątków z try i catch 
    }   
}
