using _73945_projekt_zarzadzanie_zywnoscia.Klasy;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _73945_projekt_zarzadzanie_zywnoscia
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Katalog_Kategorii katalog;
        private readonly List<Sposob_Przechowywania> miejsca;
        private readonly Dodaj_Jedzenie_use_case dodaj;

        public MainWindow()
        {
            InitializeComponent();

        //    // KOLEJNOŚĆ MA ZNACZENIE: najpierw baza, potem wszystko, co z niej czyta
        //    BazaDanych.InitializeDatabase();

        //    katalog = new Katalog_Kategorii(new Kategorie_Repozytorium());
        //    var jedzenie_repo = new Jedzenie_Repozytorium();
        //    miejsca = new Miejsca_Repozytorium(jedzenie_repo).Wczytaj_Miejsca(katalog);
        //    dodaj = new Dodaj_Jedzenie_Przypadek_Uzycia(jedzenie_repo);

        //    cmbKategoria.ItemsSource = katalog.Kategorie;
        //    cmbMiejsce.ItemsSource = miejsca;
        //}

        //private void btnDodaj_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (cmbKategoria.SelectedItem is not Kategoria_Jedzenia kategoria ||
        //            cmbMiejsce.SelectedItem is not Sposob_Przechowywania miejsce)
        //        {
        //            MessageBox.Show("Wybierz kategorię i miejsce przechowywania.");
        //            return;
        //        }

        //        // przecinek i kropka w ilości obie działają
        //        if (!double.TryParse(txtIlosc.Text.Replace(',', '.'), NumberStyles.Float,
        //                             CultureInfo.InvariantCulture, out double ilosc))
        //        {
        //            MessageBox.Show("Ilość musi być liczbą.");
        //            return;
        //        }

        //        if (dpData.SelectedDate is not DateTime data)
        //        {
        //            MessageBox.Show("Wybierz datę ważności.");
        //            return;
        //        }

        //        // pole z dniami ostrzeżenia jest opcjonalne: puste = null
        //        int? dni = null;
        //        if (!string.IsNullOrWhiteSpace(txtDni.Text))
        //        {
        //            if (!int.TryParse(txtDni.Text, out int d))
        //            {
        //                MessageBox.Show("Liczba dni ostrzeżenia musi być liczbą całkowitą.");
        //                return;
        //            }
        //            dni = d;
        //        }

        //        // konstruktor sam waliduje (pusta nazwa, ujemna ilość...) i rzuca wyjątek
        //        var jedzenie = new Jedzenie(txtNazwa.Text, ilosc, cmbJednostka.Text, data, kategoria, dni);

        //        if (!dodaj.Wykonaj(jedzenie, miejsce))
        //        {
        //            var odp = MessageBox.Show(
        //                $"{miejsce.Nazwa_Sposobu_Przechowywania} raczej nie pasuje do tego produktu. Dodać mimo to?",
        //                "Ostrzeżenie", MessageBoxButton.YesNo);

        //            if (odp != MessageBoxResult.Yes) return;

        //            dodaj.Wykonaj(jedzenie, miejsce, mimo_ostrzezenia: true);
        //        }

        //        Wyczysc_Formularz();
        //    }
        //    catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        //    {
        //        MessageBox.Show(ex.Message);   // komunikaty z walidacji w klasach
        //    }
        //}

        //private void Wyczysc_Formularz()
        //{
        //    txtNazwa.Clear();
        //    txtIlosc.Clear();
        //    txtDni.Clear();
        //    dpData.SelectedDate = null;
        //}

        //trzeba dodać obsługę wyjątków z try i catch w pliku z baza danych
        //trzeba dodać obsługę wyjątków z try i catch w pliku z widokiem
        //pamietaj że baza danych to jedno ale masz 2 metody do każdego miejsca, które w praktyce rozrózniaja i uzuasadniają czemu są +4 klasy
        //żeby okna głownegoi gui nie dało sie całkiem zwinąć
        //jeszcze można gdzieś liste zakupów ogarnąć ze pobierasz z bazy danie i patrzysz na składniki porównujesz jak nie ma to brać ale sprawdzic czy jest warunek ze duze litery sie nie licza
        //zrobić w klasach kategoria katalog kategori i i jedzeniu  przy wszystkich metodach odwołanie do bazy danych żeby nie trzeba było w mainwindow.cs robić tego samego
        //chcesz coś ugotować i patrzysz ile masz czegoś ale sie okazuje za masz za mało ale realnie masz wiecej bo masz 2 wpisy tego samego ale z inną data i trzeba to jakoś połączyc
        //pamietać że na początku w pliku głownym wywołać trzeba static metody z bazy danych zeby sie tabele potworzyły
        //jak bedzie kategory repository i miejdce repository to stworzyć funkcje żeby pobierało id bo do jedzenia sie przyda

        BazaDanych.InitializeDatabase();

            var katalog = new Katalog_Kategorii(new Kategorie_Repozytorium());
            var jedzenie_repo = new Jedzenie_Repozytorium();
            var miejsca = new Miejsca_Repozytorium(jedzenie_repo).Wczytaj_Miejsca(katalog);
        }
    }
}