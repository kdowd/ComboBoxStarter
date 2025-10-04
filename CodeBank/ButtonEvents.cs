using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ComboBoxStarter
{
    public partial class MainWindow
    {
        private void onPeachyClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Peachy");
        }

        public struct City
        {
            public int ID { get; set; }
            public string Name { get; set; }
        }


        private void coded()
        {

            List<City> list = new List<City>();
            list.Add(new City { ID = 1, Name = "City1" });
            list.Add(new City { ID = 2, Name = "City2" });
            list.Add(new City { ID = 3, Name = "City3" });
            UserFruit.ItemsSource = list;
            UserFruit.SelectedIndex = 0;
        }


    }
}
