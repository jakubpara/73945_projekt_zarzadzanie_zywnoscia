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
        public MainWindow()
        {
            InitializeComponent();

            //trzeba dodać obsługę wyjątków z try i catch w pliku z baza danych
            //trzeba dodać obsługę wyjątków z try i catch w pliku z widokiem
            //pamietaj że baza danych to jedno ale masz 2 metody do każdego miejsca, które w praktyce rozrózniaja i uzuasadniają czemu są +4 klasy
            //żeby okna głownegoi gui nie dało sie całkiem zwinąć
            //jeszcze można gdzieś liste zakupów ogarnąć ze pobierasz z bazy danie i patrzysz na składniki porównujesz jak nie ma to brać ale sprawdzic czy jest warunek ze duze litery sie nie licza
            //zrobić w klasach kategoria katalog kategori i i jedzeniu  przy wszystkich metodach odwołanie do bazy danych żeby nie trzeba było w mainwindow.cs robić tego samego
            //chcesz coś ugotować i patrzysz ile masz czegoś ale sie okazuje za masz za mało ale realnie masz wiecej bo masz 2 wpisy tego samego ale z inną data i trzeba to jakoś połączyc
            //pamietać że na początku w pliku głownym wywołać trzeba static metody z bazy danych zeby sie tabele potworzyły
            //jak bedzie kategory repository i miejdce repository to stworzyć funkcje żeby pobierało id bo do jedzenia sie przyda
        
        
        }
    }
}