namespace NotificationSystem.Commands
{
    public class PushCommand : ICommand
    {
        private readonly string _deviceId;
        private readonly string _message;
        public PushCommand(string deviceId, string message)
        {
            _deviceId = deviceId;
            _message = message;
        }
        public void Execute()
        {
            Console.WriteLine($"Push to {_deviceId}: {_message}");
        }
    }
}