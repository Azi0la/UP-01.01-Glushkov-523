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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private List<Users> users = Core.Context.Users.ToList();
        public AuthPage()
        {
            InitializeComponent();

        }

        private void LoginTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTB.Text) || string.IsNullOrEmpty(PassTB.Text))
            {
                AuthBTN.IsEnabled = false;
            }
            else
            {
                AuthBTN.IsEnabled = true;
            }
        }

        private void AuthBTN_Click(object sender, RoutedEventArgs e)
        {
            if (users.FirstOrDefault(p => p.Login == LoginTB.Text && p.Password == PassTB.Text) != null)
            {
                Core.user = users.FirstOrDefault(p => p.Login == LoginTB.Text && p.Password == PassTB.Text);
                MessageBox.Show("Вход выполнен!");
                NavigationService.Navigate(new CatalogPage());
            }
            else
            {
                MessageBox.Show("Неправильный логин или пароль");
            }
        }

        private void GuestBTN_Click(object sender, RoutedEventArgs e)
        {
            Core.user = null;
            MessageBox.Show("Произведен гостевой вход");
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
