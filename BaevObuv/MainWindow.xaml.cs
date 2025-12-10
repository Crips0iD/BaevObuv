using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BaevObuv
{
    public partial class MainWindow : Window
    {
        private Baev_Novozentsev_DB_PaymentEntities _db;
        private List<TovarView> _all;
        private string _role;

        public MainWindow(string fio, string role)
        {
            InitializeComponent();
            Title += $" | {fio}";
            _role = role;

            bool isAdmin = role == "Администратор";
            bool isGuest = role == "Гость";

            BtnAdd.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            FilterPanel.Visibility = isGuest ? Visibility.Collapsed : Visibility.Visible;

            try
            {
                _db = new Baev_Novozentsev_DB_PaymentEntities();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            _all = _db.Товары
                .Join(_db.Категории, t => t.ID_Категории, c => c.ID, (t, c) => new { t, c })
                .Join(_db.Производители, tc => tc.t.ID_Производителя, p => p.ID, (tc, p) => new { tc.t, tc.c, p })
                .Join(_db.Поставщики, tcp => tcp.t.ID_Поставщика, s => s.ID, (tcp, s) => new { tcp.t, tcp.c, tcp.p, s })
                .Select(x => new TovarView
                {
                    Артикул = x.t.Артикул,
                    Наименование = x.t.Наименование,
                    Категория = x.c.Название,
                    Производитель = x.p.Название,
                    Поставщик = x.s.Название,
                    Цена = x.t.Цена,
                    Скидка = x.t.Скидка,
                    ИтоговаяЦена = x.t.Цена * (1 - x.t.Скидка / 100),
                    Остаток = x.t.Остаток,
                    Описание = x.t.Описание ?? "",
                    ПутьКФото = x.t.ПутьКФото ?? "picture.png"
                }).ToList();

            TovarList.ItemsSource = _all;

            SupplierCombo.Items.Clear();
            SupplierCombo.Items.Add("Все поставщики");
            foreach (var s in _all.Select(x => x.Поставщик).Distinct().OrderBy(x => x))
                SupplierCombo.Items.Add(s);
        }

        private void OnSearch(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void OnFilter(object sender, SelectionChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            if (_role == "Гость") return;

            var q = _all.AsEnumerable();
            var term = SearchBox.Text?.Trim().ToLower();
            if (!string.IsNullOrEmpty(term))
                q = q.Where(x => x.Артикул.ToLower().Contains(term) ||
                                    x.Наименование.ToLower().Contains(term) ||
                                    x.Описание.ToLower().Contains(term));

            var supp = SupplierCombo.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(supp) && supp != "Все поставщики")
                q = q.Where(x => x.Поставщик == supp);

            TovarList.ItemsSource = q.ToList();
        }

        private void OnExit(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }

        private void OnAdd(object sender, RoutedEventArgs e)
        {
            var win = new EditTovarWindow(null, _db);
            if (win.ShowDialog() == true) LoadData();
        }

        private void TovarList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_role != "Администратор") return;

            var selected = TovarList.SelectedItem as TovarView;
            if (selected == null) return;

            var tovar = _db.Товары.First(t => t.Артикул == selected.Артикул);
            var win = new EditTovarWindow(tovar, _db);
            if (win.ShowDialog() == true) LoadData();
        }
    }

    public class TovarView
    {
        public string Артикул { get; set; }
        public string Наименование { get; set; }
        public string Категория { get; set; }
        public string Производитель { get; set; }
        public string Поставщик { get; set; }
        public decimal Цена { get; set; }
        public decimal Скидка { get; set; }
        public decimal ИтоговаяЦена { get; set; }
        public int Остаток { get; set; }
        public string Описание { get; set; }
        public string ПутьКФото { get; set; }
    }
}