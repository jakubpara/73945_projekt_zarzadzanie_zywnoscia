using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Skladnik_Dania
    {
        private string nazwa_skladnika = String.Empty;
        private string jednostka = string.Empty;

        private double ilosc;

        public int Id { get; private set; }

        //3 razy hermetyzacja

        public string Nazwa_Skladnika
        {
            get { return nazwa_skladnika; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwa składnika nie może być pusta.");
                nazwa_skladnika = value.Trim();
            }
        }

        public double Ilosc
        {
            get { return ilosc; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Ilość musi być większa od zera.");
                ilosc = value;
            }
        }

        public string Jednostka
        {
            get => jednostka;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Jednostka nie może być pusta.");
                jednostka = value.Trim();
            }
        }

        //konstruktor
        public Skladnik_Dania(string nazwa_składnika, double ilosc, string jednostka, int id = 0) 
        {
            Nazwa_Skladnika = nazwa_składnika;
            Ilosc = ilosc;
            Jednostka = jednostka;
            Id = id;
        }

        public override string ToString() => $"{Nazwa_Skladnika}: {Ilosc} {Jednostka}";
    
    }

}