using migrations_app.Services;
using System;

namespace migrations_app
{
    public class Program
    {
        static void Main(string[] args)
        {
            ServiceShop serviceShop = new ServiceShop(new ShopDbContext());
            
            var orders = serviceShop.GetAllOrdersWithDetails();

            foreach (var order in orders)
            {
                Console.WriteLine($"OrderId: {order.Id}");
                Console.WriteLine(order.Client);
                foreach (var product in order.Products)
                {
                    Console.WriteLine(product);
                }
            }

            /*
             Створити клас EmployeeService
            Додати методи CRUD та Details
            Змінити назву таблиці Employees на EmployeesShop
            Додати співробітників до таблиці EmployeesShop
            та протестувати співробітників та їх методи через сервіс
            в методі Main
             */

            Console.ReadKey();
        }
    }
}
