
using SmartTaskManager.Enums;
// this is C# statement is called a using alias directive 
// it create the shortname for the SmartTAskManager.enums.TaskStatus
using TaskStatusEnum = SmartTaskManager.Enums.TaskStatus;

namespace SmartTaskManager.Models
{
    public class TaskItem
    {
         // this is all the Auto-Implemented Property with the Private setter 
        public int Id { get; private set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public TaskPriority Priority { get; set; }

        public TaskStatusEnum Status { get; set; }

        public DateTime CreatedAt { get; private set; }
         
         // This is the paraneterized constructor which help to initilize the data memeber during onject creation
        public TaskItem(
            int id,
            string title,
            string description,
         
            TaskPriority priority)
        // This is the initilizer block which execute when we assign new task    
        {
            Id = id;
            Title = title;
            Description = description;
            Priority = priority;

            Status = TaskStatusEnum.Pending;

            CreatedAt = DateTime.Now;
        }
    }
}
