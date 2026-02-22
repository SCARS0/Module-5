using System;
using System.Collections.Generic;

public class Product : ICloneable
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public object Clone()
    {
        return new Product(Name, Price, Quantity);
    }
}

public class Discount : ICloneable
{
    public string Description { get; set; }
    public double Percentage { get; set; }

    public Discount(string description, double percentage)
    {
        Description = description;
        Percentage = percentage;
    }

    public object Clone()
    {
        return new Discount(Description, Percentage);
    }
}

public class Order : ICloneable
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Discount> Discounts { get; set; } = new List<Discount>();

    public double DeliveryCost { get; set; }
    public string PaymentMethod { get; set; }

    public void AddProduct(Product product)
    {
        Products.Add(product);
    }

    public void AddDiscount(Discount discount)
    {
        Discounts.Add(discount);
    }

    public double CalculateTotal()
    {
        double total = 0;

        foreach (var product in Products)
            total += product.Price * product.Quantity;

        foreach (var discount in Discounts)
            total -= total * (discount.Percentage / 100);

        total += DeliveryCost;

        return total;
    }

    public object Clone()
    {
        Order clonedOrder = new Order();

        clonedOrder.DeliveryCost = DeliveryCost;
        clonedOrder.PaymentMethod = PaymentMethod;

        foreach (var product in Products)
            clonedOrder.Products.Add((Product)product.Clone());

        foreach (var discount in Discounts)
            clonedOrder.Discounts.Add((Discount)discount.Clone());

        return clonedOrder;
    }

    public void ShowOrder()
    {
        Console.WriteLine("----- ORDER -----");

        foreach (var p in Products)
            Console.WriteLine($"{p.Name} x{p.Quantity} = {p.Price}");

        Console.WriteLine($"Delivery: {DeliveryCost}");
        Console.WriteLine($"Payment: {PaymentMethod}");

        foreach (var d in Discounts)
            Console.WriteLine($"Discount: {d.Description} ({d.Percentage}%)");

        Console.WriteLine($"TOTAL: {CalculateTotal()}");
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Order templateOrder = new Order();
        templateOrder.AddProduct(new Product("Laptop", 1000, 1));
        templateOrder.AddProduct(new Product("Mouse", 25, 2));

        templateOrder.AddDiscount(
            new Discount("New Customer", 10)
        );

        templateOrder.DeliveryCost = 20;
        templateOrder.PaymentMethod = "Credit Card";

        templateOrder.ShowOrder();

        Order clonedOrder =
            (Order)templateOrder.Clone();

        clonedOrder.PaymentMethod = "PayPal";
        clonedOrder.Products[0].Quantity = 2;

        clonedOrder.ShowOrder();

        templateOrder.ShowOrder();
    }
}