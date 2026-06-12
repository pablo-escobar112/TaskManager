using System;
using System.Collections.Generic;
using System.Linq;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class GanttChartBuilder
    {
        public class GanttItem
        {
            public int TaskId { get; set; }
            public string TaskName { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int Priority { get; set; }
            public string Status { get; set; } = string.Empty;
            public string AssignedTo { get; set; } = string.Empty;
        }

        public List<GanttItem> BuildGanttData(IEnumerable<TaskItem> tasks)
        {
            var result = new List<GanttItem>();

            foreach (var task in tasks)
            {
                // Если дата начала не указана, ставим за 7 дней до дедлайна
                DateTime startDate = task.StartDate ?? task.Deadline.AddDays(-7);
                DateTime endDate = task.Deadline;

                // Если дата начала позже даты окончания, корректируем
                if (startDate > endDate)
                    startDate = endDate.AddDays(-1);

                // Получаем статус как строку
                string statusText = task.Status.ToString();

                result.Add(new GanttItem
                {
                    TaskId = task.Id,
                    TaskName = task.Title,
                    StartDate = startDate,
                    EndDate = endDate,
                    Priority = task.Priority,
                    Status = statusText,
                    AssignedTo = task.AssignedTo?.Name ?? "Не назначен"
                });
            }

            return result.OrderBy(g => g.StartDate).ToList();
        }
    }
}