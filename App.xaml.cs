using System.Configuration;
using System.Data;
using System.Windows;

namespace _73945_projekt_zarzadzanie_zywnoscia
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e) // zabezpieczenie żeby sie nie wysypało w razie błedu
        {
            base.OnStartup(e);

            DispatcherUnhandledException += (s, ex) =>
            {
                MessageBox.Show($"Wystąpił nieoczekiwany błąd:\n{ex.Exception.Message}",
                                "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                ex.Handled = true;   
            };
        }
    }

}
