string? value = null;

var result = value switch
{
    null => "No value",
    string text => text
};

Console.WriteLine(result);

/*
What null means
- null means the variable does not currently point to an actual object or string value.

Why null checks are important
- Using a null value without checking can cause runtime errors.
- Pattern matching makes the null case explicit and easy to handle.
*/
