using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Zamrazarka : Sposob_Przechowywania
    {

        public Zamrazarka() : base("Zamrażarka") { }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie) =>
            Kategoria_Pasuje(jedzenie, "Mięso", "Ryby", "Owoce i warzywa", "Inne");

        public override string Pobierz_Informacje_O_Przechowywaniu() =>
           "Zamrazarka ma temperature poniżej zera i jest miejscem przechowywania żywności na dłuższy czas. mrożonki przeważnie";

    }
}
