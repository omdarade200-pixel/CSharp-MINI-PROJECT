
using SmartTaskManager.Enums;
using SmartTaskManager.Models;
using SmartTaskManager.Services;

using TaskStatusEnum = SmartTaskManager.Enums.TaskStatus;

class Program
{
    static void Main()
    {   
        // Creating the object of taskservice on the heap memeory   
        TaskService taskService = new TaskService();
        

        // creating the object of the NotificationService on the heap 
        NotificationService notificationService =
    new NotificationService();

         taskService.TaskCompleted +=
    notificationService.OnTaskCompleted;

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n================ SMART TASK MANAGER ===============");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View All Tasks");
            Console.WriteLine("3. Update Task Details");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Search Tasks");
            Console.WriteLine("6. Filter by Priority");
            Console.WriteLine("7. Filter by Status");
            Console.WriteLine("8. Sort by Priority");
            Console.WriteLine("9. Update Task Status");
            Console.WriteLine("10. Dashboard");
            Console.WriteLine("11. Exit");

            Console.Write("\nEnter your choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddTask(taskService);
                    break;

                case "2":
                    ViewTasks(taskService);
                    break;

                case "3":
                    UpdateTask(taskService);
                    break;

                case "4":
                    DeleteTask(taskService);
                    break;

                case "5":
                    SearchTasks(taskService);
                    break;

                case "6":
                    FilterByPriority(taskService);
                    break;

                case "7":
                    FilterByStatus(taskService);
                    break;

                case "8":
                    SortByPriority(taskService);
                    break;

                case "9":
                    UpdateTaskStatus(taskService);
                    break;

                case "10":
                    ShowDashboard(taskService);
                    break;

                case "11":
                    running = false;
                    Console.WriteLine("Thanks for using Task Manager Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    // creating the new task
    static void AddTask(TaskService service)
    {
        Console.Write("\nEnter title: ");

        //?? means the null input given by the user 
        string title = Console.ReadLine() ?? "";

        Console.Write("Enter description: ");
        string description = Console.ReadLine() ?? "";

        TaskPriority priority = ReadPriority();

        TaskItem task = service.AddTask(
            title, description, priority
        );
          // geting the ID from the task 
        Console.WriteLine($"Task created! ID: {task.Id}");
    }

    // reading the task 
    static void ViewTasks(TaskService service)
    {   
        // this method help to display the all task 
        DisplayTasks(service.GetAllTasks());
    }

    // upadte the task 
    static void UpdateTask(TaskService service)
    {
        Console.Write("Enter task ID: ");
        // TryParse is uded to convert the sting input into the int 
        // and also use out parameter for the TryParse 
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        if (service.GetTaskById(id) == null)
        {
            Console.WriteLine("Task not found!");
            return;
        }

        Console.Write("New title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("New description: ");
        string description = Console.ReadLine() ?? "";

        TaskPriority priority = ReadPriority();

        bool result = service.UpdateTask(
            id, title, description, priority
        );

        Console.WriteLine(
            result ? "Task updated!" : "Update failed!"
        );
    }

    // deleteing the exisiting task by id
    static void DeleteTask(TaskService service)
    {
        Console.Write("Enter task ID: ");
         
          // TryParse is uded to convert the sting input into the int 
        // and also use out parameter for the TryParse 
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        bool result = service.DeleteTask(id);
        
        // this is ternary conditional operator if-else 
        Console.WriteLine(
            result ? "Task deleted!" : "Task not found!"
        );
    }

    // searching for the task using the keyword 
    static void SearchTasks(TaskService service)
    {
        Console.Write("Enter search keyword: ");

        string keyword = Console.ReadLine() ?? "";
        
        // var detect automatically teh data type of right hand side 
        var results = service.SearchTasks(keyword);

        Console.WriteLine("\n===== SEARCH RESULTS =====");

        DisplayTasks(results);
    }

    // filitering by the priority 
    static void FilterByPriority(TaskService service)
    {
        TaskPriority priority = ReadPriority();

        var results = service.GetTasksByPriority(priority);

        Console.WriteLine($"\n===== {priority} PRIORITY TASKS =====");

        DisplayTasks(results);
    }

    // filitering by the status 
    static void FilterByStatus(TaskService service)
    {
        TaskStatusEnum status = ReadStatus();

        var results = service.GetTasksByStatus(status);

        Console.WriteLine($"\n===== {status} TASKS =====");

        DisplayTasks(results);
    }

    // SORT
    static void SortByPriority(TaskService service)
    {
        var results = service.GetTasksSortedByPriority();

        Console.WriteLine("\n===== TASKS: HIGH TO LOW PRIORITY =====");

        DisplayTasks(results);
    }

    // UPDATE STATUS
    static void UpdateTaskStatus(TaskService service)
    {
        Console.Write("Enter task ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID!");
            return;
        }

        if (service.GetTaskById(id) == null)
        {
            Console.WriteLine("Task not found!");
            return;
        }

        TaskStatusEnum status = ReadStatus();

        bool result = service.UpdateTaskStatus(id, status);

        Console.WriteLine(
            result ? "Status updated!" : "Update failed!"
        );
    }

    // DASHBOARD
    static void ShowDashboard(TaskService service)
    {
        Console.WriteLine("\n===== TASK DASHBOARD =====");

        Console.WriteLine(
            $"Total Tasks: {service.GetTotalTasks()}"
        );

        Console.WriteLine(
            $"Pending: {service.GetPendingTasks()}"
        );

        Console.WriteLine(
            $"In Progress: {service.GetInProgressTasks()}"
        );

        Console.WriteLine(
            $"Completed: {service.GetCompletedTasks()}"
        );

        Console.WriteLine(
            $"Any High Priority Tasks: {service.HasHighPriorityTasks()}"
        );
    }

    // DISPLAY REUSABLE TASK COLLECTION
    static void DisplayTasks(IEnumerable<TaskItem> tasks)
    {
        bool found = false;

        foreach (TaskItem task in tasks)
        {
            found = true;

            Console.WriteLine("-------------------------");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Priority: {task.Priority}");
            Console.WriteLine($"Status: {task.Status}");
        }

        if (!found)
        {
            Console.WriteLine("No matching tasks found.");
        }
    }

    // READ PRIORITY
    static TaskPriority ReadPriority()
    {
        Console.WriteLine("\nSelect priority:");
        Console.WriteLine("1. Low");
        Console.WriteLine("2. Medium");
        Console.WriteLine("3. High");

        Console.Write("Enter priority: ");

        return Console.ReadLine() switch
        {
            "1" => TaskPriority.Low,
            "2" => TaskPriority.Medium,
            "3" => TaskPriority.High,
            _ => TaskPriority.Medium
        };
    }

    // READ STATUS
    static TaskStatusEnum ReadStatus()
    {
        Console.WriteLine("\nSelect status:");
        Console.WriteLine("1. Pending");
        Console.WriteLine("2. In Progress");
        Console.WriteLine("3. Completed");

        Console.Write("Enter status: ");

        return Console.ReadLine() switch
        {
            "1" => TaskStatusEnum.Pending,
            "2" => TaskStatusEnum.InProgress,
            "3" => TaskStatusEnum.Completed,
            _ => TaskStatusEnum.Pending
        };
    }
}
