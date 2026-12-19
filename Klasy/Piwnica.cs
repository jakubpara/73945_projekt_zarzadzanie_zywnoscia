using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Piwnica : Sposob_Przechowywania
    {
        public Piwnica() : base("Piwnica") { }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie) =>
            Kategoria_Pasuje(jedzenie, "Owoce i warzywa", "Produkty zbożowe", "Napoje", "Cukry", "Inne");

        public override string Pobierz_Informacje_O_Przechowywaniu() =>
            "Piwnica ma niższą temperaturę i wilgotność niż pomieszczenia mieszkalne. " +
            "Dobrze nadaje się na warzywa, owoce i przetwory.";
    }

}

