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

        // formularz dania: składniki dodane na ekranie i danie, które edytujemy (null = nowe)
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

            lstMiejsca.SelectedIndex = 0;
            Odswiez_Alerty();
        }

        // ---------- pomocnicze ----------
        private Sposob_Przechowywania? Wybrane_Miejsce => lstMiejsca.SelectedItem as Sposob_Przechowywania;

        private IEnumerable<Jedzenie> Cale_Jedzenie() => miejsca.SelectMany(m => m.Lista_Jedzenia);

        private void Pokaz_Widok(FrameworkElement widok)
        {
            foreach (var w in widoki)
                w.Visibility = w == widok ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Odswiez_Naglowek()
        {
            if (Wybrane_Miejsce is { } miejsce)
                tbNaglowekMiejsca.Text =
                    $"{miejsce.Nazwa_Sposobu_Przechowywania} ({miejsce.Lista_Jedzenia.Count})";
        }

        private void Odswiez_Alerty() =>
            lstAlerty.ItemsSource = konczace_sie.Wykonaj(miejsca)
                                                .Select(j => j.Wiadomosc_Ostrzegawcza())
                                                .ToList();

        private void Odswiez_Dania()
        {
            var wszystkie = dania_repo.Pobierz_Wszystkie();
            var mamy = Cale_Jedzenie().ToList();

            lstDania.ItemsSource = chkTylkoMoge.IsChecked == true
                ? proponuj.Wykonaj(wszystkie, mamy)
                : wszystkie;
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

        // ---------- wybór miejsca ----------
        private void lstMiejsca_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Wybrane_Miejsce is not { } miejsce) return;

            dgJedzenie.ItemsSource = miejsce.Lista_Jedzenia;   // ObservableCollection odświeża tabelę sama
            tbDodajDo.Text = $"Dodajesz do: {miejsce.Nazwa_Sposobu_Przechowywania}";
            tbInfoMiejsca.Text = miejsce.Pobierz_Informacje_O_Przechowywaniu();   // polimorfizm: każde miejsce zwraca inny tekst
            Odswiez_Naglowek();

            // w formularzu dodawania zostajemy, w pozostałych przypadkach pokazujemy zawartość miejsca
            if (widokDodaj.Visibility != Visibility.Visible)
                Pokaz_Widok(widokJedzenie);
        }

        // ---------- dodawanie jedzenia ----------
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
                if (cmbKategoria.SelectedItem is not Kategoria_Jedzenia kategoria ||
                    Wybrane_Miejsce is not { } miejsce)
                {
                    MessageBox.Show("Wybierz miejsce (po lewej) i kategorię.");
                    return;
                }

                if (!double.TryParse(txtIlosc.Text.Replace(',', '.'), NumberStyles.Float,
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
                    if (!int.TryParse(txtDni.Text, out int d))
                    {
                        MessageBox.Show("Liczba dni ostrzeżenia musi być liczbą całkowitą.");
                        return;
                    }
                    dni = d;
                }

                string jednostka = cmbJednostka.SelectedItem as string ?? "szt.";

                // walidacja siedzi w klasie Jedzenie i rzuca wyjątek (pokazujemy go w catch)
                var jedzenie = new Jedzenie(txtNazwa.Text, ilosc, jednostka, data, kategoria, dni);

                if (!dodaj.Wykonaj(jedzenie, miejsce))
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
                dgJedzenie.Items.Refresh();   // Jedzenie nie zgłasza zmian, więc odświeżamy ręcznie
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

            if (!double.TryParse(txtNowaIlosc.Text.Replace(',', '.'), NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out double nowa))
            {
                MessageBox.Show("Podaj nową ilość jako liczbę.");
                return;
            }

            try
            {
                zmien_ilosc.Wykonaj(jedzenie, nowa, miejsce);
                txtNowaIlosc.Clear();
                dgJedzenie.Items.Refresh();
                Odswiez_Naglowek();
                Odswiez_Alerty();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUsunJedzenie_Click(object sender, RoutedEventArgs e)
        {
            if (dgJedzenie.SelectedItem is not Jedzenie jedzenie || Wybrane_Miejsce is not { } miejsce)
            {
                MessageBox.Show("Zaznacz jedzenie w tabeli.");
                return;
            }

            if (MessageBox.Show($"Usunąć: {jedzenie.Nazwa_Jedzenia}?", "Potwierdzenie",
                                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            usun.Wykonaj(jedzenie, miejsce);
            Odswiez_Naglowek();
            Odswiez_Alerty();
        }

        // ---------- dania ----------
        private void chkTylkoMoge_Zmiana(object sender, RoutedEventArgs e) => Odswiez_Dania();

        private void lstDania_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstDania.SelectedItem is not Danie danie)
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

            var brakuje = danie.Brakujace_Skladniki(Cale_Jedzenie().ToList());
            lstBrakuje.ItemsSource = brakuje.Count == 0
                ? new List<string> { "Niczego nie brakuje" }
                : brakuje.Select(s => s.ToString()).ToList();
        }

        private void btnGenerujZakupy_Click(object sender, RoutedEventArgs e)
        {
            var wybrane = lstDania.SelectedItems.Cast<Danie>().ToList();
            if (wybrane.Count == 0)
            {
                MessageBox.Show("Zaznacz co najmniej jedno danie (z Ctrl kilka).");
                return;
            }

            lista_zakupow.Wygeneruj(wybrane, Cale_Jedzenie().ToList());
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
                                MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            dania_repo.Usun(danie.Id);   // składniki znikają same (ON DELETE CASCADE)
            Odswiez_Dania();
        }

        // ---------- formularz dania (nowe / edycja) ----------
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

        private void Otworz_Formularz_Dania(Danie? danie)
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

                cmbSkNazwa.SelectedIndex = -1;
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

        private void btnAnulujDanie_Click(object sender, RoutedEventArgs e) => Pokaz_Widok(widokDania);

        // ---------- lista zakupów ----------
        private void btnKupione_Click(object sender, RoutedEventArgs e)
        {
            foreach (var pozycja in lstZakupy.SelectedItems.Cast<Pozycja_Zakupow>().ToList())
                pozycja.Oznacz_Jako_Kupione();
            lstZakupy.Items.Refresh();
        }

        private void btnWyczyscKupione_Click(object sender, RoutedEventArgs e)
        {
            lista_zakupow.Usun_Kupione();
            lstZakupy.Items.Refresh();
        }

        // ---------- kategorie ----------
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