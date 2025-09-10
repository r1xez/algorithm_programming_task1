using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
       
        Product goggles = new Product
        {
            Id = 1,
            Name = "Swimming Goggles",
            Price = 2500.0,
            CategoryCode = 'A',
            InStock = true
        };

        Product swimShorts = new Product
        {
            Id = 2,
            Name = "Jammers",
            Price = 12000.0,
            CategoryCode = 'B',
            InStock = true
        };

        Product trunks = new Product
        {
            Id = 3,
            Name = "Swim Trunks",
            Price = 1500.0,
            CategoryCode = 'B',
            InStock = false
        };

        
        Customer customer = new Customer
        {
            Id = 1,
            Name = "John Smith",
            Age = 21,
            Email = "john.smith@example.com",
            IsPremium = true
        };

       
        OrderItem item1 = new OrderItem
        {
            Product = goggles,
            Quantity = 2
        };

        OrderItem item2 = new OrderItem
        {
            Product = swimShorts,
            Quantity = 1
        };

       
        Order order = new Order
        {
            Id = 1001,
            Customer = customer,
            Items = new List<OrderItem> { item1, item2 },
            IsPaid = false
        };

       
        Console.WriteLine("=== Order #" + order.Id + " ===");
        Console.WriteLine("Customer: " + order.Customer.Name + " (Email: " + order.Customer.Email + ")");
        Console.WriteLine("Products:");

        foreach (var item in order.Items)
        {
            Console.WriteLine($"- {item.Product.Name} (price: {item.Product.Price} UAH, qty: {item.Quantity}) = {item.TotalPrice} UAH");
        }

        Console.WriteLine("Total amount: " + order.TotalAmount + " UAH");
        Console.WriteLine("Payment status: " + (order.IsPaid ? "Paid" : "Pending"));
    }
}
