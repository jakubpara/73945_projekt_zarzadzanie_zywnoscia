using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Jedzenie : I_Ostrzezenie_Przed_Przeterminowaniem
    {

        private string nazwa_jedzenia = string.Empty;
        private string jednostka = string.Empty;
        private double ilosc;
        public int Id { get; private set; }
        public DateTime Data_Przydatnosci { get; private set; }
        public DateTime Data_Dodania { get; }
        public Kategoria_Jedzenia Kategoria { get; private set; }


        private const int Ogolne_Dni_Ostrzezenia = 7;   // gdy nie ma ani dni użytkownika, ani z kategorii

        public int? Wlasne_Dni_Ostrzezenia { get; private set; }//bo tu może nie podać




        public string Nazwa_Jedzenia
        {
            get { return nazwa_jedzenia; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwa nie może być pusta.");
                nazwa_jedzenia = value.Trim();
            }
        }



        public string Jednostka
        {
            get { return jednostka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Jednostka nie może być pusta.");
                jednostka = value.Trim();
            }
        }

        public double Ilosc
        {
            get { return ilosc; }
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Ilość nie może być ujemna.");
                ilosc = value;
            }
        }


        public Jedzenie(string nazwa_jedzenia, double ilosc, string jednostka,
                 DateTime data_przydatnosci, Kategoria_Jedzenia kategoria,
                 
                 int? wlasne_dni_ostrzezenia = null,
                 DateTime? data_dodania = null, int id = 0)
        {
            Nazwa_Jedzenia = nazwa_jedzenia;
            Ilosc = ilosc;
            Jednostka = jednostka;
            Data_Przydatnosci = data_przydatnosci;
            Kategoria = kategoria ?? throw new ArgumentNullException(nameof(kategoria));
            Ustaw_Dni_Ostrzezenia(wlasne_dni_ostrzezenia);
            Data_Dodania = data_dodania ?? DateTime.Today;
            Id = id;
        }

        public string Status =>
    Czy_Przeterminowane() ? "Przeterminowane" :
    Czy_Konczy_Sie() ? "Kończy się" : "OK"; 

        public void Zuzyj(double ile)
        {
            if (ile <= 0) throw new ArgumentOutOfRangeException(nameof(ile));
            if (ile > Ilosc) throw new InvalidOperationException("Nie ma tyle jedzenia.");
            Ilosc -= ile; // problem dotyczący 2 lub wiecej rekordów gdzie jest ilosc podana rózna data i to sie nie sumuje
        }

        internal void Ustaw_Id(int id)
        {
            if (Id != 0) throw new InvalidOperationException("Id jest już ustawione.");
            Id = id;
        }

        public void Ustaw_Ilosc(double nowa) => Ilosc = nowa;

        public void Zmien_Kategorie(Kategoria_Jedzenia nowa) =>
           Kategoria = nowa ?? throw new ArgumentNullException(nameof(nowa));

        public void Zmien_Date_Przydatnosci(DateTime nowa) => Data_Przydatnosci = nowa;

        public void Ustaw_Dni_Ostrzezenia(int? dni)
        {
            if (dni < 0)
                throw new ArgumentOutOfRangeException(nameof(dni), "Liczba dni nie może być ujemna.");
            Wlasne_Dni_Ostrzezenia = dni;
        }

        //to jest część z interfejsu

        //public int Pobierz_Dni_Ostrzezenia() {
        //    if(Wlasne_Dni_Ostrzezenia != null)
        //    {
        //        return Wlasne_Dni_Ostrzezenia;
        //            }
        //    else { if (Kategoria.Domyslne_Dni_Ostrzezenia is not null)
        //        {
        //            return Kategoria.Domyslne_Dni_Ostrzezenia;
        //        }
        //        else {
        //            return Ogolne_Dni_Ostrzezenia;
        //        }
        //    }                    
        //}            kurde nie moge konwertować typu int? na int w ten sposób
        //
        public int Pobierz_Dni_Ostrzezenia() =>
        Wlasne_Dni_Ostrzezenia??
            Kategoria.Domyslne_Dni_Ostrzezenia ??
            Ogolne_Dni_Ostrzezenia;

        public bool Czy_Przeterminowane() => DateTime.Today > Data_Przydatnosci.Date;

        public int Dni_Do_Przeterminowania() => (Data_Przydatnosci.Date - DateTime.Today).Days;

        public bool Czy_Konczy_Sie()
        {
            return (!Czy_Przeterminowane() && (Dni_Do_Przeterminowania() <= Pobierz_Dni_Ostrzezenia()));
        }

        public string Wiadomosc_Ostrzegawcza()
        {
            if (Czy_Przeterminowane())
            {
                return $"{Nazwa_Jedzenia} jest przeterminowane!";
            }
            else
            {
                return $"{Nazwa_Jedzenia} przeterminuje się za {Dni_Do_Przeterminowania()} dni.";
            }
        }

        public override string ToString() =>
            $"{Nazwa_Jedzenia}: {Ilosc} {Jednostka}, ważne do {Data_Przydatnosci:dd.MM.yyyy}";

    }
}
