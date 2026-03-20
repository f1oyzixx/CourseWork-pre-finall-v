using Coursework_Developing_an_Application_for_a_Computer_Game_Company.GameDevModel;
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

namespace Coursework_Developing_an_Application_for_a_Computer_Game_Company
{

    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            cmbRole.ItemsSource = db.Roles.ToList();
        }

        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();

        private void btnConfirmReg_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegLogin.Text) ||
        string.IsNullOrWhiteSpace(txtRegPass.Password) ||
        string.IsNullOrWhiteSpace(txtFullname.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (txtRegPass.Password != txtRegPassConfirm.Password)
            {
                MessageBox.Show("Пароли не совпадают! Попробуйте еще раз.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                txtRegPass.Password = "";
                txtRegPassConfirm.Password = "";
                txtRegPass.Focus();
                return;
            }

            try
            {
                Employees newUser = new Employees
                {
                    FullName = txtFullname.Text,
                    Login = txtRegLogin.Text,
                    Password = txtRegPass.Password,
                    RoleID = 2
                };

                db.Employees.Add(newUser);
                db.SaveChanges();

                MessageBox.Show("Регистрация завершена успешно!", "Успех");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обращении к базе данных: " + ex.Message);
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите роль!");
                return;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
