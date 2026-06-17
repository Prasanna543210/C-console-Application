using System;
using System.Collections.Generic;

class Item
{
    public string Name;

    public Item(string name)
    {
        Name = name;
    }

    public void ShowName()
    {
        Console.WriteLine("Product Name : " + Name);
    }
}

class Product : Item
{
    public int Quantity;
    public double Price;

    public Product(string name, int quantity, double price)
        : base(name)
    {
        Quantity = quantity;
        Price = price;
    }

    public void DisplayProduct()
    {
        ShowName(); 

        Console.WriteLine("Quantity     : " + Quantity);
        Console.WriteLine("Price        : " + Price);
    }
}

class Program
{
    static List<Product> products = new List<Product>();

    static void Main()
    {
        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\nInventory System ");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Search Product");
            Console.WriteLine("4. Exit");

            Console.Write("\nEnter Choice : ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;

                case "2":
                    ViewProducts();
                    break;

                case "3":
                    SearchProduct();
                    break;

                case "4":
                    exit = true;
                    Console.WriteLine("Thank You!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }

    static void AddProduct()
    {
        Console.Write("\nEnter Product Name : ");
        string name = Console.ReadLine();

        Console.Write("Enter Quantity : ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Price : ");
        double price = Convert.ToDouble(Console.ReadLine());

        Product product = new Product(name, quantity, price);

        products.Add(product);

        Console.WriteLine("Product Added Successfully");
    }

    static void ViewProducts()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("\nNo Products Available");
            return;
        }

        Console.WriteLine("\nProducts");

        foreach (Product product in products)
        {
            product.DisplayProduct();
        }
    }

    static void SearchProduct()
    {
        Console.Write("\nEnter Product Name : ");
        string search = Console.ReadLine();

        bool found = false;

        foreach (Product product in products)
        {
            if (product.Name.ToLower().Contains(search.ToLower()))
            {
                product.DisplayProduct();
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("Product Not Found");
        }
    }
}