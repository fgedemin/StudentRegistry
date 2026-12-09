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
    /// Interaction logic for EditStudentPage.xaml
    /// </summary>
    public partial class EditStudentPage : Page
    {

        public EditStudentPage()
        {
            InitializeComponent();
        }

        public ObservableCollection<Program> Programs { get; private set; } = null!;

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }


        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.EditStudent(PersonIDTextBox.Text, (int?)ProgramComboBox.SelectedValue, YearTextBox.Text, StudentNumberTextBox.Text);

            switch (result)
            {
                case OkResult:
                    MessageBox.Show(result.Value.ToString(), "Edit Student");
                    App.Shell.MainFrame.GoBack();
                    break;

                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "An Error Occured");
                    break;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.ViewStudent(PersonIDTextBox.Text);

            switch (result)
            {
                case OkResult:
                    var student = (Student)result.Value;

                    YearTextBox.Text = student.Year.ToString();
                    StudentNumberTextBox.Text = student.Number.ToString();
                    ProgramComboBox.SelectedValue = student.ProgramID;
                    break;

                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "Load Student Data");
                    break;
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.ViewAllPrograms();

            ProgramComboBox.DisplayMemberPath = "Description";
            ProgramComboBox.SelectedValuePath = "ID";

            if (result is OkResult)
                ProgramComboBox.ItemsSource = (List<Program>)result.Value;
        }
    }
}
