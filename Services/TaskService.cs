
using SmartTaskManager.Enums;
using SmartTaskManager.Models;
using SmartTaskManager.Events;

using TaskStatusEnum = SmartTaskManager.Enums.TaskStatus;

namespace SmartTaskManager.Services
{
    public class TaskService
    {   // private list that stores TaskItem objects
        // this is readonly property which prevent the modification 
        private readonly List<TaskItem> _tasks = new();

        // this is declares an event named TaskCompleted
        //Other classes can subscribe to this event and receive notifications when a task is completed.
        // ? Event is allowed to be null  
        public event EventHandler<TaskCompletedEventArgs>? TaskCompleted;
        private int _nextId = 1;

        // It is creating the New task 
        public TaskItem AddTask(
            string title,
            string description,
            TaskPriority priority)
        {
            TaskItem task = new TaskItem(
                // Incrementing the new ID 
                _nextId++,

                title,
                description,
                priority
            );

            _tasks.Add(task);
            return task;
        }

        // read all the task from the list 
        public IReadOnlyList<TaskItem> GetAllTasks()
        {
            return _tasks.AsReadOnly();
        }

        // find the task by the id may it return null 
        public TaskItem? GetTaskById(int id)
        {

            // lambda expression to find filter the list and find the enterd id
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        // update the task detail 
        // frist it check the task is present or not and then it update the detail of the task 
        public bool UpdateTask(
            int id,
            string title,
            string description,
            TaskPriority priority)
        {
            TaskItem? task = GetTaskById(id);

            if (task == null)
                return false;

            task.Title = title;
            task.Description = description;
            task.Priority = priority;

            return true;
        }

        // deleting the task using id 
        public bool DeleteTask(int id)
        {
            TaskItem? task = GetTaskById(id);

            if (task == null)
                return false;

            _tasks.Remove(task);
            return true;
        }

        // this is also search the task by using its name or descrpiton 
        public List<TaskItem> SearchTasks(string keyword)
        {
            return _tasks
                .Where(t =>
                    t.Title.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    t.Description.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase
                    )
                )
                .ToList();
        }

        // FILTER BY PRIORITY
        public List<TaskItem> GetTasksByPriority(
            TaskPriority priority)
        {
            return _tasks
                .Where(t => t.Priority == priority)
                .ToList();
        }

        // FILTER BY STATUS
        public List<TaskItem> GetTasksByStatus(
            TaskStatusEnum status)
        {
            return _tasks
                .Where(t => t.Status == status)
                .ToList();
        }

        // SORT BY PRIORITY: HIGH TO LOW
        public List<TaskItem> GetTasksSortedByPriority()
        {
            return _tasks
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.Title)
                .ToList();
        }

        // UPDATE TASK STATUS
       public bool UpdateTaskStatus(
    int id,
    TaskStatusEnum status)
{
    TaskItem? task = GetTaskById(id);

    if (task == null)
        return false;

    bool wasCompleted =
        task.Status == TaskStatusEnum.Completed;

    task.Status = status;

    if (!wasCompleted &&
        status == TaskStatusEnum.Completed)
    {
        TaskCompleted?.Invoke(
            this,
            new TaskCompletedEventArgs(task)
        );
    }

    return true;
}
        // DASHBOARD STATISTICS
        public int GetTotalTasks()
        {
            return _tasks.Count;
        }

        public int GetCompletedTasks()
        {
            return _tasks.Count(
                t => t.Status == TaskStatusEnum.Completed
            );
        }

        public int GetPendingTasks()
        {
            return _tasks.Count(
                t => t.Status == TaskStatusEnum.Pending
            );
        }

        public int GetInProgressTasks()
        {
            return _tasks.Count(
                t => t.Status == TaskStatusEnum.InProgress
            );
        }

        public bool HasHighPriorityTasks()
        {
            return _tasks.Any(
                t => t.Priority == TaskPriority.High
            );
        }
    }
}
