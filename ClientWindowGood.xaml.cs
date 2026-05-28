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
using System.Windows.Shapes;

namespace Obuvnoy_magaz
{
    /// <summary>
    /// Логика взаимодействия для ClientWindowGood.xaml
    /// </summary>
    public partial class ClientWindowGood : Window
    {
        private User _currentUser;
        public ClientWindowGood(User user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser != null)
            {
                FullNameTxt.Text = _currentUser.FullNameUser;
                RoleNameTxt.Text = _currentUser.Role?.NameRole;
            }
            else
                FullNameTxt.Text = "Гость";
           
            Loaded += (s, e) => LoadGoods();
        }

        private void LoadGoods()
        {
            var db = Data.DBShoesEntities.GetContext();
            var goods = db.Good.Include("Supplier")
                                .Include("Manufacturer")
                                .Include("Title")
                                .Include("Category")
                                .ToList();
            GoodsControl.ItemsSource = goods;
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainwindow = new MainWindow();
            mainwindow.Show();
            Close();
        }
    }
}
