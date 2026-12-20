using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Zuzyj_Jedzenie_use_case
    {
        private readonly Jedzenie_Repozytorium repozytorium;

        public Zuzyj_Jedzenie_use_case(Jedzenie_Repozytorium repozytorium)
        {
            this.repozytorium = repozytorium;
        }

        public void Wykonaj(Jedzenie jedzenie, double ile, Sposob_Przechowywania miejsce)
        {
            double stara_ilosc = jedzenie.Ilosc;
            jedzenie.Zuzyj(ile);   // walidacja siedzi w klasie

            try
            {
                if (jedzenie.Ilosc == 0)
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
                jedzenie.Ustaw_Ilosc(stara_ilosc);   // zapis do bazy się nie udał, więc pamięć wraca do stanu z bazy
                throw;
            }
        }
    }
}
