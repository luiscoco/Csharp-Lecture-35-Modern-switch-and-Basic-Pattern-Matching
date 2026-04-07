Customer? customer = new("Ava", true, 120m);

var message = customer switch
{
    { IsVip: true, Price: var price } vip => $"VIP customer {vip.Name}: discounted price is {(price * 0.90m):C}.",
    { IsVip: false, Price: var price } regular => $"Regular customer {regular.Name}: standard price is {price:C}.",
    null => "Error: unknown customer."
};

Console.WriteLine(message);

/*
How business logic becomes cleaner
- Each pattern describes the kind of customer it handles.
- The VIP discount, regular price, and error case sit together in one readable expression.
*/

record Customer(string Name, bool IsVip, decimal Price);
