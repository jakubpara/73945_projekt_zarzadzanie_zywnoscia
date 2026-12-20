using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Lista_Zakupow
    {
        private readonly List<Pozycja_Zakupow> pozycje = new();

        public IReadOnlyList<Pozycja_Zakupow> Pozycje => pozycje;

        public void Wygeneruj(IEnumerable<Danie> dania, IEnumerable<Jedzenie> mamy) 
        {
            var suma = new Dictionary<(string, string), Skladnik_Dania>();

            foreach (var danie in dania)
                foreach (var skladnik in danie.Skladniki)
                {
                    var klucz = (skladnik.Nazwa_Skladnika.ToLowerInvariant(), skladnik.Jednostka.ToLowerInvariant()); // zbieranie nazw i jednostek składników w krotke
                    double razem = skladnik.Ilosc + (suma.TryGetValue(klucz, out var istniejacy) ? istniejacy.Ilosc : 0); // liczy ile razem tego jest i jest po problemie z różnymi wierszami i jednym skladnikiem tutaj
                    suma[klucz] = new Skladnik_Dania(skladnik.Nazwa_Skladnika, razem, skladnik.Jednostka);// i tu w suma wszysttko policzone i trafia do dictionary
                }

            pozycje.Clear(); // lista zakupów działa tylko w pamieci nie w bazie i tak to wygląda
            foreach (var s in suma.Values)
            {

                double brakuje = s.Ilosc - Danie.Ile_Mamy(s, mamy);//ile mamy przyjumje składnik dania i on jest z suma values i i liste jedzenia z konstruktora
                if (brakuje > 0.0001)
                    pozycje.Add(new Pozycja_Zakupow(s.Nazwa_Skladnika, brakuje, s.Jednostka));
            }
        }

        public void Usun_Kupione() => pozycje.RemoveAll(p => p.Kupione);
    }
}
