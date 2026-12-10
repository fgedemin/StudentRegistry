using StudentRegistry.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace StudentRegistry
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        
        public static MainWindow Shell => (MainWindow)Current.MainWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            DataAccessHelper.Initialize();

            base.OnStartup(e);
        }
    }
}
