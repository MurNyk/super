using Obuvnoy_magaz.Data;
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

namespace Obuvnoy_magaz
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if ((string.IsNullOrEmpty(LoginBox.Text)) || (string.IsNullOrEmpty(PassBox.Password)))
                {
                    MessageBox.Show("Введите логин и пароль", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var db = Data.DBShoesEntities.GetContext();
                var user = db.User.FirstOrDefault(u => u.LoginUser == LoginBox.Text && u.PassUser == PassBox.Password);

                if(user==null)
                {
                    MessageBox.Show("Неверный логин или пароль!");
                    return;
                }

                if (user.IDRoleUser==1)
                {
                    var clientwindow = new ClientWindowGood(user);
                    clientwindow.Show();
                    Close();
                }
                else if(user.IDRoleUser==2)
                {
                    var adminwindow = new AdminWindowGood(user);
                    adminwindow.Show();
                    Close();
                }
                else if(user.IDRoleUser==3)
                {
                    var managerwindow = new ManagerWindowGood(user);
                    managerwindow.Show();
                    Close();
                }
                

            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            var clientwindow = new ClientWindowGood(null);
            clientwindow.Show();
            Close();
        }
    }
}
