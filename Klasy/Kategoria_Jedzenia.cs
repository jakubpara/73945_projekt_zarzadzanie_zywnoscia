using System;
using System.Collections.Generic;
using System.Text;

namespace _73945_projekt_zarzadzanie_zywnoscia.Klasy
{
    class Kategoria_Jedzenia
    {

        private string nazwa = string.Empty;

        public int Id { get; private set; }

        public bool Wlasna { get; }

        public string Opis => Wlasna ? "własna" : $"ostrzeżenie: {Domyslne_Dni_Ostrzezenia} dni";


        public int? Domyslne_Dni_Ostrzezenia { get; }  //mozna dac nie trzeba nullable bo dodane kategorie maja zawsze wartosc ale wlasne who knows

        public string Nazwa
        {
            get { return nazwa; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwa kategorii nie może być pusta.");
                nazwa = value.Trim();
            }
        }

        public Kategoria_Jedzenia(string nazwa, int? domyslne_dni, bool wlasna = false, int id = 0)
        {
            if (domyslne_dni < 0)
                throw new ArgumentOutOfRangeException(nameof(domyslne_dni));

            Nazwa = nazwa;
            Domyslne_Dni_Ostrzezenia = domyslne_dni;
            Wlasna = wlasna;
            Id = id;
        }

        public void Zmien_Nazwe(string nowa_nazwa) // nie trzeba dawać starej nazwy bo kazda nazwa to inny obiekt 
        {
            if (!Wlasna)
                throw new InvalidOperationException("Kategorii wbudowanych nie można edytować.");
            Nazwa = nowa_nazwa;
        }

        public override string ToString() // jak sobie dam obiekt typu Obiekt obiekt = new Obiekt(){costam} to mam odrazu nazwe (w teori)
        {
            return Nazwa;
        }
    }
}