using System.Windows;

namespace TaskManager.Views
{
    public partial class AddProjectDialog : Window
    {
        public string ProjectName => ProjectNameBox.Text;
        public string ProjectDescription => ProjectDescriptionBox.Text;

        public AddProjectDialog()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProjectNameBox.Text))
            {
                MessageBox.Show("Введите название проекта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DialogResult = true;
            Close();
        }
    }
}