using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using TaskManager.Services;

namespace TaskManager.Views
{
    public partial class GanttChartView : Window
    {
        private DateTime _minDate;
        private DateTime _maxDate;
        private double _totalDays;
        private const double TaskHeight = 35;
        private const double LeftMargin = 220;
        private const double TopMargin = 50;
        private const double TimeScaleWidth = 800;

        public GanttChartView(List<GanttChartBuilder.GanttItem> ganttData)
        {
            InitializeComponent();

            if (ganttData == null || !ganttData.Any())
            {
                MessageBox.Show("Нет данных для отображения");
                return;
            }

            var sortedData = ganttData.OrderBy(x => x.StartDate).ToList();

            _minDate = sortedData.Min(x => x.StartDate);
            _maxDate = sortedData.Max(x => x.EndDate);
            _totalDays = (_maxDate - _minDate).TotalDays;
            if (_totalDays <= 0) _totalDays = 1;

            DrawGanttChart(sortedData);
        }

        private void DrawGanttChart(List<GanttChartBuilder.GanttItem> tasks)
        {
            GanttCanvas.Children.Clear();

            DrawHeaders(tasks.Count);
            DrawGrid(tasks.Count);

            for (int i = 0; i < tasks.Count; i++)
            {
                DrawTaskBar(tasks[i], i);
                DrawTaskLabel(tasks[i], i);
            }

            GanttCanvas.Height = TopMargin + (tasks.Count * TaskHeight) + 30;
            GanttCanvas.Width = LeftMargin + TimeScaleWidth + 50;
        }

