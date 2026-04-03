using NotificationSystem.Commands;

namespace NotificationSystem.Observers
{
    public interface IOrderObserver
    {
        ICommand CreateNotificationCommand(string message);
        string GetObserverInfo();
    }
}