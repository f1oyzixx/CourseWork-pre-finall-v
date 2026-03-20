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
    public partial class AddEmployeeWindow : Window
    {
        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
        public AddEmployeeWindow()
        {
            InitializeComponent();
            cbRoles.ItemsSource = db.Roles.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || cbRoles.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            Employees newEmployee = new Employees
            {
                FullName = txtFullName.Text,
                Login = txtLogin.Text,
                Password = txtPassword.Password,
                RoleID = (int)cbRoles.SelectedValue
            };

            db.Employees.Add(newEmployee);
            db.SaveChanges();

            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
