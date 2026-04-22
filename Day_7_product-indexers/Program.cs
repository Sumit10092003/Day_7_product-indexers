using System;
using System.Collections.Generic;

// Product class
class Product
{
    private string name;
    private double price;
    private int quantity;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Price cannot be negative!");
            }
            else
            {
                price = value;
            }
        }
    }

    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Quantity cannot be negative!");
            }
            else
            {
                quantity = value;
            }
        }
    }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}

// Inventory class with indexer
class Inventory
{
    private List<Product> products = new List<Product>();

    public void AddProduct(Product p)
    {
        products.Add(p);
    }

    // Indexer
    public Product this[int index]
    {
        get
        {
            if (index >= 0 && index < products.Count)
                return products[index];
            else
                throw new IndexOutOfRangeException("Invalid index!");
        }
        set
        {
            if (index >= 0 && index < products.Count)
                products[index] = value;
            else
                throw new IndexOutOfRangeException("Invalid index!");
        }
    }

    public void Display()
    {
        for (int i = 0; i < products.Count; i++)
        {
            Console.WriteLine($"{i}: {products[i].Name} - {products[i].Price} - {products[i].Quantity}");
        }
    }

    public int Count()
    {
        return products.Count;
    }
}

// Main program
class Program
{
    static void Main()
    {
        Inventory inventory = new Inventory();

        Console.Write("Enter number of products: ");
        int n = int.Parse(Console.ReadLine());

        // Taking input
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nEnter details for product {i + 1}:");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            inventory.AddProduct(new Product(name, price, qty));
        }

        Console.WriteLine("\nAll Products:");
        inventory.Display();

        // Access using indexer
        Console.Write("\nEnter index to view product: ");
        int index = int.Parse(Console.ReadLine());

        Console.WriteLine($"Product: {inventory[index].Name}, {inventory[index].Price}, {inventory[index].Quantity}");

        // Modify using indexer
        Console.Write("\nEnter index to update product: ");
        int updateIndex = int.Parse(Console.ReadLine());

        Console.Write("New Name: ");
        string newName = Console.ReadLine();

        Console.Write("New Price: ");
        double newPrice = double.Parse(Console.ReadLine());

        Console.Write("New Quantity: ");
        int newQty = int.Parse(Console.ReadLine());

        inventory[updateIndex] = new Product(newName, newPrice, newQty);

        Console.WriteLine("\nUpdated Product List:");
        inventory.Display();
    }
}