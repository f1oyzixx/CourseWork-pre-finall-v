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
    public partial class AddProjectWindow : Window
    {
        public AddProjectWindow()
        {
            InitializeComponent();
            GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
            _currentProject = new Projects();
            LoadGenres();
        }
        public AddProjectWindow(Projects selectedProject)
        {
            InitializeComponent();
            _currentProject = selectedProject;

            LoadGenres();

            if (_currentProject != null && _currentProject.ProjectID != 0)
            {
                txtName.Text = _currentProject.Title;
                txtBudget.Text = _currentProject.Budget.ToString();
                dpRelease.SelectedDate = _currentProject.ReleaseDate;
                cbIsArchived.IsChecked = _currentProject.IsArchived;

                cbGenres.SelectedValue = _currentProject.GenreID;
                cbPlatforms.SelectedValue = _currentProject.PlatformID;
            }
        }

        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
        Projects _currentProject;
        private void LoadGenres()
        {
            cbGenres.ItemsSource = db.Genres.ToList();
            cbGenres.DisplayMemberPath = "GenreName";
            cbGenres.SelectedValuePath = "GenreID";

            cbPlatforms.ItemsSource = db.Platforms.ToList();
            cbPlatforms.DisplayMemberPath = "PlatformName";
            cbPlatforms.SelectedValuePath = "PlatformID";
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int? selectedGenreId = cbGenres.SelectedValue as int?;
                int? selectedPlatformId = cbPlatforms.SelectedValue as int?;

                if (_currentProject.ProjectID == 0)
                {
                    _currentProject.Title = txtName.Text;
                    _currentProject.GenreID = selectedGenreId;
                    _currentProject.PlatformID = selectedPlatformId;
                    _currentProject.Budget = decimal.Parse(txtBudget.Text);
                    _currentProject.ReleaseDate = dpRelease.SelectedDate;
                    db.Projects.Add(_currentProject);
                }
                else
                {

                    var existingProject = db.Projects.Find(_currentProject.ProjectID);
                    if (existingProject != null)
                    {
                        existingProject.Title = txtName.Text;
                        existingProject.GenreID = selectedGenreId;
                        existingProject.PlatformID = selectedPlatformId;
                        existingProject.Budget = decimal.Parse(txtBudget.Text);
                        existingProject.ReleaseDate = dpRelease.SelectedDate;
                        existingProject.IsArchived = cbIsArchived.IsChecked ?? false;
                    }
                }

                db.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!");
                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены?", "Удаление", MessageBoxButton.YesNo);
            if (UserSession.Role != "Администратор")
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var projectInDb = db.Projects.FirstOrDefault(p => p.ProjectID == _currentProject.ProjectID);
                    if (projectInDb != null)
                    {
                        var relatedTasks = db.Tasks.Where(t => t.ProjectID == projectInDb.ProjectID).ToList();
                        db.Tasks.RemoveRange(relatedTasks);

                        db.Projects.Remove(projectInDb);
                        db.SaveChanges();

                        this.DialogResult = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: проверьте связанные таблицы (Задачи/Сотрудники).");
                }
            }
        }

        private void cbGenres_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
    }
