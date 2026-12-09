using StudentRegistry.Entities;
using StudentRegistry.Helpers;
using StudentRegistry.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace StudentRegistry.Pages
{
    /// <summary>
    /// Interaction logic for ViewSpecificRecordsPage.xaml
    /// </summary>
    public partial class ViewSpecificRecordsPage : Page
    {
        public ViewSpecificRecordsPage()
        {
            InitializeComponent();
        }

        private void GoBackButton_Click(object sender, RoutedEventArgs e)
        {
            App.Shell.MainFrame.GoBack();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            IResult result = null!;

            if (SearchByIDRadioButton.IsChecked is true)
                result = DataAccessHelper.ViewStudentDetails(null, SearchTextBox.Text.Trim());
            else if (SearchByStudentNumberRadioButton.IsChecked is true)
                result = DataAccessHelper.ViewStudentDetails(SearchTextBox.Text.Trim(), null);

            switch (result)
            {
                case OkResult:
                    var student = ((List<PersonStudentDetails>)result.Value).FirstOrDefault();

                    if (student != null)
                    {
                        ResultsPanel.Visibility = Visibility.Visible;
                        StudentNumberPanel.Visibility = student.HasStudentInfo ? Visibility.Visible : Visibility.Collapsed;
                        ProgYearPanel.Visibility = student.HasStudentInfo ? Visibility.Visible : Visibility.Collapsed;

                        PersonIDTextBlock.Text = student.PersonID.ToString();
                        StudentNameTextBlock.Text = student.Name;
                        StudentNumberTextBlock.Text = student.StudentNumber;
                        ProgYearTextBlock.Text = student.ProgYear;
                    }
                    else
                    {
                        ResultsPanel.Visibility = Visibility.Collapsed;
                    }

                    break;
                case ErrorResult:
                    ResultsPanel.Visibility = Visibility.Collapsed;
                    MessageBox.Show(result.Value.ToString(), "An Error Occured");
                    break;
            }
        }
    }
}
