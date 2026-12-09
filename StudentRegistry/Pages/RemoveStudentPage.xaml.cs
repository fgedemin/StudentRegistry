using StudentRegistry.Helpers;
using StudentRegistry.Models;
using System.Windows;
using System.Windows.Controls;

namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for RemoveStudentPage.xaml
    /// </summary>
    public partial class RemoveStudentPage : Page
    {
        public RemoveStudentPage()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }

        private void ConfirmDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.DeleteStudent(PersonIDTextBox.Text);

            switch (result)
            {
                case OkResult:
                    MessageBox.Show(result.Value.ToString(), "Delete Student");
                    App.Shell.MainFrame.GoBack();
                    break;

                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "An Error Occured");
                    break;
            }
        }
    }
}
