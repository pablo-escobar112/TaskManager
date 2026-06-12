using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Models.Enums;
using TaskManager.Services;
using TaskManager.Views;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        private readonly ApplicationDbContext _context;
        private List<Project> _projects;
        private List<TaskItem> _tasks;
        private List<User> _users;
        private Project _selectedProject;
        private TaskItem _selectedTask;

        public MainWindow()
        {
            InitializeComponent();
            _context = new ApplicationDbContext();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _projects = _context.Projects.OrderBy(p => p.Name).ToList();
                ProjectsList.ItemsSource = _projects;
                ProjectsList.DisplayMemberPath = "Name";

                _users = _context.Users.OrderBy(u => u.Name).ToList();
                EditAssignedToBox.ItemsSource = _users;

                if (_projects.Any())
                {
                    ProjectsList.SelectedItem = _projects.First();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void LoadTasks()
        {
            if (_selectedProject == null) return;

            try
            {
                _tasks = _context.Tasks
                    .Include(t => t.AssignedTo)
                    .Where(t => t.ProjectId == _selectedProject.Id)
                    .OrderBy(t => t.Deadline)
                    .ToList();

                TasksGrid.ItemsSource = _tasks;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}");
            }
        }

        private void ProjectsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProject = ProjectsList.SelectedItem as Project;
            if (_selectedProject != null)
            {
                LoadTasks();
                ClearEditForm();
            }
        }

        private void TasksGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTask = TasksGrid.SelectedItem as TaskItem;
            if (_selectedTask != null)
            {
                EditTitleBox.Text = _selectedTask.Title;
                EditDescriptionBox.Text = _selectedTask.Description;
                EditDeadlinePicker.SelectedDate = _selectedTask.Deadline;

                int priorityIndex = _selectedTask.Priority == 1 ? 0 : (_selectedTask.Priority == 2 ? 1 : 2);
                EditPriorityBox.SelectedIndex = priorityIndex;

                EditStatusBox.SelectedIndex = (int)_selectedTask.Status;

                if (_selectedTask.AssignedToId.HasValue)
                {
                    EditAssignedToBox.SelectedValue = _selectedTask.AssignedToId.Value;
                }
            }
        }

        private void AddProjectButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddProjectDialog();
            if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.ProjectName))
            {
                var project = new Project
                {
                    Name = dialog.ProjectName,
                    Description = dialog.ProjectDescription ?? "",
                    CreatedAt = DateTime.UtcNow  // UTC время
                };

                _context.Projects.Add(project);
                _context.SaveChanges();
                LoadData();
            }
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProject == null)
            {
                MessageBox.Show("Сначала выберите проект");
                return;
            }

            var dialog = new AddTaskDialog(_users);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var task = new TaskItem
                    {
                        Title = dialog.TaskTitle,
                        Description = dialog.TaskDescription ?? "",
                        Priority = dialog.TaskPriority,
                        Deadline = dialog.TaskDeadline.ToUniversalTime(),  // Конвертируем в UTC
                        StartDate = dialog.TaskStartDate.ToUniversalTime(), // Конвертируем в UTC
                        Status = TaskState.New,
                        ProjectId = _selectedProject.Id,
                        AssignedToId = dialog.SelectedUserId
                    };

                    _context.Tasks.Add(task);
                    _context.SaveChanges();
                    LoadTasks();
                    MessageBox.Show("Задача добавлена!", "Успех");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", "Ошибка");
                }
            }
        }

        private void UpdateTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }

            try
            {
                _selectedTask.Title = EditTitleBox.Text;
                _selectedTask.Description = EditDescriptionBox.Text;
                _selectedTask.Deadline = EditDeadlinePicker.SelectedDate?.ToUniversalTime() ?? DateTime.UtcNow.AddDays(7);

                var priorityItem = EditPriorityBox.SelectedItem as ComboBoxItem;
                _selectedTask.Priority = int.Parse(priorityItem?.Tag?.ToString() ?? "2");

                var statusItem = EditStatusBox.SelectedItem as ComboBoxItem;
                _selectedTask.Status = (TaskState)int.Parse(statusItem?.Tag?.ToString() ?? "0");

                var selectedUser = EditAssignedToBox.SelectedItem as User;
                _selectedTask.AssignedToId = selectedUser?.Id;

                if (_selectedTask.Status == TaskState.Completed && _selectedTask.CompletedAt == null)
                    _selectedTask.CompletedAt = DateTime.UtcNow;  // UTC время

                _context.Tasks.Update(_selectedTask);
                _context.SaveChanges();
                LoadTasks();
                MessageBox.Show("Задача обновлена", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.InnerException?.Message ?? ex.Message}", "Ошибка");
            }
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask == null)
            {
                MessageBox.Show("Выберите задачу для удаления");
                return;
            }

            if (MessageBox.Show($"Удалить задачу \"{_selectedTask.Title}\"?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Tasks.Remove(_selectedTask);
                _context.SaveChanges();
                LoadTasks();
                ClearEditForm();
            }
        }

        private void ShowGanttButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProject == null) return;

            var tasksWithDeps = _context.Tasks
                .Include(t => t.AssignedTo)
                .Where(t => t.ProjectId == _selectedProject.Id)
                .ToList();

            var builder = new GanttChartBuilder();
            var ganttData = builder.BuildGanttData(tasksWithDeps);

            var ganttWindow = new GanttChartView(ganttData);
            ganttWindow.ShowDialog();
        }

        private void ClearEditForm()
        {
            EditTitleBox.Text = "";
            EditDescriptionBox.Text = "";
            EditDeadlinePicker.SelectedDate = DateTime.Today.AddDays(7);
            EditPriorityBox.SelectedIndex = 1;
            EditStatusBox.SelectedIndex = 0;
            EditAssignedToBox.SelectedItem = null;
            _selectedTask = null;
        }
    }
}