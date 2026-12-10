using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal interface I_Ostrzezenie_Przed_Przeterminowaniem
    //nie wiem szczerze czy tu dawać parametry czy nie, to do zrobienia w przyszłości!!!!!!!!!!!!!
    {
        string Nazwa_Jedzenia { get; }

        Kategorie_Jedzenia Kategoria_Jedzenia { get; }

        int Powiadomienie_Dni_Przed_Przeterminowaniem (int dni);

        string Wiadomosc_Ostrzegawcza();
    }
}
