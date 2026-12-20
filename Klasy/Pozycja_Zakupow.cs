using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Pozycja_Zakupow
    {
        public string Nazwa { get; }
        public double Ilosc { get; }
        public string Jednostka { get; }
        public bool Kupione { get; private set; }

        //pojedyncze 

        public Pozycja_Zakupow(string nazwa, double ilosc, string jednostka)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa nie może być pusta.");
            if (ilosc <= 0)
                throw new ArgumentOutOfRangeException(nameof(ilosc));

            Nazwa = nazwa.Trim();
            Ilosc = ilosc;
            Jednostka = jednostka;
        }

        public void Oznacz_Jako_Kupione() => Kupione = true;

        public override string ToString() =>
            $"[{(Kupione ? "x" : " ")}] {Nazwa}: {Math.Round(Ilosc, 2)} {Jednostka}"; // pojawi sie x jak sie zaznaczy ze kupioine
    }
}
