using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Spizarka : Sposob_Przechowywania
    {

        public Spizarka() : base("Spiżarka") { }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie) =>
            Kategoria_Pasuje(jedzenie, "Produkty zbożowe", "Cukry", "Tłuszcze", "Napoje", "Owoce i warzywa", "Inne");

        public override string Pobierz_Informacje_O_Przechowywaniu() =>
            "Spiżarnia to miejsce gdzie panuje temperatura pokojowa i jest odpowiednia\n do przechowywania wielu produktów spożywczych szczególnie napoje";
    }
}
