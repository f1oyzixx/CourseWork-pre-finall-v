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
    public partial class AddFeedbackWindow : Window
    {
        GameDevManagemetSystemDBEntities1 db = new GameDevManagemetSystemDBEntities1();
        public AddFeedbackWindow()
        {
            InitializeComponent();
            cbProjects.ItemsSource = db.Projects.Where(p => !p.IsArchived).ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbProjects.SelectedItem == null || string.IsNullOrWhiteSpace(txtAuthor.Text) || string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                var newFeedback = new Feedback
                {
                    ProjectID = (int)cbProjects.SelectedValue,
                    AuthorName = txtAuthor.Text,
                    Comment = txtContent.Text,
                    IsBug = chbIsBug.IsChecked ?? false
                };

                db.Feedback.Add(newFeedback);
                db.SaveChanges();

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
