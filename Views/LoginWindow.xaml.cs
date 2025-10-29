using System;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using ShoeStore.Data;
using ShoeStore.Models;
using System.Windows;
using ShoeStore.Views;

namespace ShoeStore.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void EnterBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Пожалуйста, введите логин и пароль.";
                return;
            }

            using (var db = new ShoeStoreDbskarnovichContext())
            {
                var user = db.Users.FirstOrDefault(u => u.LoginUser == login && u.PasswordUser == password);

                if (user != null)
                {
                    ErrorText.Text = "";
                    MessageBox.Show($"Добро пожаловать, {user.Fiouser}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    ProductsListWindow main = new ProductsListWindow();
                    main.Show();

                    this.Close();
                }
                else
                {
                    ErrorText.Text = "Неверный логин или пароль. Попробуйте снова.";
                }
            }
        }
    }
}