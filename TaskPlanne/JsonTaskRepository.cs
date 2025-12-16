using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace TaskPlanner
{
    // КЛАСС: Сохранение задач в JSON
    // ООП: Реализация интерфейса
    public class JsonTaskRepository : ITaskRepository
    {
        private readonly string _filePath = "tasks.json";

        public void SaveTasks(List<TaskItem> tasks)
        {
            try
            {
                // Явно указываем Newtonsoft.Json.Formatting
                string json = JsonConvert.SerializeObject(tasks, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(_filePath, json);
            }
            catch
            {
                // В случае ошибки просто продолжаем
            }
        }

        public List<TaskItem> LoadTasks()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new List<TaskItem>();

                string json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<TaskItem>>(json)
                       ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }
    }
}