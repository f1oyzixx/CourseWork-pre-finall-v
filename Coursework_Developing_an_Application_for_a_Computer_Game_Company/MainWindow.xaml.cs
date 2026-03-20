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
    public partial class MainWindow : Window
    {
        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
        public MainWindow()
        {
            {
                InitializeComponent();
                this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

                lblUserLogin.Text = UserSession.Login;
                lblUserRole.Text = $"Доступ: {UserSession.Role}";

                ApplyPermissions();

                string role = UserSession.Role;
                if (role == "Программист" || role == "Тестировщик")
                {
                    btnTasks_Click(null, null);
                }
                else
                {
                    ShowProjectsView();
                    RefreshData();
                }
            }
        }
        private void ApplyPermissions()
        {
            string role = UserSession.Role;

            btnMenuEmployees.Visibility = Visibility.Collapsed;
            btnFeedback.Visibility = Visibility.Collapsed;
            btnMenuProjects.Visibility = Visibility.Visible;
            btnMenuTasks.Visibility = Visibility.Visible;

            if (role == "Администратор" || role == "Менеджер проектов")
            {
                btnMenuEmployees.Visibility = Visibility.Visible;
                btnFeedback.Visibility = Visibility.Visible;
            }
            else if (role == "Тестировщик")
            {
                btnFeedback.Visibility = Visibility.Visible;
            }
            else if (role == "Геймдизайнер" || role == "Программист")
            {
                btnMenuTasks.Visibility = Visibility.Visible;
            }

            btnAddProject.Visibility = Visibility.Collapsed;
            btnEditProject.Visibility = Visibility.Collapsed;
            btnAddEmployee.Visibility = Visibility.Collapsed;
            btnEditEmployee.Visibility = Visibility.Collapsed;
            btnAddTask.Visibility = Visibility.Collapsed;
            btnEditTask.Visibility = Visibility.Collapsed;
            btnAddFeedback.Visibility = Visibility.Collapsed;
            btnArchiveToggle.Visibility = Visibility.Collapsed;

            if (dgProjects.Visibility == Visibility.Visible)
            {
                if (role == "Администратор")
                {
                    btnAddProject.Visibility = Visibility.Visible;
                    btnEditProject.Visibility = Visibility.Visible;
                    btnArchiveToggle.Visibility = Visibility.Visible;
                }
                else if (role == "Менеджер проектов")
                {
                    btnAddProject.Visibility = Visibility.Visible;
                }
            }

            if (dgEmployees.Visibility == Visibility.Visible)
            {
                if (role == "Администратор")
                {
                    btnAddEmployee.Visibility = Visibility.Visible;
                    btnEditEmployee.Visibility = Visibility.Visible;
                }
            }

            if (dgTasks.Visibility == Visibility.Visible)
            {
                if (role == "Администратор" || role == "Менеджер проектов")
                {
                    btnAddTask.Visibility = Visibility.Visible;
                    btnEditTask.Visibility = Visibility.Visible;
                }
            }

            if (dgFeedback.Visibility == Visibility.Visible)
            {
                if (role == "Администратор" || role == "Тестировщик")
                {
                    btnAddFeedback.Visibility = Visibility.Visible;
                }
            }
        }
        private void ShowProjectsView()
        {
            ToggleUI(showProjects: true);
            RefreshData();
        }
        private void ShowEmployeesView()
        {
            ToggleUI(showProjects: false);
            RefreshEmployees();
        }
        private void ToggleUI(bool showProjects)
        {
            HideAllGrids();

            dgProjects.Visibility = showProjects ? Visibility.Visible : Visibility.Collapsed;
            dgEmployees.Visibility = showProjects ? Visibility.Collapsed : Visibility.Visible;

            if (showProjects)
            {
                txtStatTitle1.Text = "Всего проектов";
                txtStatTitle2.Text = "В разработке";
                txtStatTitle3.Text = "Общий бюджет";
            }
            else
            {
                txtStatTitle1.Text = "Штат студии";
                txtStatTitle2.Text = "Администраторы";
                txtStatTitle3.Text = "Ведущая роль";
            }

            ApplyPermissions();
        }
        private void RefreshData()
        {
            var projects = db.Projects.Include("Genres").Where(p => !p.IsArchived).ToList();
            dgProjects.ItemsSource = projects;

            if (dgArchive != null)
                dgArchive.ItemsSource = db.Projects.Include("Genres").Where(p => p.IsArchived).ToList();

            txtStatValue1.Text = projects.Count.ToString();
            txtStatValue2.Text = projects.Count(p => p.ReleaseDate != null).ToString();
            txtStatValue3.Text = projects.Sum(p => p.Budget ?? 0).ToString("N0") + " ₽";
        }
        private void RefreshEmployees()
        {
            var employees = db.Employees.Include("Roles").ToList();
            dgEmployees.ItemsSource = employees;

            txtStatValue1.Text = employees.Count.ToString();
            txtStatValue2.Text = employees.Count(e => e.RoleID == 1).ToString();

            var topRole = employees.GroupBy(e => e.Roles.RoleName)
                                   .OrderByDescending(g => g.Count())
                                   .Select(g => g.Key).FirstOrDefault();
            txtStatValue3.Text = topRole ?? "—";
        }
        private void btnProjects_Click(object sender, RoutedEventArgs e) => ShowProjectsView();
        private void btnEmployees_Click(object sender, RoutedEventArgs e) => ShowEmployeesView();
        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            if (dgProjects.Visibility == Visibility.Visible)
            {
                dgProjects.ItemsSource = db.Projects
                    .Where(p => p.Title.ToLower().Contains(search))
                    .ToList();
            }
            else if (dgEmployees.Visibility == Visibility.Visible)
            {
                dgEmployees.ItemsSource = db.Employees
                    .Where(p => p.FullName.ToLower().Contains(search) || p.Login.ToLower().Contains(search))
                    .ToList();
            }
            else if (dgTasks.Visibility == Visibility.Visible)
            {
                dgTasks.ItemsSource = db.Tasks
                    .Where(t => t.TaskTitle.ToLower().Contains(search))
                    .ToList();
            }
            else if (dgFeedback.Visibility == Visibility.Visible)
            {
                dgFeedback.ItemsSource = db.Feedback
                    .Where(f => f.AuthorName.ToLower().Contains(search) || f.Comment.ToLower().Contains(search))
                    .ToList();
            }
        }
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
        private void btnEditProject_Click(object sender, RoutedEventArgs e)
        {
            if (dgProjects.SelectedItem is Projects selected)
            {
                if (new AddProjectWindow(selected).ShowDialog() == true) RefreshData();
            }
            else MessageBox.Show("Выберите проект!");
        }
        private void btnAddProject_Click(object sender, RoutedEventArgs e)
        {
            if (new AddProjectWindow().ShowDialog() == true) RefreshData();
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgProjects.SelectedItem is Projects selected)) return;

            if (MessageBox.Show($"Удалить '{selected.Title}'?", "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.Projects.Remove(selected);
                db.SaveChanges();
                RefreshData();
            }
        }
        private void btnEditEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employees selected)
            {
                if (new EditEmployeeWindow(selected).ShowDialog() == true) RefreshEmployees();
            }
            else MessageBox.Show("Выберите сотрудника!");
        }
        private void LoadArchiveData()
        {
            dgArchive.ItemsSource = db.Projects.Where(p => p.IsArchived == true).ToList();
        }
        private void btnRestore_Click(object sender, RoutedEventArgs e)
        {
            var selected = (sender as Button).DataContext as Projects;
            if (selected != null)
            {
                var project = db.Projects.FirstOrDefault(p => p.ProjectID == selected.ProjectID);
                if (project != null)
                {
                    project.IsArchived = false;
                    db.SaveChanges();
                    LoadArchiveData();
                }
            }
        }
        bool isArchiveMode = false;
        private void btnOpenArchive_Click(object sender, RoutedEventArgs e)
        {
            isArchiveMode = !isArchiveMode;

            if (isArchiveMode)
            {
                borderActive.Visibility = Visibility.Collapsed;
                borderArchive.Visibility = Visibility.Visible;

                if (dgArchive != null)
                {
                    dgArchive.Visibility = Visibility.Visible;
                }

                (sender as Button).Content = "⬅ Назад";
                LoadArchiveData();
            }
            else
            {
                borderActive.Visibility = Visibility.Visible;
                borderArchive.Visibility = Visibility.Collapsed;
                (sender as Button).Content = "📁 Архив";
                RefreshData();
            }
        }
        private void btnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeWindow addWin = new AddEmployeeWindow();

            if (addWin.ShowDialog() == true)
            {
                RefreshEmployees();
            }
        }
        private void btnTasks_Click(object sender, RoutedEventArgs e)
        {
            HideAllGrids();
            dgTasks.Visibility = Visibility.Visible;

            ApplyPermissions();
            RefreshTasks();
        }
        private void RefreshTasks()
        {
            var query = db.Tasks
            .Include("Employees")
            .Include("TaskStatuses")
            .Include("Projects.Platforms")
            .AsQueryable();

            string role = UserSession.Role;
            if (role == "Программист" || role == "Тестировщик")
            {
                query = query.Where(t => t.Employees.Login == UserSession.Login);
            }

            var finalTasks = query.ToList();
            dgTasks.ItemsSource = finalTasks;

            txtStatTitle1.Text = "Всего задач";
            txtStatValue1.Text = finalTasks.Count.ToString();

            txtStatTitle2.Text = "В работе";
            txtStatValue2.Text = finalTasks.Count(t => t.StatusID == 2).ToString();

            txtStatTitle3.Text = "Просрочено";
            txtStatValue3.Text = finalTasks.Count(t => t.Deadline < DateTime.Now && t.StatusID != 3).ToString();
        }
        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {
            TaskWindow addWin = new TaskWindow();
            if (addWin.ShowDialog() == true)
            {
                RefreshTasks();
            }
        }
        private void btnEditTask_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = dgTasks.SelectedItem as Tasks;

            if (selectedTask != null)
            {
                TaskWindow editWin = new TaskWindow(selectedTask);
                if (editWin.ShowDialog() == true)
                {
                    RefreshTasks();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите задачу из списка!");
            }
        }
        private void btnFeedback_Click(object sender, RoutedEventArgs e)
        {
            HideAllGrids();
            dgFeedback.Visibility = Visibility.Visible;

            RefreshFeedback();
            ApplyPermissions();
        }
        private void RefreshFeedback()
        {
            var feedbackList = db.Feedback
                    .Include("Projects")
                    .Include("Clients")
                    .ToList();

            dgFeedback.ItemsSource = feedbackList;

            txtStatTitle1.Text = "Всего отзывов";
            txtStatValue1.Text = feedbackList.Count.ToString();

            txtStatTitle2.Text = "Найдено багов";

            int bugCount = feedbackList.Count(f => f.IsBug == true);
            txtStatValue2.Text = bugCount.ToString();

            txtStatTitle3.Text = "Уровень качества";
            if (feedbackList.Count > 0)
            {
                double quality = ((double)(feedbackList.Count - bugCount) / feedbackList.Count) * 100;
                txtStatValue3.Text = $"{Math.Round(quality)}%";
            }
            else
            {
                txtStatValue3.Text = "100%";
            }
        }
        private void HideAllGrids()
        {
            if (dgProjects != null) dgProjects.Visibility = Visibility.Collapsed;
            if (dgEmployees != null) dgEmployees.Visibility = Visibility.Collapsed;
            if (dgTasks != null) dgTasks.Visibility = Visibility.Collapsed;
            if (dgFeedback != null) dgFeedback.Visibility = Visibility.Collapsed;
            if (dgArchive != null) dgArchive.Visibility = Visibility.Collapsed;

            btnAddProject.Visibility = Visibility.Collapsed;
            btnEditProject.Visibility = Visibility.Collapsed;
            btnAddEmployee.Visibility = Visibility.Collapsed;
            btnEditEmployee.Visibility = Visibility.Collapsed;
            btnAddTask.Visibility = Visibility.Collapsed;
            btnEditTask.Visibility = Visibility.Collapsed;
            btnAddFeedback.Visibility = Visibility.Collapsed;
            btnArchiveToggle.Visibility = Visibility.Collapsed;
        }
        private void btnDeleteFeedback_Click(object sender, RoutedEventArgs e)
        {
            var selectedFeedback = (sender as Button).DataContext as Feedback;

            if (selectedFeedback != null)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить отзыв от {selectedFeedback.AuthorName}?",
                                             "Подтверждение удаления",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        db.Feedback.Remove(selectedFeedback);
                        db.SaveChanges();

                        RefreshFeedback();

                        MessageBox.Show("Отзыв успешно удален.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message);
                    }
                }
            }
        }

        private void btnAddFeedback_Click(object sender, RoutedEventArgs e)
        {
            AddFeedbackWindow addWin = new AddFeedbackWindow();

            if (addWin.ShowDialog() == true)
            {
                RefreshFeedback();
                MessageBox.Show("Отзыв успешно добавлен!");
            }
        }

        private void btnHelp_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("По всем вопросам обращайтесь к системному администратору:\n\nВнутренний номер: 102\nEmail: admin@studio.local", "Техническая поддержка");
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Система управления MaledictStudio v1.0\nРазработано для внутреннего использования.", "О программе");
        }
    }
    }