using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TaskPlanner
{
    public partial class MainWindow : Window
    {
        private TaskManager _taskManager;
        private List<TaskItem> _currentTasks;

        public MainWindow()
        {
            InitializeComponent();

            _taskManager = new TaskManager();
            _taskManager.TasksChanged += TaskManager_TasksChanged;

            LoadTasks();

            StatusFilterComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;

            UpdateStatusBar();
        }

        private void LoadTasks()
        {
            _currentTasks = _taskManager.GetAllTasks();
            TasksListView.ItemsSource = _currentTasks;
            UpdateStatusBar();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddTaskDialog();
            dialog.Owner = this;

            if (dialog.ShowDialog() == true && dialog.NewTask != null)
            {
                _taskManager.AddTask(dialog.NewTask);
                StatusTextBlock.Text = $"Задача '{dialog.NewTask.Title}' добавлена";
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem is TaskItem selectedTask)
            {
                var result = MessageBox.Show($"Удалить задачу '{selectedTask.Title}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _taskManager.RemoveTask(selectedTask.Id);
                    StatusTextBlock.Text = $"Задача '{selectedTask.Title}' удалена";
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CompleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem is TaskItem selectedTask)
            {
                _taskManager.UpdateTaskStatus(selectedTask.Id, TaskStatus.Completed);
                StatusTextBlock.Text = $"Задача '{selectedTask.Title}' отмечена как выполненная";
            }
        }

        private void PostponeButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem is TaskItem selectedTask)
            {
                _taskManager.UpdateTaskStatus(selectedTask.Id, TaskStatus.Postponed);
                StatusTextBlock.Text = $"Задача '{selectedTask.Title}' отложена";
            }
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StatusFilterComboBox.SelectedIndex == 0)
            {
                _currentTasks = _taskManager.GetAllTasks();
            }
            else
            {
                TaskStatus selectedStatus = (TaskStatus)(StatusFilterComboBox.SelectedIndex - 1);
                _currentTasks = _taskManager.GetTasksByStatus(selectedStatus);
            }

            ApplySorting();
            UpdateStatusBar();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySorting();
        }

        private void ApplySorting()
        {
            if (_currentTasks == null) return;

            switch (SortComboBox.SelectedIndex)
            {
                case 0: // По дате создания
                    _currentTasks = _currentTasks.OrderBy(t => t.CreatedDate).ToList();
                    break;
                case 1: // По сроку выполнения
                    _currentTasks = _currentTasks.OrderBy(t => t.DueDate).ToList();
                    break;
                case 2: // По приоритету
                    _currentTasks = _currentTasks.OrderByDescending(t => t.Priority).ToList();
                    break;
            }

            TasksListView.ItemsSource = _currentTasks;
            TasksListView.Items.Refresh();
        }

        private void TaskManager_TasksChanged(object sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                LoadTasks();
                ApplySorting();
            });
        }

        private void TasksListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TasksListView.SelectedItem is TaskItem selectedTask)
            {
                TaskStatus nextStatus = selectedTask.Status switch
                {
                    TaskStatus.Planned => TaskStatus.InProgress,
                    TaskStatus.InProgress => TaskStatus.Completed,
                    TaskStatus.Completed => TaskStatus.Postponed,
                    TaskStatus.Postponed => TaskStatus.Planned,
                    _ => TaskStatus.Planned
                };

                _taskManager.UpdateTaskStatus(selectedTask.Id, nextStatus);
                StatusTextBlock.Text = $"Статус изменен на '{nextStatus}'";
            }
        }

        private void UpdateStatusBar()
        {
            TaskCountTextBlock.Text = $"Задач: {_currentTasks?.Count ?? 0}";

            if (_currentTasks != null)
            {
                int completed = _currentTasks.Count(t => t.Status == TaskStatus.Completed);
                int inProgress = _currentTasks.Count(t => t.Status == TaskStatus.InProgress);
                int planned = _currentTasks.Count(t => t.Status == TaskStatus.Planned);
                int postponed = _currentTasks.Count(t => t.Status == TaskStatus.Postponed);

                StatusTextBlock.Text = $"Выполнено: {completed}, В процессе: {inProgress}, Запланировано: {planned}, Отложено: {postponed}";
            }
        }
    }
}