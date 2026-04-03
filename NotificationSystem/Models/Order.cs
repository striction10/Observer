using NotificationSystem.Observers;

namespace NotificationSystem.Models
{
    public class Order
    {
        private readonly List<IOrderObserver> _observes = new List<IOrderObserver>();
        private OrderStatus _status;
        public int OrderId { get; }
        public string CustomerName { get; }
        public Order(int orderId, string customerName)
        {
            OrderId = orderId;
            CustomerName = customerName;
            _status = OrderStatus.Created;
        }
        public OrderStatus Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    NotifyObserved();
                }
            }
        }
        public void Attach(IOrderObserver observe)
        {
            _observes.Add(observe);
            Console.WriteLine($"{observe.GetObserverInfo} sub to order {OrderId}");
        }
        public void Detach(IOrderObserver observe)
        {
            _observes.Remove(observe);
            Console.WriteLine($"{observe.GetObserverInfo} unsub to order {OrderId}");
        }
        public void NotifyObserved()
        {
            string message = $"Order {OrderId} changed status: {GetStatusDescription(_status)}";
            foreach (var observer in _observes)
            {
                var notificationCommand = observer.CreateNotificationCommand(message);
                notificationCommand.Execute();
            }
        }
        public string GetStatusDescription(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Created => "Created",
                OrderStatus.Paid => "Paid",
                OrderStatus.Preparing => "Preparing",
                OrderStatus.Shipped => "Shipped",
                OrderStatus.Delivered => "Delivered",
                OrderStatus.Cancelled => "Cancelled",
                _ => "None"
            };
        }
    }
}