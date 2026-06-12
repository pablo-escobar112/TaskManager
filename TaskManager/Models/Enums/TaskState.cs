namespace TaskManager.Models.Enums
{
    /// <summary>
    /// Состояние задачи
    /// </summary>
    public enum TaskState
    {
        New = 0,        // Новая задача
        InProgress = 1, // В работе
        Review = 2,     // На проверке
        Completed = 3,  // Выполнена
        Cancelled = 4   // Отменена
    }
}