using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    internal class Usun_Kategorie_use_case
    {
        public void Wykonaj(Kategoria_Jedzenia kategoria, Katalog_Kategorii katalog, IEnumerable<Jedzenie> jedzenie)
        {
            if (!kategoria.Wlasna)
                throw new InvalidOperationException("Kategorii wbudowanych nie można usunąć.");

            var inne = katalog.Znajdz("Inne")
                ?? throw new InvalidOperationException("Brak kategorii 'Inne'.");

            katalog.Usun_Wlasna(kategoria);   // to dotyczy bazy i jedzenie przechodzi tam do Inne

            foreach (var j in jedzenie.Where(j => j.Kategoria == kategoria).ToList())
                j.Zmien_Kategorie(inne);      // potem to samo w pamieci
        }
    }
}
