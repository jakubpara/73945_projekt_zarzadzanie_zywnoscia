using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Lodowka : Sposob_Przechowywania
    {

        public Lodowka() : base("Lodówka") { }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie) =>
            Kategoria_Pasuje(jedzenie, "Mięso", "Ryby", "Jajka", "Nabiał", "Tłuszcze", "Napoje", "Owoce i warzywa");

        public override string Pobierz_Informacje_O_Przechowywaniu() =>
           "Lodówka jak wiemy to miejsce gdzie mozna przechować żywnośc która wymaga niskich temperatur\n" +
               "tak mniej wiecej na od miesiaca do miesiaca, używa sie tego zazwyczaj przy przechowywaniu produktów używanych na codzień";
    }
}
