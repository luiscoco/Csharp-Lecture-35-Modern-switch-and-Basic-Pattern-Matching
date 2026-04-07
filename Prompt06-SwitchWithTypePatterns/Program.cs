object value = 42;

var description = value switch
{
    int number => $"Integer: {number}",
    string text => $"String: {text}",
    _ => "Unknown"
};

Console.WriteLine(description);

/*
How pattern matching works with types
- Each arm checks the runtime type of the object.
- If the type matches, the value is stored in a variable that you can use in that arm.

Why this is useful for flexible inputs
- One object parameter can hold different kinds of values.
- Pattern matching lets you handle each supported type clearly in one place.
*/
