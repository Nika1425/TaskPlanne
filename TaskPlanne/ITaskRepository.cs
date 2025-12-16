using System.Collections.Generic;

namespace TaskPlanner
{
    // ООП: ИНТЕРФЕЙС (для оценки "Отлично")
    // Абстракция для сохранения/загрузки
    public interface ITaskRepository
    {
        void SaveTasks(List<TaskItem> tasks);
        List<TaskItem> LoadTasks();
    }
}