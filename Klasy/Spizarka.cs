using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Spizarka : Sposob_Przechowywania
    {
       
        public Spizarka():base("Spizarka")
        { }

        public Spizarka(IEnumerable<Jedzenie> lista_jedzenia) : base("Spizarka", lista_jedzenia)
        { }

        public override string Wyswietl_informacje_o_przechowywaniu()
        {
            return "Spiżarnia to miejsce gdzie panuje temperatura pokojowa i jest odpowiednia\n do przechowywania wielu produktów spożywczych szczególnie napoje";
        }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie)
        {
            //TO NA POTEM DO ZROBIENIA KTÓRE KATEGORIE MOZNA WSADZIC !!!!!!!!!!!!!!!!!!!!!!!!!!!
            //że wkladaj smialo albo ja bym to przelozyl gdzes tam
            return true;
        }
    }
}
