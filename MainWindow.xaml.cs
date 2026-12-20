using _73945_projekt_zarzadzanie_zywnoscia.Klasy;
using Microsoft.Data.Sqlite;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace _73945_projekt_zarzadzanie_zywnoscia
{
    public partial class MainWindow : Window
    {
        private readonly Katalog_Kategorii katalog;
        private readonly List<Sposob_Przechowywania> miejsca;
        private readonly Jedzenie_Repozytorium jedzenie_repo = new();
        private readonly Dania_Repozytorium dania_repo = new();

        private readonly Dodaj_Jedzenie_use_case dodaj;
        private readonly Zuzyj_Jedzenie_use_case zuzyj;
        private readonly Usun_Jedzenie_use_case usun;
        private readonly Zmien_Ilosc_Jedzenia_use_case zmien_ilosc;
        private readonly Zapisz_Danie_use_case zapisz_danie;
        private readonly Usun_Kategorie_use_case usun_kategorie = new();
        private readonly Pokaz_Konczace_Sie_use_case konczace_sie = new();
        private readonly Zaproponuj_Danie_use_case proponuj = new();

        private readonly Lista_Zakupow lista_zakupow = new();
        private readonly FrameworkElement[] widoki;

        // formularz dania wyglada tak składniki dodane na ekranie i danie, które edytujemy z tym że null to nowe
        private readonly ObservableCollection<Skladnik_Dania> skladniki_formularza = new();
        private Danie? edytowane_danie;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                BazaDanych.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się przygotować bazy danych:\n{ex.Message}",
                                "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                Environment.Exit(1);
            }

            katalog = new Katalog_Kategorii(new Kategorie_Repozytorium());
            miejsca = new Miejsca_Repozytorium(jedzenie_repo).Wczytaj_Miejsca(katalog);

            dodaj = new Dodaj_Jedzenie_use_case(jedzenie_repo);
            zuzyj = new Zuzyj_Jedzenie_use_case(jedzenie_repo);
            usun = new Usun_Jedzenie_use_case(jedzenie_repo);
            zmien_ilosc = new Zmien_Ilosc_Jedzenia_use_case(jedzenie_repo);
            zapisz_danie = new Zapisz_Danie_use_case(dania_repo);

            widoki = new FrameworkElement[]
            {
                widokJedzenie, widokDodaj, widokDania, widokZakupy, widokNoweDanie, widokKategorie
            };

            lstMiejsca.ItemsSource = miejsca;
            cmbKategoria.ItemsSource = katalog.Kategorie;
            lstKategorie.ItemsSource = katalog.Kategorie;
            lstZakupy.ItemsSource = lista_zakupow.Pozycje;
            lstNoweSkladniki.ItemsSource = skladniki_formularza;

            var jednostki = new[] { "szt.", "kg", "g", "l", "ml", "opak." };
            cmbJednostka.ItemsSource = jednostki;
            cmbJednostka.SelectedIndex = 0;
            cmbSkJednostka.ItemsSource = jednostki;
            cmbSkJednostka.SelectedIndex = 0;

            lstMiejsca.SelectedIndex = 0; // 0 to domyślny widok na jedzenie w pierwszym miejscu
            Odswiez_Alerty();
        }

        // dodatki
        private Sposob_Przechowywania? Wybrane_Miejsce => lstMiejsca.SelectedItem as Sposob_Przechowywania; //przypisanie wybranego miejsca do zmiennej wybrane miejsce i jedna z 4 spizarka piwnica lodowka zamrazarka

        private IEnumerable<Jedzenie> Cale_Jedzenie() => miejsca.SelectMany(m => m.Lista_Jedzenia); // pobieranie jedzenia z kilku miejsc 

        private void Pokaz_Widok(FrameworkElement widok)
        {
            foreach (var w in widoki)
                w.Visibility = w == widok ? Visibility.Visible : Visibility.Collapsed; 
        } // decyduje który widok w tym głownym oknie wybrać

        private void Odswiez_Naglowek()
        {      
            if (Wybrane_Miejsce != null)
            {
                var miejsce = Wybrane_Miejsce;   // zmienna lokalna
                    tbNaglowekMiejsca.Text =
                       $"{miejsce.Nazwa_Sposobu_Przechowywania} ({miejsce.Lista_Jedzenia.Count})";                             
                }
        }

        private void Odswiez_Alerty() =>
            lstAlerty.ItemsSource = konczace_sie.Wykonaj(miejsca)
                                                .Select(j => j.Wiadomosc_Ostrzegawcza())
                                                .ToList(); // pokazuje liste konczących sie rzeczy a w zasadzie ja odswieza

        private void Odswiez_Dania()
        {
            var wszystkie = dania_repo.Pobierz_Wszystkie();
            var mamy = Cale_Jedzenie().ToList();

            lstDania.ItemsSource = chkTylkoMoge.IsChecked == true
                ? proponuj.Wykonaj(wszystkie, mamy)
                : wszystkie; // uzycie wczesniej funkcji całe jedzenie do odswiezenia i wyswietlenie
        }

        // ---------- menu ----------
        private void btnWidokJedzenie_Click(object sender, RoutedEventArgs e) => Pokaz_Widok(widokJedzenie);

        private void btnWidokDodaj_Click(object sender, RoutedEventArgs e) => Pokaz_Widok(widokDodaj);

        private void btnWidokDania_Click(object sender, RoutedEventArgs e)
        {
            Odswiez_Dania();
            Pokaz_Widok(widokDania);
        }

        private void btnWidokZakupy_Click(object sender, RoutedEventArgs e)
        {
            lstZakupy.Items.Refresh();
            Pokaz_Widok(widokZakupy);
        }

        private void btnWidokKategorie_Click(object sender, RoutedEventArgs e) => Pokaz_Widok(widokKategorie);

        // WYBIERANIE MIEJSCA
        private void lstMiejsca_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Wybrane_Miejsce is not { } miejsce) return;                                  // to jest równoważne ze jesli wybrane miejsce nie jest null to utworz zmienna lokalna miejsce

            dgJedzenie.ItemsSource = miejsce.Lista_Jedzenia;                                        // ObservableCollection odświeża tabelę sama
            tbDodajDo.Text = $"Dodajesz do: {miejsce.Nazwa_Sposobu_Przechowywania}";
            tbInfoMiejsca.Text = miejsce.Pobierz_Informacje_O_Przechowywaniu();                     // informacje w nagłowku 
            Odswiez_Naglowek();                                                                     // odwolanie do wczesniejszej funkcji/metody

            // w formularzu dodawania zostajemy, w pozostałych przypadkach pokazujemy zawartość miejsca
            if (widokDodaj.Visibility != Visibility.Visible)
                Pokaz_Widok(widokJedzenie);                                                     //widok jedzenie jeden z elementów tablicy widoki
        }

        //DODAWANIE JEDZENIA
        private void btnNowaKategoria_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var nowa = katalog.Dodaj_Wlasna(txtNowaKategoria.Text);
                cmbKategoria.SelectedItem = nowa;
                txtNowaKategoria.Clear();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void  btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbKategoria.SelectedItem is not Kategoria_Jedzenia kategoria ||      //cmbKategoria.ItemsSource = katalog.Kategorie; selected item to wybrany element
                    Wybrane_Miejsce is not { } miejsce)
                {
                    MessageBox.Show("Wybierz miejsce (po lewej) i kategorię.");
                    return;
                }

                if (!double.TryParse(txtIlosc.Text.Replace(',', '.'), NumberStyles.Float, //jesli na tekst ilosc jest przcinek to zamiana na kropke i musi byc double
                                     CultureInfo.InvariantCulture, out double ilosc))
                {
                    MessageBox.Show("Ilość musi być liczbą.");
                    return;
                }

                if (dpData.SelectedDate is not DateTime data)
                {
                    MessageBox.Show("Wybierz datę ważności.");
                    return;
                }

                // dni ostrzeżenia są opcjonalne: puste pole = null
                int? dni = null;
                if (!string.IsNullOrWhiteSpace(txtDni.Text))
                {
                    if (!int.TryParse(txtDni.Text, out int d)) // typ zwracany int d i przypisany do dni 
                    {
                        MessageBox.Show("Liczba dni ostrzeżenia musi być liczbą całkowitą.");
                        return;
                    }
                    dni = d;                                    //dni dalej są wykorzystywane w klasie jedzenie
                }

                string jednostka = cmbJednostka.SelectedItem as string ?? "szt."; //automatyczny wybór jesli jest null to sztuki 

                // walidacja siedzi w klasie Jedzenie i rzuca wyjątek (pokazujemy go w catch)
                var jedzenie = new Jedzenie(txtNazwa.Text, ilosc, jednostka, data, kategoria, dni); //tu czyta kategoria bo dalej jestesmy w bloku try

                if (!dodaj.Wykonaj(jedzenie, miejsce)) // dodaj jest z usecasew dodaj jedzenie
                {
                    var odp = MessageBox.Show(
                        $"{miejsce.Nazwa_Sposobu_Przechowywania} raczej nie pasuje do tego produktu. Dodać mimo to?",
                        "Ostrzeżenie", MessageBoxButton.YesNo);

                    if (odp != MessageBoxResult.Yes) return;
                    dodaj.Wykonaj(jedzenie, miejsce, mimo_ostrzezenia: true);
                }

                Wyczysc_Formularz();
                Odswiez_Naglowek();
                Odswiez_Alerty();
                Pokaz_Widok(widokJedzenie);   // od razu widać dodany produkt
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Wyczysc_Formularz()
        {
            txtNazwa.Clear();
            txtIlosc.Clear();
            txtDni.Clear();
            dpData.SelectedDate = null;
        }

        // ---------- zużycie, zmiana ilości, usuwanie ----------
        private void btnZuzyj_Click(object sender, RoutedEventArgs e)
        {
            if (dgJedzenie.SelectedItem is not Jedzenie jedzenie || Wybrane_Miejsce is not { } miejsce)
            {
                MessageBox.Show("Zaznacz jedzenie w tabeli.");
                return;
            }

            if (!double.TryParse(txtZuzycie.Text.Replace(',', '.'), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double ile))
            {
                MessageBox.Show("Podaj ilość do zużycia jako liczbę.");
                return;
            }

            try
            {
                zuzyj.Wykonaj(jedzenie, ile, miejsce);
                txtZuzycie.Clear();
                dgJedzenie.Items.Refresh();   // odswiezanie reczne bo jedzenie nie zglasza zmian 
                Odswiez_Naglowek();
                Odswiez_Alerty();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUstawIlosc_Click(object sender, RoutedEventArgs e)
        {
            if (dgJedzenie.SelectedItem is not Jedzenie jedzenie || Wybrane_Miejsce is not { } miejsce)
            {
                MessageBox.Show("Zaznacz jedzenie w tabeli.");
                return;
            }

            if (!double.TryParse(txtNowaIlosc.Text.Replace(',', '.'), NumberStyles.Float, //znow parsowanie
                                 CultureInfo.InvariantCulture, out double nowa))
            {
                MessageBox.Show("Podaj nową ilość jako liczbę.");
                return;
            }

            try
            {
                zmien_ilosc.Wykonaj(jedzenie, nowa, miejsce);  //zmien ilosc jako use case i metida wykonaj 
                txtNowaIlosc.Clear();                         // czyszczenie pola
                dgJedzenie.Items.Refresh();                     //znow reczne odswiezanie
                Odswiez_Naglowek();                             //sprawwdzenie czy coś zmienilo sie w naglowku albo alertach
                Odswiez_Alerty();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUsunJedzenie_Click(object sender, RoutedEventArgs e)
        {
            if (dgJedzenie.SelectedItem is not Jedzenie jedzenie || Wybrane_Miejsce is not { } miejsce) // porównanie typu zaznaczonej rzeczy i przypisane jakies miejsce to usuwanie
            {                                                                                           //nie powinno byc przypadku ze uzytkownik usunie rzecz ktorej nie ma w danym miejscu
                MessageBox.Show("Zaznacz jedzenie w tabeli.");
                return;
            }

            if (MessageBox.Show($"Usunąć: {jedzenie.Nazwa_Jedzenia}?", "Potwierdzenie",
                                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;                //skladnia potwierdzania decyzji

            usun.Wykonaj(jedzenie, miejsce);                                                            //usun to czesc use case usun jedzenie
            Odswiez_Naglowek();
            Odswiez_Alerty();
        }

        // Dania
        private void chkTylkoMoge_Zmiana(object sender, RoutedEventArgs e) => Odswiez_Dania(); //tylko wyłapuje zmiane

        private void lstDania_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstDania.SelectedItem is not Danie danie) //stan domyslny gdy żadne danie nie jest wybrane
            {
                tbDanieNaglowek.Text = "Wybierz danie";
                tbDanieOpis.Text = string.Empty;
                lstSkladniki.ItemsSource = null;
                lstBrakuje.ItemsSource = null;
                return;
            }

            tbDanieNaglowek.Text = danie.ToString(); 
            tbDanieOpis.Text = danie.Opis;
            lstSkladniki.ItemsSource = danie.Skladniki;

            ////private IEnumerable<Jedzenie> Cale_Jedzenie() => miejsca.SelectMany(m => m.Lista_Jedzenia);  miejsca to z repozytorium wczytane wszystkie miejsca

            var brakuje = danie.Brakujace_Skladniki(Cale_Jedzenie().ToList());  // brakujace jedzenie przyjmuje liste jedzenia i zwraca brakujące
            lstBrakuje.ItemsSource = brakuje.Count == 0
                ? new List<string> { "Niczego nie brakuje" }                    // w polu z tym co trzeba gdy niczego nie brakuje
                : brakuje.Select(s => s.ToString()).ToList();                   //wyswietlanie listy brakujacych skladników
        }

        private void btnGenerujZakupy_Click(object sender, RoutedEventArgs e)
        {
            var wybrane = lstDania.SelectedItems.Cast<Danie>().ToList();                    //pobiera zaznaczone danie i je rzutuje na typ Danie
            if (wybrane.Count == 0)
            {
                MessageBox.Show("Zaznacz co najmniej jedno danie (z Ctrl kilka).");         // kiedy nic nie zaznaczysz
                return;
            }

            lista_zakupow.Wygeneruj(wybrane, Cale_Jedzenie().ToList());                     //lista zakupów. wygeneruj nic nie zwraca tylko zmienia wartosc w pamieci
            lstZakupy.Items.Refresh();
            Pokaz_Widok(widokZakupy);
        }

        private void btnUsunDanie_Click(object sender, RoutedEventArgs e)
        {
            if (lstDania.SelectedItem is not Danie danie)      
            {
                MessageBox.Show("Zaznacz danie do usunięcia.");
                return;
            }

            if (MessageBox.Show($"Usunąć danie '{danie.Nazwa}'?", "Potwierdzenie",
                                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;    //potwierdzenie usuniecia

            dania_repo.Usun(danie.Id);   // składniki znikają same (ON DELETE CASCADE)
            Odswiez_Dania();
        }

        // Formularz dania
        private void btnNoweDanie_Click(object sender, RoutedEventArgs e) => Otworz_Formularz_Dania(null);

        private void btnEdytujDanie_Click(object sender, RoutedEventArgs e)
        {
            if (lstDania.SelectedItem is not Danie danie)
            {
                MessageBox.Show("Zaznacz danie do edycji.");
                return;
            }
            Otworz_Formularz_Dania(danie);
        }

        private void Otworz_Formularz_Dania(Danie? danie) // tu z pytajnikiem bo jak sie tworzy nowe danie to trzeba
        {
            edytowane_danie = danie;
            skladniki_formularza.Clear();

            // podpowiedzi nazw składników: jedzenie, które mamy (można też wpisać własną nazwę)
            cmbSkNazwa.ItemsSource = Cale_Jedzenie()
                .Select(j => j.Nazwa_Jedzenia)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList();

            if (danie is null)
            {
                tbDanieFormularzNaglowek.Text = "Nowe danie";
                txtDanieNazwa.Clear();
                txtDanieCzas.Clear();
                txtDanieOpis.Clear();
            }
            else
            {
                tbDanieFormularzNaglowek.Text = "Edycja dania";
                txtDanieNazwa.Text = danie.Nazwa;
                txtDanieCzas.Text = danie.Czas_Minuty.ToString();
                txtDanieOpis.Text = danie.Opis;
                //dodawanie wszystkich skladników
                foreach (var s in danie.Skladniki)        
                    skladniki_formularza.Add(new Skladnik_Dania(s.Nazwa_Skladnika, s.Ilosc, s.Jednostka));
            }

            Pokaz_Widok(widokNoweDanie);
        }

        private void btnDodajSkladnik_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(txtSkIlosc.Text.Replace(',', '.'), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double ilosc))
            {
                MessageBox.Show("Ilość składnika musi być liczbą.");
                return;
            }

            try
            {
                string jednostka = cmbSkJednostka.SelectedItem as string ?? "szt.";
                skladniki_formularza.Add(new Skladnik_Dania(cmbSkNazwa.Text, ilosc, jednostka));   // walidacja w klasie

                cmbSkNazwa.SelectedIndex = -1; //usuniecie zaznaczenia
                cmbSkNazwa.Text = string.Empty;
                txtSkIlosc.Clear();
            }
            catch (ArgumentException ex)   // obejmuje też ArgumentOutOfRangeException
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUsunSkladnik_Click(object sender, RoutedEventArgs e)
        {
            if (lstNoweSkladniki.SelectedItem is Skladnik_Dania skladnik)
                skladniki_formularza.Remove(skladnik);
        }

        private void btnZapiszDanie_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtDanieCzas.Text, out int czas))
            {
                MessageBox.Show("Czas musi być liczbą całkowitą (minuty).");
                return;
            }

            try
            {
                var danie = new Danie(txtDanieNazwa.Text, txtDanieOpis.Text, czas, edytowane_danie?.Id ?? 0);
                foreach (var s in skladniki_formularza)
                    danie.Dodaj_Skladnik(s);

                zapisz_danie.Wykonaj(danie);

                Odswiez_Dania();
                Pokaz_Widok(widokDania);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)   // naruszenie UNIQUE
            {
                MessageBox.Show("Danie o takiej nazwie już istnieje.");
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAnulujDanie_Click(object sender, RoutedEventArgs e) => Pokaz_Widok(widokDania); // proste wyjscie 

        // LISTA ZAKUPOW    
        private void btnKupione_Click(object sender, RoutedEventArgs e)
        {
            foreach (var pozycja in lstZakupy.SelectedItems.Cast<Pozycja_Zakupow>().ToList())   //pobiera kazdy element z listy zakupów i rzutuje na klase pozycja-zakupow
                pozycja.Oznacz_Jako_Kupione();
            lstZakupy.Items.Refresh();
        }

        private void btnWyczyscKupione_Click(object sender, RoutedEventArgs e)
        {
            lista_zakupow.Usun_Kupione();
            lstZakupy.Items.Refresh();
        }

        //KATEGORIE
        private void btnDodajKategorie_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                katalog.Dodaj_Wlasna(txtKategoriaNazwa.Text);   // lista na ekranie odświeży się sama
                txtKategoriaNazwa.Clear();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUsunKategorie_Click(object sender, RoutedEventArgs e)
        {
            if (lstKategorie.SelectedItem is not Kategoria_Jedzenia kategoria)
            {
                MessageBox.Show("Zaznacz kategorię na liście.");
                return;
            }

            if (!kategoria.Wlasna)
            {
                MessageBox.Show("Kategorie wbudowane nie mogą być usunięte.");
                return;
            }

            if (MessageBox.Show($"Usunąć kategorię '{kategoria.Nazwa}'? Jedzenie z niej trafi do kategorii 'Inne'.",
                                "Potwierdzenie", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            try
            {
                usun_kategorie.Wykonaj(kategoria, katalog, Cale_Jedzenie());
                dgJedzenie.Items.Refresh();
                Odswiez_Alerty();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}