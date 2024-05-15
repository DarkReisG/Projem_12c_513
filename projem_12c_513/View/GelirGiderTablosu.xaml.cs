using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using projem_12c_513.Models;

namespace projem_12c_513.View
{
    /// <summary>
    /// Interaction logic for GelirGiderTablosu.xaml
    /// </summary>
    public partial class GelirGiderTablosu : Window
    {
        public GelirGiderTablosu()
        {
            InitializeComponent();
            Listele();
        }
        private void Listele()
        {
            var GelirGiderler = Db.Context.GelirGiderler.ToList();
            DgGelirGider.ItemsSource = GelirGiderler;
        }
        private void BtnEkle_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbGelir.Text))
            {
                MessageBox.Show("Lütfen bir gelir yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(TbGider.Text))
            {
                MessageBox.Show("Lütfen bir gider yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            GelirGider gelirGider = new GelirGider()
            {
                Gelir = int.Parse(TbGelir.Text),
                Gider = int.Parse(TbGider.Text)
            };

            try
            {
                Db.Context.GelirGiderler.Add(gelirGider);
                Db.Context.SaveChanges();
                Listele();
                Temizle();
            }
            catch
            {
                Db.Context.GelirGiderler.Remove(gelirGider);
                MessageBox.Show("Kayıt sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
            GelirGider? seçiliGiderGelir = (GelirGider)DgGelirGider.SelectedItem;
            if (seçiliGiderGelir != null)
            {
                var cevap = MessageBox.Show("Seçili Daire silinecek. Devam edilsin mi?", "Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (cevap == MessageBoxResult.Yes)
                {
                    try
                    {
                        Db.Context.GelirGiderler.Remove(seçiliGiderGelir);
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
            GelirGider? seçiliGelirGider = (GelirGider)DgGelirGider.SelectedItem;
            var model = Db.Context.GelirGiderler.Where(w => w.Id == seçiliGelirGider.Id).FirstOrDefault();
            if (seçiliGelirGider != null)
            {
                if (string.IsNullOrWhiteSpace(TbGelir.Text))
                {
                    MessageBox.Show("Lütfen bir gelir yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else if (string.IsNullOrWhiteSpace(TbGider.Text))
                {
                    MessageBox.Show("Lütfen bir gider yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                model.Gelir = int.Parse(TbGelir.Text);
                model.Gider = int.Parse(TbGider.Text);
                try
                {
                    Db.Context.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme işlemi sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                Listele();
                Temizle();
            }
        }
        private void Temizle()
        {
            TbGelir.Clear();
            TbGider.Clear();
            TbGelir.Focus();
        }
        private void DgGelirGider_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GelirGider? seçiliGelirGider = (GelirGider)DgGelirGider.SelectedItem;
            if (seçiliGelirGider is not null)
            {
                TbGelir.Text = seçiliGelirGider.Gelir.ToString();
                TbGider.Text = seçiliGelirGider.Gider.ToString();
            }
        }

        private void BtnYeni_Click(object sender, RoutedEventArgs e)
        {
            DgGelirGider.SelectedItem = null;
            Temizle();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
