using NotificationSystem.Commands;

namespace NotificationSystem.Observers
{
    public class SmsSubscriber : IOrderObserver
    {
        private readonly string _phoneNumber;
        public SmsSubscriber(string phoneNumber)
        {
            _phoneNumber = phoneNumber;
        }
        public ICommand CreateNotificationCommand(string message)
        {
            return new SmsCommand(_phoneNumber, message);
        }
        public string GetObserverInfo() => $"Sms sub ({_phoneNumber})";
    }
}