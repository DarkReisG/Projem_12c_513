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
using projem_12c_513.View;

namespace projem_12c_513
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void BtnDaire_Click(object sender, RoutedEventArgs e)
        {
            DaireTablosu daireTablosu = new DaireTablosu();
            daireTablosu.Show();
        }
        private void BtnGelirGider_Click(object sender, RoutedEventArgs e)
        {
            GelirGiderTablosu gelirGiderTablosu = new GelirGiderTablosu();
            gelirGiderTablosu.Show();
        }
    }
}