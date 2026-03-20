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
using Coursework_Developing_an_Application_for_a_Computer_Game_Company.GameDevModel;

namespace Coursework_Developing_an_Application_for_a_Computer_Game_Company
{
    public partial class LoginWindow : Window
    {

        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();

        public LoginWindow()
        {
            InitializeComponent();
        }


        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Visibility == Visibility.Visible
                ? txtPassword.Password
                : txtPasswordVisible.Text;


            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = db.Employees.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                UserSession.Login = user.Login;
                UserSession.Role = user.Roles.RoleName;

                MainWindow main = new MainWindow();
                main.Show();
                this.Close();

            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void TextBlock_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            txtPasswordVisible.Text = txtPassword.Password;
            txtPassword.Visibility = Visibility.Collapsed;
            txtPasswordVisible.Visibility = Visibility.Visible;
        }

        private void TextBlock_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            txtPassword.Password = txtPasswordVisible.Text;
            txtPasswordVisible.Visibility = Visibility.Collapsed;
            txtPassword.Visibility = Visibility.Visible;
            txtPassword.Focus();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }


        private void ForgotPassword_Click(object sender, MouseButtonEventArgs e)
        {
            RecoveryWindow recovery = new RecoveryWindow();
            recovery.ShowDialog();
        }

        private void NoLogin_Click(object sender, MouseButtonEventArgs e)
        {
            RegisterWindow reg = new RegisterWindow();
            reg.ShowDialog();
        }

        private void btnShowPassword_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (txtPassword != null && txtPasswordVisible != null)
            {
                txtPasswordVisible.Text = txtPassword.Password;
                txtPassword.Visibility = Visibility.Collapsed;
                txtPasswordVisible.Visibility = Visibility.Visible;
            }
        }

        private void btnShowPassword_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (txtPassword != null && txtPasswordVisible != null)
            {
                txtPassword.Visibility = Visibility.Visible;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
                txtPassword.Focus();
            }
        }

        private void btnShowPassword_MouseLeave(object sender, MouseEventArgs e)
        {
            if (txtPassword != null && txtPasswordVisible != null)
            {
                txtPassword.Visibility = Visibility.Visible;
                txtPasswordVisible.Visibility = Visibility.Collapsed;
            }
        }


    }
}
