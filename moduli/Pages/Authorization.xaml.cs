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
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userObj = AppConnect.model01.partners.FirstOrDefault(x => x.email == TBEmail.Text && x.password == PBPassword.Password);
                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    switch (userObj.id_role)
                    {
                        case 1:
                            MessageBox.Show("Здравствуйте, Админ " + userObj.director + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            AppConnect.PartnerID = userObj.id_partner;
                            NavigationService.Navigate(new Pages.DataOutput());
                            break;
                        case 2:
                            MessageBox.Show("Здравствуйте, Пользователь " + userObj.director + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            AppConnect.PartnerID = userObj.id_partner;
                            NavigationService.Navigate(new Pages.DataOutput());
                            break;
                        case 3:
                            MessageBox.Show("Здравствуйте, Менеджер " + userObj.director + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            AppConnect.PartnerID = userObj.id_partner;
                            NavigationService.Navigate(new Pages.DataOutput());
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message.ToString(), "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
