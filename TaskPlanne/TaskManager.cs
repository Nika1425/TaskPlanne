using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskPlanner
{
    // ООП: КЛАСС с инкапсуляцией и событиями
    // Функционал: Основная логика приложения
    public class TaskManager
    {
        private List<TaskItem> _tasks;
        private int _nextId = 1;
        private readonly ITaskRepository _repository;

        // ООП: СОБЫТИЕ (для оценки "Отлично")
        public event EventHandler TasksChanged;

        public TaskManager()
        {
            _tasks = new List<TaskItem>();
            _repository = new JsonTaskRepository();
            LoadTasks();
        }

        // Функционал: Добавление задачи
        public void AddTask(TaskItem task)
        {
            task.Id = _nextId++;
            _tasks.Add(task);
            SaveTasks();
            OnTasksChanged();
        }

        // Функционал: Удаление задачи
        public void RemoveTask(int taskId)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                _tasks.Remove(task);
                SaveTasks();
                OnTasksChanged();
            }
        }

        // Функционал: Изменение статуса
        public void UpdateTaskStatus(int taskId, TaskStatus newStatus)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                task.Status = newStatus;
                SaveTasks();
                OnTasksChanged();
            }
        }

        // Функционал: Получение всех задач
        public List<TaskItem> GetAllTasks()
        {
            return new List<TaskItem>(_tasks);
        }

        // Функционал: Фильтрация по статусу
        public List<TaskItem> GetTasksByStatus(TaskStatus status)
        {
            return _tasks.Where(t => t.Status == status).ToList();
        }

        // Функционал: Сортировка по дате
        public List<TaskItem> SortByDueDate()
        {
            return _tasks.OrderBy(t => t.DueDate).ToList();
        }

        // Функционал: Сортировка по приоритету
        public List<TaskItem> SortByPriority()
        {
            return _tasks.OrderByDescending(t => t.Priority).ToList();
        }

        private void SaveTasks()
        {
            _repository.SaveTasks(_tasks);
        }

        private void LoadTasks()
        {
            _tasks = _repository.LoadTasks();
            if (_tasks.Any())
                _nextId = _tasks.Max(t => t.Id) + 1;
        }

        private void OnTasksChanged()
        {
            TasksChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}