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
            string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "StudentData");

            if (Directory.Exists(folderPath) is false)
                Directory.CreateDirectory(folderPath);

            if (File.Exists(Path.Combine(folderPath, "person_seq.txt")) is false)
                File.WriteAllText(Path.Combine(folderPath, "person_seq.txt"), "1");

            if (File.Exists(Path.Combine(folderPath, "persons.txt")) is false)
                File.Create(Path.Combine(folderPath, "persons.txt"));

            if (File.Exists(Path.Combine(folderPath, "students.txt")) is false)
                File.Create(Path.Combine(folderPath, "students.txt"));

            base.OnStartup(e);
        }
    }
}
