using System;
using System.Collections.Generic;
using System.Data;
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
    /// Interaction logic for KasaDurum.xaml
    /// </summary>
    public partial class KasaDurum : Window
    {
        public KasaDurum()
        {
            InitializeComponent();
        }

        private void Window_Initialized(object sender, EventArgs e)
        {
            var model = Db.Context.GelirGiderler.FirstOrDefault();
            if (model != null)
            {
                TbKasa.Text = model.Gelir.ToString();
            }
        }

          private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
