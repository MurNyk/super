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
    public partial class AddEditOrderWindow : Window
    {
        private Order _editingOrder;
        private bool _isNew;
        public AddEditOrderWindow(Order order = null)
        {
            InitializeComponent();
            LoadComboBoxes();
            _isNew = (order == null);
            _editingOrder = order ?? new Order();

            if (_isNew)
            {
                IDTxt.Visibility = Visibility.Collapsed;
                var db = Data.DBShoesEntities.GetContext();
                int maxID = db.Order.Max(o => (int?)o.IDOrder) ?? 0;
                _editingOrder.IDOrder = maxID + 1;
            }
            else
            {
                LoadOrderData();
            }
        }

        private void LoadOrderData()
        {
            IDTxt.Text = _editingOrder.IDOrder.ToString();
            StatusCmb.SelectedValue = _editingOrder.IDStatusOrder;
            AddressCmb.SelectedValue = _editingOrder.IDAddressOrder;
            DatePicker.SelectedDate = _editingOrder.DateOrder;
            DeliveryPicker.SelectedDate = _editingOrder.DateDeliveryOrder;

            var goods = _editingOrder.OrderGood.ToList();
            if (goods.Count > 0)
            {
                OneArtCmb.SelectedValue = goods[0].IDGoodOrderGood;
                OneQtyBox.Text = goods[0].QuantityOrderGood.ToString();
            }
            if (goods.Count > 1)
            {
                TwoArtCmb.SelectedValue = goods[1].IDGoodOrderGood;
                TwoQtyBox.Text = goods[1].QuantityOrderGood.ToString();
            }
        }

        private void LoadComboBoxes()
        {
            var db = Data.DBShoesEntities.GetContext();
            StatusCmb.ItemsSource = db.Status.ToList();
            AddressCmb.ItemsSource = db.Address.ToList();
            OneArtCmb.ItemsSource = db.Good.ToList();
            TwoArtCmb.ItemsSource = db.Good.ToList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (StatusCmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OneArtCmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите артикул товара 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(OneQtyBox.Text))
            {
                MessageBox.Show("Введите количество товара 1", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(OneQtyBox.Text, out int qty1) || qty1 <= 0)
            {
                MessageBox.Show("Количество товара 1 должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int qty2 = 0;
            if (TwoArtCmb.SelectedValue != null && (!int.TryParse(TwoQtyBox.Text, out qty2) || qty2 <= 0))
            {
                MessageBox.Show("Количество товара 2 должно быть больше 0", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editingOrder.IDStatusOrder = (int)StatusCmb.SelectedValue;
            _editingOrder.IDAddressOrder = (int)AddressCmb.SelectedValue;
            _editingOrder.DateOrder = DatePicker.SelectedDate ?? DateTime.Now;
            _editingOrder.DateDeliveryOrder = DeliveryPicker.SelectedDate ?? DateTime.Now.AddDays(7);
            _editingOrder.IDUserOrder = 1;
            var db = Data.DBShoesEntities.GetContext();

            if (_isNew)
                db.Order.Add(_editingOrder);
            db.SaveChanges();

            if (!_isNew)
            {
                var oldGoods = db.OrderGood.Where(og => og.IDOrderOrderGood == _editingOrder.IDOrder);
                db.OrderGood.RemoveRange(oldGoods);
                db.SaveChanges();
            }

            db.OrderGood.Add(new OrderGood
            {
                IDOrderOrderGood = _editingOrder.IDOrder,
                IDGoodOrderGood = (int)OneArtCmb.SelectedValue,
                QuantityOrderGood = qty1
            });

            if (TwoArtCmb.SelectedValue != null && qty2 > 0)
            {
                db.OrderGood.Add(new OrderGood
                {
                    IDOrderOrderGood = _editingOrder.IDOrder,
                    IDGoodOrderGood = (int)TwoArtCmb.SelectedValue,
                    QuantityOrderGood = qty2
                });
            }

            db.SaveChanges();
            DialogResult = true;

            MessageBox.Show(_isNew ? "Заказ успешно добавлен" : "Заказ успешно обновлен",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}