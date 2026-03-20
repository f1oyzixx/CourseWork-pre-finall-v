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
    public partial class EditEmployeeWindow : Window
    {
        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
        private Employees _currentEmployee;
        public EditEmployeeWindow(Employees selectedEmployee)
        {
            InitializeComponent();
            _currentEmployee = selectedEmployee;
            txtFullName.Text = _currentEmployee.FullName;
            txtLogin.Text = _currentEmployee.Login;
            txtPassword.Password = _currentEmployee.Password;
            cmbRole.ItemsSource = db.Roles.ToList();
            cmbRole.SelectedValue = _currentEmployee.RoleID;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var employeeInDb = db.Employees.FirstOrDefault(emp => emp.EmployeeID == _currentEmployee.EmployeeID);

                if (employeeInDb != null)
                {
                    employeeInDb.FullName = txtFullName.Text;
                    employeeInDb.Login = txtLogin.Text;
                    employeeInDb.Password = txtPassword.Password;
                    employeeInDb.RoleID = (int)cmbRole.SelectedValue;

                    db.SaveChanges();
                    MessageBox.Show("Данные успешно обновлены!");
                    this.DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
