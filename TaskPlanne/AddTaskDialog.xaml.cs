using System;
using System.Windows;

namespace TaskPlanner
{
    public partial class AddTaskDialog : Window
    {
        public TaskItem NewTask { get; private set; }

        public AddTaskDialog()
        {
            InitializeComponent();
            DueDatePicker.SelectedDate = DateTime.Now.AddDays(1);
            PriorityComboBox.SelectedIndex = 1;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите заголовок задачи!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!DueDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату выполнения!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Преобразуем текст приоритета в enum
            Priority priority = Priority.Medium;
            switch (PriorityComboBox.SelectedIndex)
            {
                case 0: priority = Priority.Low; break;
                case 1: priority = Priority.Medium; break;
                case 2: priority = Priority.High; break;
                case 3: priority = Priority.Critical; break;
            }

            NewTask = new TaskItem
            {
                Title = TitleTextBox.Text,
                Description = DescriptionTextBox.Text,
                DueDate = DueDatePicker.SelectedDate.Value,
                Priority = priority
            };

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void PriorityComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}