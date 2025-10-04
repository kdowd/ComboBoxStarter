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
            blue.Visibility = Visibility.Visible;


        }

        private void OnEmployeeSelected(object sender, RoutedEventArgs e)
        {
            ComboBox temp = (ComboBox)sender;

            string userChoice = ((ComboBoxItem)temp.SelectedItem).Content.ToString() ?? "";
            userChoice = userChoice.ToLower();
            if (userChoice.Count() > 0)
            {


                if (userChoice != null)

                {
                    switch (userChoice)

                    {

                        case "dave":

                            MessageBox.Show($"{userChoice}");

                            updateImageSlot("red.png");

                            break;

                        case "phil":

                            MessageBox.Show($"{userChoice}");

                            updateImageSlot("green.png");

                            break;

                        case "valerie":

                            MessageBox.Show($"{userChoice}");

                            updateImageSlot("blue.png");

                            break;

                    }



                }
            }

        }

        private void OnMainLoaded(object sender, RoutedEventArgs e)
        {

        }
    }
}