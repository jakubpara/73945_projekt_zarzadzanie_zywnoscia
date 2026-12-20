using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Zmien_Ilosc_Jedzenia_use_case
    {
        private readonly Jedzenie_Repozytorium repozytorium;

        public Zmien_Ilosc_Jedzenia_use_case(Jedzenie_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
        }

        public void Wykonaj(Jedzenie jedzenie, double nowa_ilosc, Sposob_Przechowywania miejsce)
        {
            double stara_ilosc = jedzenie.Ilosc;
            jedzenie.Ustaw_Ilosc(nowa_ilosc);   

            try //żeby ujemna nie była
            {
                if (nowa_ilosc == 0)
                {
                    repozytorium.Usun(jedzenie.Id);
                    miejsce.Usun_Jedzenie(jedzenie);
                }
                else
                {
                    repozytorium.Aktualizuj(jedzenie);
                }
            }
            catch
            {
                jedzenie.Ustaw_Ilosc(stara_ilosc);   // jak sie nie uda to stara wartosc
                throw;
            }
        }
    }
}
