using System.Data.Common;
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
using projem_12c_513.Models;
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
            this.Close();
        }
        private void BtnGelirGider_Click(object sender, RoutedEventArgs e)
        {
            GelirGiderTablosu gelirGiderTablosu = new GelirGiderTablosu();
            gelirGiderTablosu.Show();
            this.Close();
        }
        private void BtnYıllık_Click(object sender, RoutedEventArgs e)
        {

        }
        private void BtnKasa_Click(object sender, RoutedEventArgs e)
        {
  
        }

        private void BtnYeni_Click(object sender, RoutedEventArgs e)
        {
        }
        private void BtnEkle_Click(object sender, RoutedEventArgs e)
        {
        }
        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
        }
        private void BtnGüncelle_Click(object sender, RoutedEventArgs e)
        {
        }

        private void DgAidatlar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void Window_Initialized(object sender, EventArgs e)
        {
            var model = Db.Context.Daire.ToList();
            foreach (var item in model)
                CbDaireNo.Items.Add(item.DaireNumarasi);
            DgDaireler.ItemsSource = model;
        }
    }
}