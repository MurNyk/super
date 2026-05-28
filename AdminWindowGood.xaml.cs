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
    /// Логика взаимодействия для AdminWindowGood.xaml
    /// </summary>
    public partial class AdminWindowGood : Window
    {
        private User _currentUser;
        private List<Good> _allGoods;
        public string _selectedSort = "asc";
        public AdminWindowGood(User user)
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
            _allGoods = db.Good.Include("Supplier")
                .Include("Manufacturer")
                .Include("Title")
                .Include("Category")
                .ToList();

            var suppliers = _allGoods.Select(g => g.Supplier.NameSupplier).Distinct().ToList();
            suppliers.Insert(0, "Все поставщики");
            SupplierCmb.ItemsSource = suppliers;
            SupplierCmb.SelectedIndex = 0;
            ApplyFiltSort();
        }

        private void ApplyFiltSort()
        {
            if (_allGoods == null) return;
            var filtered = _allGoods.AsEnumerable();

            if (!string.IsNullOrEmpty(SearchBox.Text))
            {
                filtered = filtered.Where(g =>
                (g.Category?.NameCategory ?? "").Contains(SearchBox.Text) ||
                (g.Supplier?.NameSupplier ?? "").Contains(SearchBox.Text) ||
                (g.Title?.NameTitle ?? "").Contains(SearchBox.Text) ||
                (g.DescribeGood ?? "").Contains(SearchBox.Text) ||
                (g.Manufacturer?.NameManufacturer ?? "").Contains(SearchBox.Text));
            }

            if (SupplierCmb.SelectedItem != null && SupplierCmb.SelectedItem.ToString() != "Все поставщики")
                filtered = filtered.Where(g => g.Supplier.NameSupplier == SupplierCmb.SelectedItem.ToString());

            if (_selectedSort == "asc")
                filtered = filtered.OrderBy(g => g.InStockGood);
            if (_selectedSort == "desc")
                filtered = filtered.OrderByDescending(g => g.InStockGood);
            GoodsControl.ItemsSource = filtered.ToList();
        }

        private void SupplierCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltSort();
        }

        private void Sort_Checked(object sender, RoutedEventArgs e)
        {
            if (AscSort.IsChecked == true)
                _selectedSort = "asc";
            else if (DescSort.IsChecked == true)
                _selectedSort = "desc";
            ApplyFiltSort();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFiltSort();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var addwindow = new AddEditGoodWindow(null);
            addwindow.ShowDialog();
            LoadGoods();
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var good = button.Tag as Good;

            if(good!=null)
            {
                var editwindow = new AddEditGoodWindow(good);
                editwindow.ShowDialog();
                LoadGoods();
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var good = button.Tag as Good;

            if (good == null) return;
            var db = Data.DBShoesEntities.GetContext();
            bool inOrder = db.OrderGood.Any(og => og.IDGoodOrderGood == good.IDGood);
            if (inOrder)
            {
                MessageBox.Show("Нельзя удалить товар, который находится в заказе",
                                       "Ошибка удаления",
                                       MessageBoxButton.OK,
                                       MessageBoxImage.Warning);
                return;
            }
            db.Good.Remove(good);
            db.SaveChanges();
            LoadGoods();
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            var orderwindow = new AdminWindowOrder(_currentUser);
            orderwindow.Show();
            Close();
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            var mainwindow = new MainWindow();
            mainwindow.Show();
            Close();
        }
    }
}
