using StudentRegistry.Entities;
using StudentRegistry.Helpers;
using StudentRegistry.Models;
using System.Windows;
using System.Windows.Controls;


namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for EditPersonPage.xaml
    /// </summary>
    public partial class EditPersonPage : Page
    {

        public EditPersonPage()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.EditPerson(PersonIDTextBox.Text, LastNameTextBox.Text, FirstNameTextBox.Text, MiddleNameTextBox.Text);

            switch (result)
            {
                case OkResult:
                    MessageBox.Show(result.Value.ToString(), "Edit Person");
                    App.Shell.MainFrame.GoBack();
                    break;

                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "An Error Occured");
                    break;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.ViewPerson(PersonIDTextBox.Text);

            switch (result)
            {
                case OkResult:
                    var person = (Person)result.Value;

                    FirstNameTextBox.Text = person.GivenName;
                    LastNameTextBox.Text = person.LastName;
                    MiddleNameTextBox.Text = person.MiddleName;
                    break;

                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "Load Person Data");
                    break;
            }
        }
    }
}
