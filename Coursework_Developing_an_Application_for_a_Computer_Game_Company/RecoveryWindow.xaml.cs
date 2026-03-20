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
    public partial class RecoveryWindow : Window
    {
        public RecoveryWindow()
        {
            InitializeComponent();
        }

        GameDevManagemetSystemDBEntities1 GameDevModel = new GameDevManagemetSystemDBEntities1();

        private void btnRecover_Click(object sender, RoutedEventArgs e)
        {
            string login = txtEmail.Text;

            var user = GameDevModel.Employees.FirstOrDefault(u => u.Login == login);

            if (user != null)
            {
                MessageBox.Show($"Ваш пароль: {user.Password}", "Восстановление");
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким логином не найден!");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
