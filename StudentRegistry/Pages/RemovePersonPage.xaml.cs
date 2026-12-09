using StudentRegistry.Helpers;
using StudentRegistry.Models;
using System.Windows;
using System.Windows.Controls;

namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for RemovePersonPage.xaml
    /// </summary>
    public partial class RemovePersonPage : Page
    {

        public RemovePersonPage()
        {
            InitializeComponent();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }

        private void ConfirmDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.DeletePerson(PersonIDTextBox.Text);

            switch (result)
            {
                case OkResult:
                    MessageBox.Show(result.Value.ToString(), "Delete Person");
                    App.Shell.MainFrame.GoBack();
                    break;

                case ErrorResult:
                    MessageBox.Show(result.Value.ToString(), "An Error Occured");
                    break;
            }
        }
    }
}
