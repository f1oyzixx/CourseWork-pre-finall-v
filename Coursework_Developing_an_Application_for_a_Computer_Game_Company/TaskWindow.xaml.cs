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
    public partial class TaskWindow : Window
    {
        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
        Tasks _currentTask;
        public TaskWindow()
        {
            InitializeComponent();
            LoadData();
            _currentTask = new Tasks { Deadline = DateTime.Now };
        }
        public TaskWindow(Tasks selectedTask)
        {
            InitializeComponent();
            LoadData();
            _currentTask = db.Tasks.FirstOrDefault(t => t.TaskID == selectedTask.TaskID);

            txtTaskTitle.Text = _currentTask.TaskTitle;
            cbProjects.SelectedValue = _currentTask.ProjectID;
            cbEmployees.SelectedValue = _currentTask.EmployeeID;
            cbStatuses.Text = _currentTask.StatusID.ToString();
            dpDeadline.SelectedDate = _currentTask.Deadline;
        }
        private void LoadData()
        {
            cbProjects.ItemsSource = db.Projects.ToList();
            cbEmployees.ItemsSource = db.Employees.ToList();
            cbStatuses.ItemsSource = db.TaskStatuses.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            _currentTask.TaskTitle = txtTaskTitle.Text;
            _currentTask.ProjectID = (int)cbProjects.SelectedValue;
            _currentTask.EmployeeID = (int)cbEmployees.SelectedValue;
            _currentTask.StatusID = (int)cbStatuses.SelectedValue;
            _currentTask.Deadline = dpDeadline.SelectedDate;

            if (int.TryParse(cbStatuses.Text, out int sId))
                _currentTask.StatusID = sId;

            if (_currentTask.TaskID == 0)
                db.Tasks.Add(_currentTask);

            db.SaveChanges();
            this.DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
