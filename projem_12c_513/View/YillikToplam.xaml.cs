using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using projem_12c_513.Models;

namespace projem_12c_513.View
{
    /// <summary>
    /// Interaction logic for YillikToplam.xaml
    /// </summary>
    public partial class YillikToplam : Window
    {
        public YillikToplam()
        {
            InitializeComponent();
        }
        double total1;
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        private void Window_Initialized(object sender, EventArgs e)
        {
            var model = Db.Context.GelirGiderler.ToList();
            if (model != null)
            {   
                DgGelirGider.ItemsSource = model;
            }
        }

        private void BtnToplam_Click(object sender, RoutedEventArgs e)
        {
            var model = Db.Context.GelirGiderler.ToList();
            int gelir=0, gider=0;
            foreach (var item in model)
            {
                gelir += item.Gelir;
                gider += item.Gider;
            }
                label.Content = $"Toplam gelir : {gelir} \nToplam gider : {gider}";

        }
    }
}
