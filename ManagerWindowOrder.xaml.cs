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
    /// Логика взаимодействия для ManagerWindowOrder.xaml
    /// </summary>
    public partial class ManagerWindowOrder : Window
    {
        private User _currentUser;
        private List<Order> _allOrders;
        public ManagerWindowOrder(User user)
        {
            InitializeComponent();
            _currentUser = user;
            Loaded += (s, e) => LoadOrder();
        }

        private void LoadOrder()
        {
            var db = Data.DBShoesEntities.GetContext();
            _allOrders = db.Order.Include("Address")
                                    .Include("Status")
                                    .Include("OrderGood")
                                    .Include("OrderGood.Good")
                                    .ToList();
            OrdersControl.ItemsSource = _allOrders;
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var goodswindow = new ManagerWindowGood(_currentUser);
            goodswindow.Show();
            Close();
        }
    }
}
