using Microsoft.EntityFrameworkCore;
using projem_12c_513.Models;
using projem_12c_513.View;
using System.Windows;
using System.Windows.Controls;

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

        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
        }
        private void BtnGüncelle_Click(object sender, RoutedEventArgs e)
        {
            Aidat? seçiliDaire = (Aidat)DgDaireler.SelectedItem;
            var model = Db.Context.Aidatlar.Where(w => w.DaireId == seçiliDaire.Id).FirstOrDefault();
            if (model != null && seçiliDaire != null)
            {
                model.Ocak = seçiliDaire.Ocak;
                model.Subat = seçiliDaire.Subat;
                model.Mart = seçiliDaire.Mart;
                model.Nisan = seçiliDaire.Nisan;
                model.Mayis = seçiliDaire.Mayis;
                model.Haziran = seçiliDaire.Haziran;
                model.Temmuz = seçiliDaire.Temmuz;
                model.Agustos = seçiliDaire.Agustos;
                model.Eylul = seçiliDaire.Eylul;
                model.Ekim = seçiliDaire.Ekim;
                model.Kasim = seçiliDaire.Kasim;
                model.Aralik = seçiliDaire.Aralik;
                Db.Context.Update(model);
                Db.Context.SaveChanges();
            }


        }

        private void DgAidatlar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Aidat? seçiliDaire = (Aidat)DgDaireler.SelectedItem;
            if (seçiliDaire is not null)
                CbDaireNo.Text = seçiliDaire.Daire.DaireNumarasi.ToString();
        }

        private void Window_Initialized(object sender, EventArgs e)
        {
            var model = Db.Context.Daire.ToList();
            foreach (var item in model)
                CbDaireNo.Items.Add(item.DaireNumarasi);
            var DgList = Db.Context.Aidatlar.Include(i => i.Daire).ToList();
            if (DgList.Count > 0)
                DgDaireler.ItemsSource = Db.Context.Aidatlar.Include(i => i.Daire).ToList();
            else DgDaireler.ItemsSource = null;
        }
    }
}