
using SmartTaskManager.Models;

namespace SmartTaskManager.Events
{   // Here we are implementing the event 
    // EventArgs is the built in .NET class 
    // it give the notification after the task is completed 
    public class TaskCompletedEventArgs : EventArgs
    {
        public TaskItem Task { get; }
        
        // This is the parameterized cinstruct which take the taskitem object 
        public TaskCompletedEventArgs(TaskItem task)
        {
            Task = task;
        }
    }
}
