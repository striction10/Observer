namespace NotificationSystem.Commands
{
    public class SmsCommand : ICommand
    {
        private readonly string _phoneNumber;
        private readonly string _message;
        public SmsCommand(string phoneNumber, string message)
        {
            _phoneNumber = phoneNumber;
            _message = message;
        }
        public void Execute ()
        {
            Console.WriteLine($"Send to {_phoneNumber}: {_message}");
        }
    }
}