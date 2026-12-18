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
    /// Логика взаимодействия для OrderRedactPage.xaml
    /// </summary>
    public partial class OrderRedactPage : Page
    {
        Orders order;
        public static List<Statuses> statuses = Core.Context.Statuses.ToList();
        public static List<OrderProducts> ordprods = Core.Context.OrderProducts.ToList();
        public static List<PVZs> pvzs = Core.Context.PVZs.ToList();
        public OrderRedactPage(Orders _order = null)
        {
            InitializeComponent();
            order = _order;
            DataContext = order;
            if (order != null)
            {
                ArticuleTB.Text = order.Articule;
                StatusCB.SelectedItem = order.Statuses.Name;
                PvzCB.SelectedItem = order.PVZs.Address;
                OrdDateTB.Text = order.OrderDate.ToString();
                ReciveDateTB.Text = order.DeliveryDate.ToString();
            }
            else
            {
                order = new Orders();
            }
            DataContext = order;
            PvzCB.ItemsSource = pvzs.Select(s => s.Address);
            StatusCB.ItemsSource = statuses.Select(s => s.Name);

        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        private void SaveBTN_Click(object sender, RoutedEventArgs e)
        {

            bool sp = DateTime.TryParse(OrdDateTB.Text, out DateTime resu);
            bool sd = DateTime.TryParse(ReciveDateTB.Text, out DateTime res); ;

            if (sp == false || sd == false)
            {
                MessageBox.Show("Вводите даты в формате 'дд.мм.гггг'");
                return;
            }

            if (res < resu)
            {
                MessageBox.Show("Дата получения не может быть раньше заказа");
                return;
            }

            order.Articule = ArticuleTB.Text;
            order.Statuses = Core.Context.Statuses.Where(s => s.Name == StatusCB.SelectedItem).FirstOrDefault();
            order.PVZs = Core.Context.PVZs.Where(s => s.Address == PvzCB.SelectedItem).FirstOrDefault();
            order.OrderDate = DateTime.Parse(OrdDateTB.Text);
            order.DeliveryDate = DateTime.Parse(ReciveDateTB.Text);


            order.UserID = Core.user.ID;
            if (order.ID == 0)
            {
                Core.Context.Orders.Add(order);
            }

            Core.Context.SaveChanges();
            MessageBox.Show("Заказ сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.Navigate(new OrderPage());
        }

        private void DelBTN_Click(object sender, RoutedEventArgs e)
        {
            if (order.ID == 0) return;
            if (MessageBox.Show("Удалить этот заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                foreach (var item in ordprods)
                {
                    if (item.OrderID == order.ID) Core.Context.OrderProducts.Remove(item);
                }
                Core.Context.Orders.Remove(order);
                Core.Context.SaveChanges();
                NavigationService.Navigate(new OrderPage());
            }
        }
    }
}
