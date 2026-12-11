
using System;
using System.Linq;

public class SalesAnalyzer
{
    public static void AnalyzeSales()
    {
        var orders = SalesData.GetOrders();

        // 1. Display all orders
        Console.WriteLine("\nALL ORDERS:");

        Console.WriteLine(string.Join("\n",
            orders.Select(o =>
                $"{o.OrderId} - {o.CustomerName} - {o.Category} - {o.TotalAmount} - Delivered: {o.IsDelivered}"
            )));

        // 2. Retrieve delivered orders
        Console.WriteLine("\nDELIVERED ORDERS:");

        var deliveredOrders = orders.Where(o => o.IsDelivered);

        Console.WriteLine(string.Join("\n",
            deliveredOrders.Select(o => o.CustomerName)));

        // 3. Retrieve orders above 500
        Console.WriteLine("\nORDERS ABOVE 500:");

        var highValueOrders = orders.Where(o => o.TotalAmount > 500);

        Console.WriteLine(string.Join("\n",
            highValueOrders.Select(o =>
                $"{o.CustomerName} - {o.TotalAmount}")));

        // 4. Sort orders by amount
        Console.WriteLine("\nORDERS IN DESCENDING ORDER:");

        var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);

        Console.WriteLine(string.Join("\n",
            sortedOrders.Select(o =>
                $"{o.CustomerName} - {o.TotalAmount}")));

        // 5. Group orders by category
        Console.WriteLine("\nCATEGORY-WISE SALES:");

        var categorySales = orders.GroupBy(o => o.Category);

        Console.WriteLine(string.Join("\n",
            categorySales.Select(g =>
                $"{g.Key} - {g.Sum(o => o.TotalAmount)}")));

        // 6. Calculate total sales
        Console.WriteLine("\nTOTAL SALES:");

        Console.WriteLine(orders.Sum(o => o.TotalAmount));

        // 7. Calculate average order amount
        Console.WriteLine("\nAVERAGE ORDER AMOUNT:");

        Console.WriteLine(orders.Average(o => o.TotalAmount));

        // 8. Find maximum order amount
        Console.WriteLine("\nHIGHEST ORDER:");

        Console.WriteLine(orders.Max(o => o.TotalAmount));

        // 9. Find minimum order amount
        Console.WriteLine("\nLOWEST ORDER:");

        Console.WriteLine(orders.Min(o => o.TotalAmount));
    }
}
