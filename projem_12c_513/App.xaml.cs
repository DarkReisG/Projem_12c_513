using System.Configuration;
using System.Data;
using System.Windows;
using projem_12c_513.Models;

namespace projem_12c_513
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            Db.Initialize();
        }
    }

}
