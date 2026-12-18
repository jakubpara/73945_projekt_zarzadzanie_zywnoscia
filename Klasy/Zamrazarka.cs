using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Zamrazarka : Sposob_Przechowywania
    {

        public Zamrazarka() : base("Zamrazarka") { }

        public override string Wyswietl_informacje_o_przechowywaniu()
        {
            return "Zamrazarka ma temperature poniżej zera i jest miejscem przechowywania żywności na dłuższy czas. mrożonki przeważnie";
        }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie)
        {
            //TO NA POTEM DO ZROBIENIA KTÓRE KATEGORIE MOZNA WSADZIC !!!!!!!!!!!!!!!!!!!!!!!!!!!
            return true;
        }


    }
}
