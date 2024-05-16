using projem_12c_513.Models;
using System.Windows;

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
