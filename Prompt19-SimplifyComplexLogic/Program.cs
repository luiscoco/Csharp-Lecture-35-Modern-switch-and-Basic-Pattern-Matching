object? order = new OnlineOrder(150m, true);

Console.WriteLine($"Legacy result: {DescribeOrderLegacy(order)}");
Console.WriteLine($"Refactored result: {DescribeOrderModern(order)}");

/*
Improvements
- The refactored version turns nested conditionals into a readable list of cases.
- Property patterns make the important business facts explicit, such as Total >= 100 and IsExpress.
- The result is shorter, easier to extend, and easier to review.
*/

static string DescribeOrderLegacy(object? order)
{
    if (order == null)
    {
        return "No order";
    }

    if (order is OnlineOrder online)
    {
        if (online.Total >= 100 && online.IsExpress)
        {
            return "Online order: free express shipping";
        }

        if (online.Total >= 100)
        {
            return "Online order: free standard shipping";
        }

        return "Online order: paid shipping";
    }

    if (order is StoreOrder store)
    {
        if (store.IsPickup)
        {
            return "Store order: pickup";
        }

        return "Store order: counter service";
    }

    return "Unknown order";
}

static string DescribeOrderModern(object? order) => order switch
{
    OnlineOrder { Total: >= 100, IsExpress: true } => "Online order: free express shipping",
    OnlineOrder { Total: >= 100 } => "Online order: free standard shipping",
    OnlineOrder => "Online order: paid shipping",
    StoreOrder { IsPickup: true } => "Store order: pickup",
    StoreOrder => "Store order: counter service",
    null => "No order",
    _ => "Unknown order"
};

record OnlineOrder(decimal Total, bool IsExpress);
record StoreOrder(bool IsPickup);
