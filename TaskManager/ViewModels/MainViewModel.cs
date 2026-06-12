using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Helpers;
using TaskManager.Models;
using TaskManager.Models.Enums;

namespace TaskManager.ViewModels
{
    public class MainViewModel
    {
        private readonly ApplicationDbContext _context;

        public ObservableCollection<Project> Projects { get; set; }
        public ObservableCollection<TaskItem> Tasks { get; set; }
        public ObservableCollection<User> Users { get; set; }

        private Project? _selectedProject;
        public Project? SelectedProject
        {
            get => _selectedProject;
            set
            {
                _selectedProject = value;
                LoadTasks();
            }
        }

        private TaskItem? _selectedTask;
        public TaskItem? SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                if (value != null)
                {
                    EditTaskTitle = value.Title;
                    EditTaskDescription = value.Description;
                    EditTaskPriority = value.Priority;
                    EditTaskDeadline = value.Deadline;
                    EditTaskState = value.Status;
                    EditTaskAssignedToId = value.AssignedToId;
                }
            }
        }

        public string EditTaskTitle { get; set; } = "";
        public string EditTaskDescription { get; set; } = "";
        public int EditTaskPriority { get; set; } = 1;
        public DateTime EditTaskDeadline { get; set; } = DateTime.Today.AddDays(7);
        public TaskState EditTaskState { get; set; }
        public int? EditTaskAssignedToId { get; set; }

        public ICommand AddProjectCommand { get; set; }
        public ICommand AddTaskCommand { get; set; }
        public ICommand UpdateTaskCommand { get; set; }
        public ICommand DeleteTaskCommand { get; set; }
        public ICommand ShowGanttCommand { get; set; }

        public MainViewModel()
        {
            _context = new ApplicationDbContext();

            Projects = new ObservableCollection<Project>();
            Tasks = new ObservableCollection<TaskItem>();
            Users = new ObservableCollection<User>();

            AddProjectCommand = new RelayCommand(_ => AddProject());
            AddTaskCommand = new RelayCommand(_ => AddTask());
            UpdateTaskCommand = new RelayCommand(_ => UpdateTask());
            DeleteTaskCommand = new RelayCommand(_ => DeleteTask(), _ => SelectedTask != null);
            ShowGanttCommand = new RelayCommand(_ => ShowGanttChart(), _ => SelectedProject != null);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var projects = _context.Projects.OrderBy(p => p.Name).ToList();
                Projects.Clear();
                foreach (var p in projects)
                    Projects.Add(p);

                var users = _context.Users.OrderBy(u => u.Name).ToList();
                Users.Clear();
                foreach (var u in users)
                    Users.Add(u);

                if (Projects.Any())
                    SelectedProject = Projects.First();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void LoadTasks()
        {
            Tasks.Clear();
            if (SelectedProject == null) return;

            try
            {
                var tasks = _context.Tasks
                    .Include(t => t.AssignedTo)
                    .Where(t => t.ProjectId == SelectedProject.Id)
                    .OrderBy(t => t.Deadline)
                    .ToList();

                foreach (var t in tasks)
                    Tasks.Add(t);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}");
            }
        }

        private void AddProject()
        {
            var dialog = new Views.AddProjectDialog();
            if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.ProjectName))
            {
                var project = new Project
                {
                    Name = dialog.ProjectName,
                    Description = dialog.ProjectDescription ?? "",
                    CreatedAt = DateTime.Now
                };

                _context.Projects.Add(project);
                _context.SaveChanges();
                LoadData();
                SelectedProject = project;
            }
        }

        private void AddTask()
        {
            if (SelectedProject == null)
            {
                MessageBox.Show("Сначала выберите проект");
                return;
            }

            var dialog = new Views.AddTaskDialog(Users.ToList());
            if (dialog.ShowDialog() == true)
            {
                var task = new TaskItem
                {
                    Title = dialog.TaskTitle,
                    Description = dialog.TaskDescription ?? "",
                    Priority = dialog.TaskPriority,
                    Deadline = dialog.TaskDeadline,
                    StartDate = dialog.TaskStartDate,
                    Status = TaskState.New,
                    ProjectId = SelectedProject.Id,
                    AssignedToId = dialog.SelectedUserId
                };

                _context.Tasks.Add(task);
                _context.SaveChanges();
                LoadTasks();
            }
        }

        private void UpdateTask()
        {
            if (SelectedTask == null) return;

            SelectedTask.Title = EditTaskTitle;
            SelectedTask.Description = EditTaskDescription;
            SelectedTask.Priority = EditTaskPriority;
            SelectedTask.Deadline = EditTaskDeadline;
            SelectedTask.Status = EditTaskState;
            SelectedTask.AssignedToId = EditTaskAssignedToId;

            if (SelectedTask.Status == TaskState.Completed && SelectedTask.CompletedAt == null)
                SelectedTask.CompletedAt = DateTime.Now;

            _context.Tasks.Update(SelectedTask);
            _context.SaveChanges();
            LoadTasks();
            MessageBox.Show("Задача обновлена", "Успех");
        }

        private void DeleteTask()
        {
            if (SelectedTask == null) return;

            if (MessageBox.Show($"Удалить задачу \"{SelectedTask.Title}\"?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Tasks.Remove(SelectedTask);
                _context.SaveChanges();
                LoadTasks();
            }
        }

        private void ShowGanttChart()
        {
            if (SelectedProject == null) return;

            var tasksWithDeps = _context.Tasks
                .Include(t => t.AssignedTo)
                .Where(t => t.ProjectId == SelectedProject.Id)
                .ToList();

            var builder = new Services.GanttChartBuilder();
            var ganttData = builder.BuildGanttData(tasksWithDeps);

            var ganttWindow = new Views.GanttChartView(ganttData);
            ganttWindow.ShowDialog();
        }
    }
}