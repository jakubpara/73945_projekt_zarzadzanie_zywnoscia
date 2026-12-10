using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Jedzenie: I_Ostrzezenie_Przed_Przeterminowaniem
    {

        public string Nazwa_Jedzenia { get; set; }

        private int ilosc;

        private DateTime data_przydatnosci;

        private DateTime data_dodania;


        public Kategorie_Jedzenia Kategoria_Jedzenia { get; set; }





        public void Przypisz_kategorie(Kategorie_Jedzenia kategoria, bool wlasna_kategoria)
        {
           
        }

        public int Powiadomienie_Dni_Przed_Przeterminowaniem(int? dni)
        {
            return dni ?? 0;
        }
        public string Wiadomosc_Ostrzegawcza()
        {return "Jedzenie sie przeterminuje za jest przeterminowane!";
        }

        public Jedzenie(string nazwa_jedzenia, int ilosc, DateTime data_przydatnosci, DateTime data_dodania, Kategorie_Jedzenia kategoria_jedzenia)
        {
            Nazwa_Jedzenia = nazwa_jedzenia;
            this.ilosc = ilosc;
            this.data_przydatnosci = data_przydatnosci;
            this.data_dodania = data_dodania;
            Kategoria_Jedzenia = kategoria_jedzenia;
        }

        public int  Powiadomienie_Dni_Przed_Przeterminowaniem(int dni)
        {
            throw new NotImplementedException();
        }



    }
}
