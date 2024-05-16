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
            Listele();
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
            YillikToplam yillikRapor= new YillikToplam();
            yillikRapor.Show();
            this.Close();
        }
        private void BtnKasa_Click(object sender, RoutedEventArgs e)
        {
            KasaDurum kasaDurum = new KasaDurum();
            kasaDurum.Show();
            this.Close();
        }
        private void Listele()
        {
            var DaireNo = Db.Context.Aidatlar.Include(i=>i.Daire).ToList();
            DgDaireler.ItemsSource = DaireNo;
        }

        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {

            Aidat? seçiliDaire = (Aidat)DgDaireler.SelectedItem;
            if (seçiliDaire != null)
            {
                var cevap = MessageBox.Show("Seçili Daire silinecek. Devam edilsin mi?", "Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (cevap == MessageBoxResult.Yes)
                {
                    try
                    {
                        Db.Context.Aidatlar.Remove(seçiliDaire);
                        Db.Context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    Listele();
                }
            }
        }
        private void BtnGüncelle_Click(object sender, RoutedEventArgs e)
        {
            Aidat? seçiliDaire = (Aidat)DgDaireler.SelectedItem;
            if(seçiliDaire!=null)
            {
                var model = Db.Context.Aidatlar.Where(w => w.DaireId == seçiliDaire.Id).FirstOrDefault();
                if (model != null)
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
            else if (DgDaireler.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir öğe seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


        }


        private void Window_Initialized(object sender, EventArgs e)
        {
            var DgList = Db.Context.Aidatlar.Include(i => i.Daire).ToList();
            if (DgList.Count > 0)
                DgDaireler.ItemsSource = Db.Context.Aidatlar.Include(i => i.Daire).ToList();
            else DgDaireler.ItemsSource = null;
        }
    }
}