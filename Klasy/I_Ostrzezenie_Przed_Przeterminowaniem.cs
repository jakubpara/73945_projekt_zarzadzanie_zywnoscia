using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal interface I_Ostrzezenie_Przed_Przeterminowaniem

    {
        DateTime Data_Przydatnosci { get; }
        int Pobierz_Dni_Ostrzezenia();
        bool Czy_Przeterminowane();
        int Dni_Do_Przeterminowania();
        bool Czy_Konczy_Sie();
        string Wiadomosc_Ostrzegawcza();
    }
}
