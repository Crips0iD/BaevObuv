using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace BaevObuv
{
    public partial class EditTovarWindow : Window
    {
        private Baev_Novozentsev_DB_PaymentEntities _db;
        private Товары _t;

        public EditTovarWindow(Товары tovar, Baev_Novozentsev_DB_PaymentEntities db)
        {
            InitializeComponent();
            _db = db;
            _t = tovar ?? new Товары();
            LoadData();
        }

        private void LoadData()
        {
            CategoryCombo.Items.Clear();
            ProducerCombo.Items.Clear();
            SupplierCombo.Items.Clear();
            UnitCombo.Items.Clear();

            CategoryCombo.Items.Add("Женская обувь");
            CategoryCombo.Items.Add("Мужская обувь");
            foreach (var p in _db.Производители) ProducerCombo.Items.Add(p.Название);
            foreach (var s in _db.Поставщики) SupplierCombo.Items.Add(s.Название);
            UnitCombo.Items.Add("шт.");

            if (_t.Артикул == null)
            {
                Title = "Добавление товара";
                int max = 0;
                foreach (var t in _db.Товары)
                    if (t.Артикул.StartsWith("A") && int.TryParse(t.Артикул.Substring(1), out int n) && n > max)
                        max = n;
                ArtikulBox.Text = $"A{max + 1:D3}";
            }
            else
            {
                Title = "Редактирование товара";
                ArtikulBox.Text = _t.Артикул;
                ArtikulBox.IsReadOnly = true;
                NameBox.Text = _t.Наименование;
                PriceBox.Text = _t.Цена.ToString();
                DiscountBox.Text = _t.Скидка.ToString();
                StockBox.Text = _t.Остаток.ToString();
                DescBox.Text = _t.Описание ?? "";

                CategoryCombo.SelectedItem = _db.Категории.First(c => c.ID == _t.ID_Категории).Название;
                ProducerCombo.SelectedItem = _db.Производители.First(p => p.ID == _t.ID_Производителя).Название;
                SupplierCombo.SelectedItem = _db.Поставщики.First(s => s.ID == _t.ID_Поставщика).Название;
                UnitCombo.SelectedItem = _db.ЕдиницыИзмерения.First(u => u.ID == _t.ID_ЕдиницыИзмерения).Название;

                string path = _t.ПутьКФото ?? "picture.png";
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", Path.GetFileName(path));
                if (File.Exists(fullPath))
                    PhotoImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(fullPath));
            }
        }

        private void OnLoadImage(object sender, RoutedEventArgs e)
        {
            var d = new OpenFileDialog { Filter = "Images|*.jpg;*.png" };
            if (d.ShowDialog() == true)
            {
                string fileName = Path.GetFileName(d.FileName);
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");
                Directory.CreateDirectory(imagesDir); // ✅ Создаём папку

                string destPath = Path.Combine(imagesDir, fileName);
                File.Copy(d.FileName, destPath, true);

                PhotoImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(destPath));
                _t.ПутьКФото = fileName;
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(PriceBox.Text, out var price) || price < 0 ||
                !int.TryParse(StockBox.Text, out var stock) || stock < 0 ||
                !decimal.TryParse(DiscountBox.Text, out var disc) || disc < 0 || disc > 100)
            {
                MessageBox.Show("Некорректные данные.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _t.Наименование = NameBox.Text;
            _t.ID_Категории = _db.Категории.First(c => c.Название == CategoryCombo.SelectedItem.ToString()).ID;
            _t.ID_Производителя = _db.Производители.First(p => p.Название == ProducerCombo.SelectedItem.ToString()).ID;
            _t.ID_Поставщика = _db.Поставщики.First(s => s.Название == SupplierCombo.SelectedItem.ToString()).ID;
            _t.ID_ЕдиницыИзмерения = _db.ЕдиницыИзмерения.First(u => u.Название == UnitCombo.SelectedItem.ToString()).ID;
            _t.Цена = price;
            _t.Скидка = disc;
            _t.Остаток = stock;
            _t.Описание = DescBox.Text;

            if (_t.Артикул == null)
            {
                _t.Артикул = ArtikulBox.Text;
                _db.Товары.Add(_t);
            }

            if (!string.IsNullOrEmpty(_t.ПутьКФото))
                _t.ПутьКФото = $"images/{Path.GetFileName(_t.ПутьКФото)}";

            try
            {
                _db.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}