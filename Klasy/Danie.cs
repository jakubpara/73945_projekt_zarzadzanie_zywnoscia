using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Danie
    {
        private readonly List<Skladnik_Dania> skladniki = new();

        private string nazwa = string.Empty;
        private int czas_minuty;

        public int Id { get; private set; }
        public string Opis { get; set; } = string.Empty;

        //hermetyzacja 3 razy
        public IReadOnlyList<Skladnik_Dania> Skladniki 
        { get { return skladniki; }  }

        public string Nazwa
        {
            get => nazwa;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwa dania nie może być pusta.");
                nazwa = value.Trim();
            }
        }

        public int Czas_Minuty
        {
            get => czas_minuty;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value));
                czas_minuty = value;
            }
        }

        //konstruktor 
        public Danie(string nazwa, string opis, int czas_minuty, int id = 0)
        {
            Nazwa = nazwa;
            // opis niech bedzie optymalny a jak nic to do bazy jako pusty string
            Opis = opis ?? string.Empty; 
            Czas_Minuty = czas_minuty;
            Id = id;
        }

        //metody 
        public void Dodaj_Skladnik(Skladnik_Dania skladnik) => skladniki.Add(skladnik);

        //przeciazenie zeby sobie na przyszlosc ulatwic zycie 
        public void Dodaj_Skladnik(string nazwa_skladnika, string jednostka, double ilosc) 
        {
            skladniki.Add(new Skladnik_Dania( nazwa_skladnika, ilosc,jednostka));
        }

        public void Usun_Skladnik(Skladnik_Dania skladnik) => skladniki.Remove(skladnik);


        //metoda sprawdzająca ile mamy danego skladnika 
        // jak bedzie ta sama nazwa jedzenia ale inna jednostka to nam tego nie zsumuje ale tak to no problem
        internal static double Ile_Mamy(Skladnik_Dania skladnik, IEnumerable<Jedzenie> dostepne) // piszemy jaki skladnik chcemy sprawdzić podajem lister jedzenia z bazy
        {
            //dostepne.Where(jedzenie => !jedzenie.Czy_Przeterminowane()
            //&& string.Equals(jedzenie.Nazwa_Jedzenia, skladnik.Nazwa_Skladnika)
            //&& string.Equals(jedzenie.Jednostka, skladnik.Jednostka)
            //) to nie wiem jak zsumowac teraz ale by pewnie było bardziej optymalne

            double ilosc = 0;
            foreach (Jedzenie jedzenie in dostepne)
            {
                if (!jedzenie.Czy_Przeterminowane() 
                    && string.Equals(jedzenie.Nazwa_Jedzenia, skladnik.Nazwa_Skladnika, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(jedzenie.Jednostka, skladnik.Jednostka, StringComparison.OrdinalIgnoreCase)) 
                { ilosc += jedzenie.Ilosc; }
            }

            return ilosc;
        }

        public bool Czy_Mozna_Ugotowac(IEnumerable<Jedzenie> dostepne) { // tu wsm można liste wrzucić cała bo moze być tez jednolementowa
            bool czy_mozna = true;
            foreach (Skladnik_Dania skladnik_tego_dania in skladniki) {
                if (skladnik_tego_dania.Ilosc > Ile_Mamy(skladnik_tego_dania, dostepne)) 
                {
                    return false;
                }
            }
            return czy_mozna;
        
        }


        // zwraca składniki z ilością, której BRAKUJE (przyda się do listy zakupów)
        public List<Skladnik_Dania> Brakujace_Skladniki(IEnumerable<Jedzenie> dostepne)
        {
            var brakujace = new List<Skladnik_Dania>();
            foreach (Skladnik_Dania jakis_skladnik in skladniki)
            {
                double brakuje = jakis_skladnik.Ilosc - Ile_Mamy(jakis_skladnik, dostepne);
                if (brakuje > 0)
                    brakujace.Add(new Skladnik_Dania(jakis_skladnik.Nazwa_Skladnika, brakuje, jakis_skladnik.Jednostka));
            }
            return brakujace;
        }

        public override string ToString() => $"{Nazwa} ({Czas_Minuty} min)";
    }


}
