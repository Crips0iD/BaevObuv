using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace BaevObuv
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() => InitializeComponent();

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow("Гость", "Гость").Show();
            Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text?.Trim();
            var pwd = PasswordBox.Password?.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            byte[] hash;
            using (var sha256 = SHA256.Create())
                hash = sha256.ComputeHash(Encoding.Unicode.GetBytes(pwd));

            using (var db = new Baev_Novozentsev_DB_PaymentEntities())
            {
                var users = db.Пользователи.ToList();
                var user = users.FirstOrDefault(u => u.Логин == login && u.ПарольHash?.SequenceEqual(hash) == true);

                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var role = db.Роли.First(r => r.ID == user.ID_Роли).Название;
                new MainWindow(user.ФИО, role).Show();
                Close();
            }
        }
    }
}