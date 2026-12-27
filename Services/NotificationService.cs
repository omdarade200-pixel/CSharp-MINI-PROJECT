
using SmartTaskManager.Events;

namespace SmartTaskManager.Services
{
    public class NotificationService
    {   
        // This is use to identify which object raised the event 
        // ? this is enables the nullable reference type 
        // this menas it can give the null 
        
        public void OnTaskCompleted(
            object? sender,
            TaskCompletedEventArgs e)
        {
            Console.WriteLine(
                $"\n[NOTIFICATION] Task completed: {e.Task.Title}"
            );
        }
    }
}
