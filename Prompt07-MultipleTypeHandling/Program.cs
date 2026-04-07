object value = 3.14159;

var message = value switch
{
    // If the object is an int, double it.
    int number => $"Integer doubled: {number * 2}",

    // If the object is a string, convert it to uppercase.
    string text => $"String in uppercase: {text.ToUpperInvariant()}",

    // If the object is a double, round it to two decimal places.
    double amount => $"Double rounded: {Math.Round(amount, 2)}",

    // Handle anything else that does not match.
    _ => "Unsupported type"
};

Console.WriteLine(message);
