using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Piwnica : Sposob_Przechowywania
    {
        public Piwnica() : base("Piwnica") { }

        public Piwnica(IEnumerable<Jedzenie> lista_jedzenia)
            : base("Piwnica", lista_jedzenia) { }

        public override string Wyswietl_informacje_o_przechowywaniu()
        {
            return
            "Piwnica ma niższą temperaturę i wilgotność niż pomieszczenia mieszkalne. " +
            "Dobrze nadaje się na warzywa, owoce i przetwory.";
        }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie)
        {
            //TO NA POTEM DO ZROBIENIA KTÓRE KATEGORIE MOZNA WSADZIC !!!!!!!!!!!!!!!!!!!!!!!!!!!
            return true; 
        }


    }
}
