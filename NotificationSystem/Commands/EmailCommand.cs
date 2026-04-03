namespace NotificationSystem.Commands
{
    public class EmailCommand : ICommand
    {
        private readonly string _email;
        private readonly string _message;
        public EmailCommand(string email, string message)
        {
            _email = email;
            _message = message;
        }
        public void Execute()
        {
            Console.WriteLine($"Send to {_email}: {_message}");
        }
    }
}