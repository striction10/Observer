using NotificationSystem.Commands;

namespace NotificationSystem.Observers
{
    public class PushSubscriber : IOrderObserver
    {
        private readonly string _deviceId;
        public PushSubscriber(string deviceId)
        {
            _deviceId = deviceId;
        }
        public ICommand CreateNotificationCommand(string message)
        {
            return new PushCommand(_deviceId, message);
        }
        public string GetObserverInfo() => $"Push sub ({_deviceId})";
    }
}