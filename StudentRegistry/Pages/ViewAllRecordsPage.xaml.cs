using StudentRegistry.Entities;
using StudentRegistry.Helpers;
using StudentRegistry.Models;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for ViewAllRecordsPage.xaml
    /// </summary>
    public partial class ViewAllRecordsPage : Page
    {

        public ViewAllRecordsPage()
        {
            InitializeComponent();
        }

        private void GoBackButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var result = DataAccessHelper.ViewStudentDetails(null, null);

            switch (result)
            {
                case OkResult:
                    RecordsListView.ItemsSource = (List<PersonStudentDetails>)result.Value;
                    break;
            }
        }
    }
}
