using projem_12c_513.Models;
using System.Windows;
using System.Windows.Controls;

namespace projem_12c_513.View
{
    /// <summary>
    /// Interaction logic for DaireTablosu.xaml
    /// </summary>
    public partial class DaireTablosu : Window
    {
        public DaireTablosu()
        {
            InitializeComponent();
            Listele();
        }
        private void Listele()
        {
            var DaireNo = Db.Context.Daire.ToList();
            DgDaireler.ItemsSource = DaireNo;
        }
        private void BtnEkle_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TbDaireNo.Text))
            {
                MessageBox.Show("Lütfen bir Daire No yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(TbOturanAdi.Text))
            {
                MessageBox.Show("Lütfen bir Oturan Adı yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

                Daire daire = new Daire()
            {
                DaireNumarasi = int.Parse(TbDaireNo.Text),
                OturanAdi = TbOturanAdi.Text,
                KayıtTarih=KayıtTarihi.SelectedDate.Value,
            };
            Db.Context.Daire.Add(daire);
            Db.Context.SaveChanges();
            Aidat aidat = new Aidat()
            {
                DaireId = daire.Id,
                Ocak=false,
                Subat = false,
                Mart = false,
                Nisan = false,
                Mayis = false,
                Haziran = false,
                Temmuz = false,
                Agustos = false,
                Eylul = false,
                Ekim = false,
                Kasim = false,
                Aralik = false
            };

            try
            {
                Db.Context.Aidatlar.Add(aidat);
                Db.Context.SaveChanges();
                Listele();
                Temizle();
            }
            catch
            {
                Db.Context.Daire.Remove(daire);
                MessageBox.Show("Kayıt sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
            Daire? seçiliDaire = (Daire)DgDaireler.SelectedItem;
            if (seçiliDaire != null)
            {
                var cevap = MessageBox.Show("Seçili Daire silinecek. Devam edilsin mi?", "Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (cevap == MessageBoxResult.Yes)
                {
                    try
                    {
                        Db.Context.Daire.Remove(seçiliDaire);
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
            Daire? seçiliDaire = (Daire)DgDaireler.SelectedItem;
            var model = Db.Context.Daire.Where(w => w.Id == seçiliDaire.Id).FirstOrDefault();
            if (seçiliDaire != null)
            {
                if (string.IsNullOrWhiteSpace(TbDaireNo.Text))
                {
                    MessageBox.Show("Lütfen bir Daire numarasını yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else if (string.IsNullOrWhiteSpace(TbOturanAdi.Text))
                {
                    MessageBox.Show("Lütfen bir Oturan Adını yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                model.DaireNumarasi = int.Parse(TbDaireNo.Text);
                model.OturanAdi = TbOturanAdi.Text;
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
            TbDaireNo.Clear();
            KayıtTarihi.Text="";
            TbOturanAdi.Clear();
            TbDaireNo.Focus();
        }

        private void DgDaireler_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Daire? seçiliDaire = (Daire)DgDaireler.SelectedItem;
            if (seçiliDaire is not null)
            {
                TbOturanAdi.Text = seçiliDaire.OturanAdi;
                KayıtTarihi.Text = seçiliDaire.KayıtTarih.ToShortDateString();
                TbDaireNo.Text = seçiliDaire.DaireNumarasi.ToString();
            }
        }

        private void BtnYeni_Click(object sender, RoutedEventArgs e)
        {
            DgDaireler.SelectedItem = null;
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
