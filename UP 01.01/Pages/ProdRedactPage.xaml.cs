using System;
using System.Collections.Generic;
using System.IO;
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
using WSUniversalLib;

namespace UP_01._01.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProdRedactPage.xaml
    /// </summary>
    public partial class ProdRedactPage : Page
    {
        Products prod;
        public static List<Categories> categories = Core.Context.Categories.ToList();
        public static List<Suppliers> suppliers = Core.Context.Suppliers.ToList();
        public static List<Manufacturers> manufacturers = Core.Context.Manufacturers.ToList();
        public static List<OrderProducts> orderProds = Core.Context.OrderProducts.ToList();
        public static List<Types> types = Core.Context.Types.ToList();
        public static List<ProductSizes> prodsize = Core.Context.ProductSizes.ToList();
        public static List<Sizes> size = Core.Context.Sizes.ToList();



        public ProdRedactPage(Products _prod = null)
        {
            InitializeComponent();
            prod = _prod;
            DataContext = prod;
            if (prod != null)
            {
                string imagePath = System.IO.Path.Combine(Environment.CurrentDirectory, "Images", prod.IsPicEnabled);
                if (File.Exists(imagePath))
                {
                    AvatarImage.Source = new BitmapImage(new Uri(imagePath));
                }
                IdTB.Text = prod.ID.ToString();
                NameCB.SelectedItem = prod.Types.TypeName;
                UnitTB.Text = prod.MeasurementUnit;
                PriceTB.Text = prod.Price.ToString();
                SuppCB.SelectedItem = prod.Suppliers.Name;
                ManufactCB.SelectedItem = prod.Manufacturers.Name;
                CategoryCB.SelectedItem = prod.Categories.Name;
                DiscTB.Text = prod.Discount.ToString();
                DescTB.Text = prod.Description;
            }
            else
            {
                prod = new Products();
            }
            DataContext = prod;
            CategoryCB.ItemsSource = categories.Select(s => s.Name);
            ManufactCB.ItemsSource = manufacturers.Select(s => s.Name);
            SuppCB.ItemsSource = suppliers.Select(s => s.Name);
            NameCB.ItemsSource = types.Select(s => s.TypeName);
            SizeCB.ItemsSource = size.Select(s => s.Size);

        }

        private void BackBTN_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }



        /// <summary>
        /// После проверки на положительность цены, скидки, и кол-ва товаров, сохраняет данные в базу данных. Стандартная процедура
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveBTN_Click(object sender, RoutedEventArgs e)
        {
            if (!float.TryParse(PriceTB.Text, out float price) || price <= 0)
            {
                MessageBox.Show("Введите корректную положительную цену!");
                return;
            }
            if (!int.TryParse(DiscTB.Text, out int discount) || discount < 0 || discount >= 100)
            {
                MessageBox.Show("Введите корректную скидку (от 0 до 99)!");
                return;
            }
            if (!int.TryParse(AmountTB.Text, out int amount) || amount < 0)
            {
                MessageBox.Show("Введите корректное количество товаров (не отрицательное)!");
                return;
            }

            prod.Types = Core.Context.Types.Where(s => s.TypeName == NameCB.SelectedItem).FirstOrDefault();
            prod.MeasurementUnit = UnitTB.Text;
            prod.Price = price;
            prod.Suppliers = Core.Context.Suppliers.Where(s => s.Name == SuppCB.SelectedItem).FirstOrDefault();
            prod.Manufacturers = Core.Context.Manufacturers.Where(s => s.Name == ManufactCB.SelectedItem).FirstOrDefault();
            prod.Categories = Core.Context.Categories.Where(s => s.Name == CategoryCB.SelectedItem).FirstOrDefault();
            prod.Discount = discount;
            prod.Description = DescTB.Text;

            if (prod.ID == 0)
            {
                Core.Context.Products.Add(prod);
            }
            Core.Context.SaveChanges();

            if (SizeCB.SelectedItem != null && double.TryParse(SizeCB.SelectedItem.ToString(), out double selectedSize))
            {
                var sizeObj = size.FirstOrDefault(s => s.Size == selectedSize);
                if (sizeObj != null)
                {
                    var prodSize = prodsize.FirstOrDefault(p => p.ProductID == prod.ID && p.SizeID == sizeObj.ID);

                    if (prodSize != null)
                    {
                        prodSize.Amount = amount;
                    }
                    else
                    {
                        var newProdSize = new ProductSizes
                        {
                            ProductID = prod.ID,
                            SizeID = sizeObj.ID,
                            Amount = amount
                        };
                        Core.Context.ProductSizes.Add(newProdSize);
                    }
                }
            }

            Core.Context.SaveChanges();

            MessageBox.Show("Товар сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.Navigate(new CatalogPage());

        }

        private void DelBTN_Click(object sender, RoutedEventArgs e)
        {
            if (prod.ID == 0) return;
            if (MessageBox.Show("Удалить этот товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (Core.Context.OrderProducts.Any(w => w.ProductID == prod.ID))
                {
                    MessageBox.Show("Нельзя удалить товар, так как он находится в заказе");
                }
                else
                {
                    var relatedSizes = Core.Context.ProductSizes
           .Where(p => p.ProductID == prod.ID)
           .ToList();

                    Core.Context.ProductSizes.RemoveRange(relatedSizes);

                    Core.Context.Products.Remove(prod);

                    Core.Context.SaveChanges();

                    MessageBox.Show(
                        "Товар успешно удалён!",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                }
                NavigationService.Navigate(new CatalogPage());
            }
        }

        /// <summary>
        /// Метод открывает проводник и позволяет загружать в папку /bin/debug/Images необходимые фотки
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PicBTN_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() == true)
            {
                string fileName = System.IO.Path.GetFileName(dlg.FileName);
                string targetDir = System.IO.Path.Combine(Environment.CurrentDirectory, "Images");
                string targetPath = System.IO.Path.Combine(targetDir, fileName);

                Directory.CreateDirectory(targetDir);
                File.Copy(dlg.FileName, targetPath, true);

                prod.Photo = fileName;
                AvatarImage.Source = new BitmapImage(new Uri(targetPath));
            }
        }

        private void SizeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SizeCB.SelectedItem == null) return;

            if (double.TryParse(SizeCB.SelectedItem.ToString(), out double siz))
            {
                var sizeObj = size.FirstOrDefault(s => s.Size == siz);
                if (sizeObj != null)
                {
                    if (prod.ID == 0)
                    {
                        AmountTB.Text = "0";
                    }
                    else
                    {
                        var a = prodsize.FirstOrDefault(p => p.ProductID == prod.ID && p.SizeID == sizeObj.ID);
                        AmountTB.Text = a != null ? a.Amount.ToString() : "0";
                    }
                }
            }
        }
    }
}
