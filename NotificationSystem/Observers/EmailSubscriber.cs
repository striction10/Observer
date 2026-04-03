using NotificationSystem.Commands;

namespace NotificationSystem.Observers
{
    public class EmailSubscriber : IOrderObserver
    {
        private readonly string _email;
        public EmailSubscriber(string email)
        {
            _email = email;
        }
        public ICommand CreateNotificationCommand(string message)
        {
            return new EmailCommand(_email, message);
        }
        public string GetObserverInfo() => $"Email sub ({_email})";
    }
}