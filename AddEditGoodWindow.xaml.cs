using Obuvnoy_magaz.Data;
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
using System.Windows.Shapes;

namespace Obuvnoy_magaz
{
    public partial class AddEditGoodWindow : Window
    {
        private Good _editingGood;
        private bool _isNew;

        public AddEditGoodWindow(Good good = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            _isNew = (good == null);
            _editingGood = good ?? new Good();

            if (_isNew)
            {
                IDTxt.Visibility = Visibility.Collapsed;
                var db = Data.DBShoesEntities.GetContext();
                int maxID = db.Good.Max(g => (int?)g.IDGood) ?? 0;
                _editingGood.IDGood = maxID + 1;
            }
            else
            {
                LoadGoodData();
            }
        }

        private void LoadGoodData()
        {
            IDTxt.Text = _editingGood.IDGood.ToString();
            ArticleTxt.Text = _editingGood.ArticleGood;
            TitleCmb.SelectedValue = _editingGood.IDTitleGood;
            CostTxt.Text = _editingGood.CostGood.ToString();
            InStockTxt.Text = _editingGood.InStockGood.ToString();
            DiscountTxt.Text = _editingGood.DiscountGood.ToString();
            CategoryCmb.SelectedValue = _editingGood.IDCategoryGood;
            ManufacturerCmb.SelectedValue = _editingGood.IDManufacturerGood;
            SupplierCmb.SelectedValue = _editingGood.IDSupplierGood;
            DescribeTxt.Text = _editingGood.DescribeGood;
            UnitTxt.Text = _editingGood.UnitGood;

            if (!string.IsNullOrEmpty(_editingGood.PhotoGood))
            {
                string photoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", _editingGood.PhotoGood);
                if (File.Exists(photoPath))
                    PhotoImage.Source = new BitmapImage(new Uri(photoPath));
            }
        }

        private void LoadComboBoxes()
        {
            var db = Data.DBShoesEntities.GetContext();
            CategoryCmb.ItemsSource = db.Category.ToList();
            ManufacturerCmb.ItemsSource = db.Manufacturer.ToList();
            SupplierCmb.ItemsSource = db.Supplier.ToList();
            TitleCmb.ItemsSource = db.Title.ToList();
        }

        private void LoadPhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Image files|*.jpg;*.png";
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string dir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                    if (!System.IO.Directory.Exists(dir))
                        System.IO.Directory.CreateDirectory(dir);

                    string fileName = _editingGood.IDGood + "_" + DateTime.Now.Ticks + ".jpg";
                    string newPath = System.IO.Path.Combine(dir, fileName);

                    using (var fileStream = new FileStream(newPath, FileMode.Create))
                    {
                        var image = new BitmapImage(new Uri(dlg.FileName));
                        var transformed = new TransformedBitmap(image, new ScaleTransform(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
                        var encoder = new JpegBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(transformed));
                        encoder.Save(fileStream);
                    }

                    _editingGood.PhotoGood = fileName;
                    PhotoImage.Source = new BitmapImage(new Uri(newPath));

                    MessageBox.Show("Фото загружено и сжато до 300×200",
                                    "Успех",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фото: {ex.Message}",
                                    "Ошибка",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                }
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ArticleTxt.Text))
            {
                MessageBox.Show("Введите артикул товара",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            if (TitleCmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите название",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(CostTxt.Text, out decimal cost) || cost <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(InStockTxt.Text, out int inStock) || inStock < 0)
            {
                MessageBox.Show("Количество на складе не может быть отрицательным",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(DiscountTxt.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            if (ManufacturerCmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите производителя",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            if (SupplierCmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите поставщика",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }
            if (CategoryCmb.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            _editingGood.ArticleGood = ArticleTxt.Text;
            _editingGood.IDTitleGood = (int)TitleCmb.SelectedValue;
            _editingGood.UnitGood = UnitTxt.Text;
            _editingGood.IDSupplierGood = (int)SupplierCmb.SelectedValue;
            _editingGood.IDManufacturerGood = (int)ManufacturerCmb.SelectedValue;
            _editingGood.CostGood = cost;
            _editingGood.InStockGood = inStock;
            _editingGood.DiscountGood = discount;
            _editingGood.DescribeGood = DescribeTxt.Text;
            _editingGood.IDCategoryGood = (int)CategoryCmb.SelectedValue;

            var db = Data.DBShoesEntities.GetContext();
            if (_isNew)
                db.Good.Add(_editingGood);
            else
                db.Entry(_editingGood).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();
            DialogResult = true;

            MessageBox.Show(_isNew ? "Товар успешно добавлен" : "Товар успешно обновлен",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}