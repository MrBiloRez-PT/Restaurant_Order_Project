using System.Text;
using RestaurantOrder;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Restaurant_Order_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ensure console uses UTF-8 so the euro sign displays correctly
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Queue<Order> orderQueue = new Queue<Order>();
            int orderCounter = 10;
            bool running = true;

            var menu = new List<MenuItem>
            {
                new MenuItem("Burger", 5.50m),
                new MenuItem("Pizza", 7.00m),
                new MenuItem("Salad", 4.50m),
                new MenuItem("Pasta", 6.00m),
                new MenuItem("Tacos", 3.50m),
                new MenuItem("Steak", 12.00m),
                new MenuItem("Ice Cream", 2.50m),
                new MenuItem("Coffee", 1.50m),
                new MenuItem("Water", 1.00m),
                new MenuItem("Juice", 2.00m),
                new MenuItem("Wine", 4.50m),
            };

            // Staged order — kept internally but not shown in the header
            // adicionar mesas (disponibilidade) e atribuir cada order para cada mesa 
            // time expected for each order 
            var stagedItems = new List<MenuItem>();

            while (running)
            {
                Console.Clear(); // clear screen each iteration
                Console.WriteLine("Restaurant Order System\n");
                Console.WriteLine("1. Menu");
                Console.WriteLine("2. View Pending Orders");
                Console.WriteLine("3. Process Order");
                Console.WriteLine("4. Total");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "1")
                {
                    bool inMenu = true;

                    while (inMenu)
                    {
                        Console.Clear();
                        Console.WriteLine("Restaurant Order System\n");

                        Console.WriteLine("\n--- Menu ---");
                        for (int i = 0; i < menu.Count; i++)
                        {
                            var m = menu[i];
                            Console.WriteLine($"{i + 1}. {m.Name} - {m.Price:F2}€");
                        }

                        Console.WriteLine();
                        Console.WriteLine("Type number or name to add.");
                        Console.WriteLine("'c' - confirm and enqueue order");
                        Console.WriteLine("'v' - return to main menu (keeps staged order)");
                        Console.WriteLine("'l' - clear staged order");
                        Console.Write("Choice: ");

                        string input = Console.ReadLine()?.Trim() ?? "";

                        if (string.IsNullOrEmpty(input))
                            continue;

                        // Confirm order
                        if (input.Equals("c", StringComparison.OrdinalIgnoreCase) || input.Equals("confirm", StringComparison.OrdinalIgnoreCase))
                        {
                            if (stagedItems.Count > 0)
                            {
                                Order newOrder = new Order { Id = orderCounter++, Items = new List<MenuItem>(stagedItems) };
                                orderQueue.Enqueue(newOrder);
                                var itemsText = string.Join(", ", newOrder.Items.Select(i => $"{i.Name} ({i.Price:F2}€)"));
                                Console.WriteLine($"\nOrder #{newOrder.Id} queued: {itemsText} - Total: {newOrder.Total:F2}€");
                                stagedItems.Clear();
                            }
                            else
                            {
                                Console.WriteLine("\nNo staged items to confirm.");
                            }

                            Console.WriteLine("Press Enter to continue...");
                            Console.ReadLine();
                            inMenu = false; // return to main menu after confirmation
                            continue;
                        }

                        // Return to main menu keeping staging
                        if (input.Equals("v", StringComparison.OrdinalIgnoreCase) || input.Equals("back", StringComparison.OrdinalIgnoreCase))
                        {
                            inMenu = false;
                            continue;
                        }

                        // Clear staging
                        if (input.Equals("l", StringComparison.OrdinalIgnoreCase) || input.Equals("clear", StringComparison.OrdinalIgnoreCase))
                        {
                            stagedItems.Clear();
                            Console.WriteLine("\nStaged order cleared.");
                            Console.WriteLine("Press Enter to continue...");
                            Console.ReadLine();
                            continue;
                        }

                        // Select item by number or name
                        MenuItem selectedFood = null;
                        if (int.TryParse(input, out int index))
                        {
                            if (index >= 1 && index <= menu.Count)
                                selectedFood = menu[index - 1];
                        }
                        else
                        {
                            selectedFood = menu.FirstOrDefault(item => string.Equals(item.Name, input, StringComparison.OrdinalIgnoreCase));
                        }

                        if (selectedFood != null)
                        {
                            stagedItems.Add(selectedFood);
                            decimal stagedTotal = stagedItems.Sum(i => i.Price);
                            Console.WriteLine($"\n{selectedFood.Name} ({selectedFood.Price:F2}€) added to staging. Current total: {stagedTotal:F2}€");
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid selection.");
                        }

                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                    }
                }
                else if (choice == "2")
                {
                    // View Pending Orders
                    Console.WriteLine($"\nPending Orders: {orderQueue.Count}");
                    if (orderQueue.Count == 0)
                    {
                        Console.WriteLine("No pending orders.");
                    }
                    else
                    {
                        foreach (var order in orderQueue)
                        {
                            var itemsText = string.Join(", ", order.Items.Select(i => $"{i.Name} ({i.Price:F2}€)"));
                            Console.WriteLine($"Order #{order.Id}: {itemsText} - Total: {order.Total:F2}€");
                        }
                    }

                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                else if (choice == "3")
                {
                    // Process next order
                    if (orderQueue.Count > 0)
                    {
                        Order completed = orderQueue.Dequeue();
                        var itemsText = string.Join(", ", completed.Items.Select(i => $"{i.Name} ({i.Price:F2}€)"));
                        Console.WriteLine($"\nOrder #{completed.Id} is ready! Items: {itemsText}. Total: {completed.Total:F2}€");
                    }
                    else
                    {
                        Console.WriteLine("\nNo pending orders to process.");
                    }

                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                else if (choice == "4")
                {
                    // Totals for pending orders
                    if (orderQueue.Count == 0)
                    {
                        Console.WriteLine("\nNo pending orders.");
                    }
                    else
                    {
                        decimal grandTotal = 0m;
                        Console.WriteLine("\nTotals for pending orders:");
                        foreach (var order in orderQueue)
                        {
                            Console.WriteLine($"Order #{order.Id}: Total: {order.Total:F2}€");
                            grandTotal += order.Total;
                        }

                        Console.WriteLine($"\nGrand total for all pending orders: {grandTotal:F2}€");
                    }

                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                else if (choice == "5")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("\nInvalid selection.");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
            }
        }
    }
}

namespace RestaurantOrder
{
    public class MenuItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public MenuItem(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString() => $"{Name} - {Price:F2}€";
    }

    public class Order
    {
        public int Id { get; set; }
        public List<MenuItem> Items { get; set; } = new List<MenuItem>();
        public decimal Total => Items.Sum(i => i.Price);
    }
}