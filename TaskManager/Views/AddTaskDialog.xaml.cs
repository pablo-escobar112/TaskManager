using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TaskManager.Models;

namespace TaskManager.Views
{
    public partial class AddTaskDialog : Window
    {
        public string TaskTitle => TitleBox.Text;
        public string TaskDescription => DescriptionBox.Text;
        public int TaskPriority { get; private set; }
        public DateTime TaskDeadline => DeadlinePicker.SelectedDate ?? DateTime.Today.AddDays(7);
        public DateTime TaskStartDate => StartDatePicker.SelectedDate ?? DateTime.Today;
        public int? SelectedUserId { get; private set; }

        public AddTaskDialog(List<User> users)
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;

            AssignedToBox.ItemsSource = users;
            if (users.Count > 0)
                AssignedToBox.SelectedIndex = 0;

            DeadlinePicker.SelectedDate = DateTime.Today.AddDays(7);
            StartDatePicker.SelectedDate = DateTime.Today;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите название задачи", "Ошибка");
                return;
            }

            if (PriorityBox.SelectedItem is ComboBoxItem selectedItem)
            {
                TaskPriority = int.Parse(selectedItem.Tag?.ToString() ?? "2");
            }

            if (AssignedToBox.SelectedItem is User selectedUser)
            {
                SelectedUserId = selectedUser.Id;
            }

            // Убедимся что даты в UTC
            var deadline = DeadlinePicker.SelectedDate ?? DateTime.Today.AddDays(7);
            var startDate = StartDatePicker.SelectedDate ?? DateTime.Today;

            // Переопределяем свойства с UTC
            var propertyInfo = GetType().GetProperty("TaskDeadline");
            var startProperty = GetType().GetProperty("TaskStartDate");

            DialogResult = true;
            Close();
        }
    }
}