        private void DrawHeaders(int tasksCount)
        {
            var taskHeader = new TextBlock
            {
                Text = "Задачи",
                FontWeight = FontWeights.Bold,
                FontSize = 13,
                Width = LeftMargin - 10,
                TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(taskHeader, 5);
            Canvas.SetTop(taskHeader, 10);
            GanttCanvas.Children.Add(taskHeader);

            double dateStep = TimeScaleWidth / _totalDays;

            string lastMonth = "";

            for (int day = 0; day <= _totalDays; day++)
            {
                double x = LeftMargin + (day * dateStep);
                DateTime date = _minDate.AddDays(day);

                var line = new Line
                {
                    X1 = x,
                    Y1 = TopMargin - 20,
                    X2 = x,
                    Y2 = TopMargin + (tasksCount * TaskHeight) + 20,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                GanttCanvas.Children.Add(line);

                if (day % 7 == 0 || day == 0)
                {
                    var dateLabel = new TextBlock
                    {
                        Text = date.ToString("dd.MM"),
                        FontSize = 9,
                        Foreground = Brushes.Gray
                    };
                    Canvas.SetLeft(dateLabel, x - 15);
                    Canvas.SetTop(dateLabel, TopMargin - 18);
                    GanttCanvas.Children.Add(dateLabel);
                }

                string currentMonth = date.ToString("MMMM yyyy");
                if (currentMonth != lastMonth)
                {
                    var monthLabel = new TextBlock
                    {
                        Text = currentMonth,
                        FontWeight = FontWeights.Bold,
                        FontSize = 11,
                        Background = Brushes.LightGray,
                        Padding = new Thickness(5, 2, 5, 2)
                    };
                    Canvas.SetLeft(monthLabel, x);
                    Canvas.SetTop(monthLabel, 5);
                    GanttCanvas.Children.Add(monthLabel);
                    lastMonth = currentMonth;
                }
            }
        }

        private void DrawGrid(int tasksCount)
        {
            for (int i = 0; i <= tasksCount; i++)
            {
                double y = TopMargin + (i * TaskHeight);
                var line = new Line
                {
                    X1 = 0,
                    Y1 = y,
                    X2 = LeftMargin + TimeScaleWidth,
                    Y2 = y,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 0.5
                };
                GanttCanvas.Children.Add(line);
            }

            DateTime today = DateTime.Today;
            if (today >= _minDate && today <= _maxDate)
            {
                double dateStep = TimeScaleWidth / _totalDays;
                double daysFromStart = (today - _minDate).TotalDays;
                double x = LeftMargin + (daysFromStart * dateStep);

                var todayLine = new Line
                {
                    X1 = x,
                    Y1 = TopMargin - 20,
                    X2 = x,
                    Y2 = TopMargin + (tasksCount * TaskHeight),
                    Stroke = Brushes.Red,
                    StrokeThickness = 2,
                    StrokeDashArray = new DoubleCollection { 5, 5 }
                };
                GanttCanvas.Children.Add(todayLine);

                var todayLabel = new TextBlock
                {
                    Text = "Сегодня",
                    FontSize = 9,
                    Foreground = Brushes.Red,
                    Background = Brushes.White,
                    Padding = new Thickness(2)
                };
                Canvas.SetLeft(todayLabel, x - 20);
                Canvas.SetTop(todayLabel, TopMargin - 18);
                GanttCanvas.Children.Add(todayLabel);
            }
        }

        private void DrawTaskBar(GanttChartBuilder.GanttItem task, int index)
        {
            double dateStep = TimeScaleWidth / _totalDays;
            double startOffset = (task.StartDate - _minDate).TotalDays * dateStep;
            double duration = (task.EndDate - task.StartDate).TotalDays;
            double width = (duration + 1) * dateStep;
            if (width < 2) width = 2;

            double x = LeftMargin + startOffset;
            double y = TopMargin + (index * TaskHeight) + 5;
            double height = TaskHeight - 10;

            var rect = new Rectangle
            {
                Width = width,
                Height = height,
                Fill = GetTaskColor(task),
                RadiusX = 4,
                RadiusY = 4,
                Stroke = Brushes.Black,
                StrokeThickness = 0.5
            };
            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, y);
            GanttCanvas.Children.Add(rect);

            if (width > 50)
            {
                var taskNameLabel = new TextBlock
                {
                    Text = task.TaskName.Length > 15 ? task.TaskName.Substring(0, 12) + "..." : task.TaskName,
                    FontSize = 10,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold
                };
                Canvas.SetLeft(taskNameLabel, x + 5);
                Canvas.SetTop(taskNameLabel, y + (height - 12) / 2);
                GanttCanvas.Children.Add(taskNameLabel);
            }
        }

        private void DrawTaskLabel(GanttChartBuilder.GanttItem task, int index)
        {
            double y = TopMargin + (index * TaskHeight) + TaskHeight / 2;

            var labelBg = new Rectangle
            {
                Width = LeftMargin - 10,
                Height = TaskHeight - 4,
                Fill = Brushes.White,
                RadiusX = 3,
                RadiusY = 3,
                Stroke = Brushes.LightGray,
                StrokeThickness = 0.5
            };
            Canvas.SetLeft(labelBg, 5);
            Canvas.SetTop(labelBg, y - TaskHeight / 2 + 2);
            GanttCanvas.Children.Add(labelBg);

            var taskName = new TextBlock
            {
                Text = task.TaskName,
                FontWeight = FontWeights.Bold,
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                Width = LeftMargin - 20
            };
            Canvas.SetLeft(taskName, 10);
            Canvas.SetTop(taskName, y - 15);
            GanttCanvas.Children.Add(taskName);

            var assignee = new TextBlock
            {
                Text = "👤 " + task.AssignedTo,
                FontSize = 9,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(assignee, 10);
            Canvas.SetTop(assignee, y);
            GanttCanvas.Children.Add(assignee);
        }

        private Brush GetTaskColor(GanttChartBuilder.GanttItem task)
        {
            switch (task.Status)
            {
                case "Completed":
                    return Brushes.Green;
                case "InProgress":
                    return Brushes.RoyalBlue;
                case "Review":
                    return Brushes.Orange;
                case "Cancelled":
                    return Brushes.Gray;
                default:
                    return task.Priority == 3 ? Brushes.Red : Brushes.Gold;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}