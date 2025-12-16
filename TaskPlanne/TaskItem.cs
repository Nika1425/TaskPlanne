using System;

namespace TaskPlanner
{
    // ООП: КЛАСС - основной объект программы
    // Функционал: Хранение информации о задаче
    public class TaskItem
    {
        // ООП: ИНКАПСУЛЯЦИЯ - свойства с контролем доступа
        public int Id { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Заголовок не может быть пустым");
                _title = value;
            }
        }

        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; }
        public TaskStatus Status { get; set; }
        public DateTime CreatedDate { get; private set; }

        // ООП: КОНСТРУКТОР - создание объекта
        public TaskItem()
        {
            Status = TaskStatus.Planned;
            CreatedDate = DateTime.Now;
        }

        // ООП: ПОЛИМОРФИЗМ - переопределение метода
        public override string ToString()
        {
            return $"{Title} | До: {DueDate:dd.MM.yyyy} | {Priority} | {Status}";
        }
    }
}