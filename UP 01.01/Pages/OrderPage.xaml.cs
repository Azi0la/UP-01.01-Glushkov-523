using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP_01._01.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        private List<Orders> orders = Core.Context.Orders.ToList();
        public OrderPage()
        {
            InitializeComponent();
            OrderList.ItemsSource = orders;
        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }

        private void CreateBTN_Click(object sender, RoutedEventArgs e)
        {
            if (Core.user.RoleID == 2)
            {
                MessageBox.Show("Нет прав");
            }
            else
            {
                NavigationService.Navigate(new OrderRedactPage());
            }
        }

        private void OrderList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Core.user.RoleID == 2)
            {
                MessageBox.Show("Нет прав");
            }
            else
            {
                NavigationService.Navigate(new OrderRedactPage(OrderList.SelectedItem as Orders));
            }
        }
    }
}
