using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Lodowka : Sposob_Przechowywania
    {
        
        public Lodowka():base("Lodowka")
        {
            Console.WriteLine("Tworzenie lodówki i lista jedzenia");
        }

        public Lodowka(IEnumerable<Jedzenie> lista_jedzenia) : base("Lodowka", lista_jedzenia)
        {
            Console.WriteLine("Tworzenie lodówki i lista jedzenia dodana");
        }

        public override string Wyswietl_informacje_o_przechowywaniu()
        {
           return "Lodówka jak wiemy to miejsce gdzie mozna przechować żywnośc która wymaga niskich temperatur\n" +
                "tak mniej wiecej na od miesiaca do miesiaca, używa sie tego zazwyczaj przy przechowywaniu produktów używanych na codzień";
        }

        public override bool Czy_Mozna_Przechowac(Jedzenie jedzenie)
        {
            //TO NA POTEM DO ZROBIENIA KTÓRE KATEGORIE MOZNA WSADZIC !!!!!!!!!!!!!!!!!!!!!!!!!!!
            return true;
        }
    }
}
