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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        private List<Products> products = Core.Context.Products.ToList();
        public CatalogPage()
        {
            InitializeComponent();
            ProductList.ItemsSource = products;

            if (Core.user != null)
            {
                FioTB.Text += $"{Core.user.FullName}!";
                if (Core.user.RoleID == 1 || Core.user.RoleID == 2)
                {
                    OrderBTN.Visibility = Visibility.Visible;
                    SearchPanel.Visibility = Visibility.Visible;
                }
                if (Core.user.RoleID == 1)
                {
                    AddBTN.Visibility = Visibility.Visible;
                }
            }

            else
            {
                FioTB.Text += $"Гость!";
            }

        }

        private void ButtonLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            Search();
        }

        private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }

        private void FilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }

        private void AddBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProdRedactPage());
        }

        private void OrderBTN_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void ProductList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (Core.user == null || Core.user.RoleID == 3 || Core.user.RoleID == 2)
            {
                MessageBox.Show("Нет прав");
            }
            else
            {
                NavigationService.Navigate(new ProdRedactPage(ProductList.SelectedItem as Products));
            }
        }

        /// <summary>
        /// Является одним большим методом по поиску, фильтрации и сортировке товаров, который вызывается через другие методы на этот функционал
        /// </summary>
        private void Search()
        {
            List<Products> FilterProd = Core.Context.Products.ToList();

            if (!string.IsNullOrEmpty(SearchTB.Text))
            {
                FilterProd = FilterProd.Where(p => p.Types.TypeName.ToLower().Contains(SearchTB.Text.ToLower())
                || p.Suppliers.Name.ToLower().Contains(SearchTB.Text.ToLower())
                || p.Manufacturers.Name.ToLower().Contains(SearchTB.Text.ToLower())
                || p.Categories.Name.ToLower().Contains(SearchTB.Text.ToLower())
                || p.Description.ToLower().Contains(SearchTB.Text.ToLower())).ToList();
            }

            if (FilterCB.SelectedItem is ComboBoxItem filtItem && filtItem.Tag != null)
            {
                string tag = filtItem.Tag.ToString();

                switch (tag)
                {
                    case "Low":
                        FilterProd = FilterProd.Where(p => p.Discount > 0 && p.Discount < 12).ToList();
                        break;
                    case "Mid":
                        FilterProd = FilterProd.Where(p => p.Discount >= 12 && p.Discount < 19).ToList();
                        break;
                    case "High":
                        FilterProd = FilterProd.Where(p => p.Discount >= 19).ToList();
                        break;
                }

            }

            if (SortCB.SelectedItem is ComboBoxItem sortItem && sortItem.Tag != null)
            {
                string tagg = sortItem.Tag.ToString();

                switch (tagg)
                {
                    case "PriceAsc":
                        FilterProd = FilterProd.OrderBy(p => p.Price).ToList();
                        break;
                    case "PriceDesc":
                        FilterProd = FilterProd.OrderByDescending(p => p.Price).ToList();
                        break;
                    case "DiscountAsc":
                        FilterProd = FilterProd.OrderBy(p => p.Discount).ToList();
                        break;
                    case "DiscountDesc":
                        FilterProd = FilterProd.OrderByDescending(p => p.Discount).ToList();
                        break;
                    case "AmountAsc":
                        FilterProd = FilterProd.OrderBy(p => p.Amount).ToList();
                        break;
                    case "AmountDesc":
                        FilterProd = FilterProd.OrderByDescending(p => p.Amount).ToList();
                        break;
                }


            }

            ProductList.ItemsSource = FilterProd;
        }
    }
}
