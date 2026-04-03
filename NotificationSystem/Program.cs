using NotificationSystem.Models;
using NotificationSystem.Observers;

namespace NotificationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система уведомлений о заказах ===\n");

            var order = new Order(1001, "Иван Петров");

            var emailSub = new EmailSubscriber("ivan@example.com");
            var smsSub = new SmsSubscriber("+7 (999) 123-45-67");
            var pushSub = new PushSubscriber("Device-ABC-123");

            order.Attach(emailSub);
            order.Attach(smsSub);
            order.Attach(pushSub);

            Console.WriteLine("\n--- Изменение статусов заказа ---\n");

            order.Status = OrderStatus.Paid;
            Console.WriteLine();
            
            order.Status = OrderStatus.Preparing;
            Console.WriteLine();
            
            order.Status = OrderStatus.Shipped;
            Console.WriteLine();
            
            order.Status = OrderStatus.Delivered;
            Console.WriteLine();

            order.Detach(smsSub);
            
            order.Status = OrderStatus.Cancelled;

            Console.WriteLine("\n=== Программа завершена ===");
        }
    }
}
