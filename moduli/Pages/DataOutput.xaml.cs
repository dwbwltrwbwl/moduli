using moduli.ApplicationData;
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

namespace moduli.Pages
{
    /// <summary>
    /// Логика взаимодействия для DataOutput.xaml
    /// </summary>
    public partial class DataOutput : Page
    {
        private List<partners> allPartners;
        private partners selectedPartner;
        public DataOutput()
        {
            InitializeComponent();

            allPartners = AppConnect.model01.partners.ToList();
            listPartners.ItemsSource = allPartners;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (listPartners.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = MessageBox.Show("Вы уверены, что хотите удалить данного партнера?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            //try
            //{
            //    var selectedProduct = (products)listProducts.SelectedItem;
            //    int productId = selectedProduct.id_product;
            //    var productToDelete = AppConnect.model01.products.FirstOrDefault(p => p.id_product == productId);
            //    if (productToDelete != null)
            //    {
            //        var relatedSales = AppConnect.model01.partners_products.Where(s => s.id_product == productId).ToList();
            //        if (relatedSales.Any())
            //        {
            //            AppConnect.model01.partners_products.RemoveRange(relatedSales);
            //        }
            //        AppConnect.model01.products.Remove(productToDelete);
            //        AppConnect.model01.SaveChanges();
            //        allProducts.Remove(selectedProduct);
            //        listProducts.ItemsSource = null;
            //        listProducts.ItemsSource = allProducts;
            //        MessageBox.Show("Продукт успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Ошибка: " + ex.Message.ToString() + "Подробности: " + ex.InnerException?.Message, "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            //}
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

            //NavigationService.Navigate(new Pages.AddEditProduct());
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
