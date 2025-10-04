using Microsoft.Windows.Themes;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace ComboBoxStarter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();


        }

        private void updateImageSlot(string s = "")
        {


            // Ensure 'sp' is a StackPanel and iterate over its children using the Children property
            foreach (UIElement child in sp.Children)
            {
                child.Visibility = Visibility.Collapsed; // or Visibility.Hidden
            }

            if (s == "dave")
            {
                blue.Visibility = Visibility.Visible;
            }

            if (s == "jane")
            {
                green.Visibility = Visibility.Visible;
            }

            if (s == "valerie")
            {
                red.Visibility = Visibility.Visible;
            }

        }

        private void OnEmployeeSelected(object sender, RoutedEventArgs e)
        {
            ComboBox temp = (ComboBox)sender;

            string userChoice = ((ComboBoxItem)temp.SelectedItem).Content.ToString() ?? "";
            userChoice = userChoice.ToLower();
            //MessageBox.Show($"{userChoice}");
            if (userChoice.Count() > 0)
            {


                if (userChoice != null)

                {
                    updateImageSlot(userChoice);

                }
            }

        }

        private void OnMainLoaded(object sender, RoutedEventArgs e)
        {

        }
    }
}