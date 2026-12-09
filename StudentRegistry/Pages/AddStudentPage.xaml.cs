using StudentRegistry.Entities;
using StudentRegistry.Helpers;
using StudentRegistry.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for AddStudentPage.xaml
    /// </summary>
    public partial class AddStudentPage : Page
    {

        public AddStudentPage()
        {
            InitializeComponent();
        }

        public ObservableCollection<Program> Programs { get; private set; } = null!;

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.ViewAllPrograms();

            ProgramComboBox.DisplayMemberPath = "Description";
            ProgramComboBox.SelectedValuePath = "ID";

            if (result is OkResult)
                ProgramComboBox.ItemsSource = (List<Program>)result.Value;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.AddStudent(PersonIDTextBox.Text, (int?)ProgramComboBox.SelectedValue, YearTextBox.Text, StudentNumberTextBox.Text);


            switch (result)
            {
                case OkResult:
                    MessageBox.Show(result.Value.ToString(), "Add Student");
                    App.Shell.MainFrame.GoBack();
                    break;
                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "An Error Occured");
                    break;
            }
        }


    }
}