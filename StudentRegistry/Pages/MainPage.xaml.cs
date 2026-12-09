using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private readonly string personFilePath;
        private readonly string studentFilePath;

        public MainPage()
        {
            InitializeComponent();

            personFilePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Data", "persons.txt");
            studentFilePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Data", "students.txt");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void AddPerson_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new AddPersonPage());
        }

        private void EditPerson_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new EditPersonPage());
        }

        private void DeletePerson_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new RemovePersonPage());
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new AddStudentPage());
        }

        private void EditStudent_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new EditStudentPage());
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new RemoveStudentPage());

        }

        private void ViewAllRecords_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new ViewAllRecordsPage());
        }

        private void ViewSpecificRecord_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.Navigate(new ViewSpecificRecordsPage());
        }
    }
}
