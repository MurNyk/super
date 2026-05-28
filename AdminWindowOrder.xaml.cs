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
    /// Логика взаимодействия для AdminWindowOrder.xaml
    /// </summary>
    public partial class AdminWindowOrder : Window
    {
        private User _currentUser;
        private List<Order> _allOrders;
        public AdminWindowOrder(User user)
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

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var addwindow = new AddEditOrderWindow(null);
            addwindow.ShowDialog();
            LoadOrder();
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var order = button.Tag as Order;
            if(order!=null)
            {
                var editwindow = new AddEditOrderWindow(order);
                editwindow.ShowDialog();
                LoadOrder();
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var order = button.Tag as Order;
            if (order == null) return;

            var db = Data.DBShoesEntities.GetContext();
            db.Order.Remove(order);
            db.SaveChanges();
            LoadOrder();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var goodswindow = new AdminWindowGood(_currentUser);
            goodswindow.Show();
            Close();
        }
    }
}
