Console.WriteLine("Lecture 35 Recap Project");
Console.WriteLine();

// Section 1: switch expressions
ShowSwitchExpressionExample();
Console.WriteLine();

// Section 2: type pattern matching
ShowTypePatternExample();
Console.WriteLine();

// Section 3: relational patterns
ShowRelationalPatternExample();
Console.WriteLine();

// Section 4: logical patterns
ShowLogicalPatternExample();
Console.WriteLine();

// Section 5: null handling
ShowNullHandlingExample();
Console.WriteLine();

// Section 6: when clauses
ShowWhenClauseExample();

static void ShowSwitchExpressionExample()
{
    var number = 2;
    var text = number switch
    {
        1 => "One",
        2 => "Two",
        _ => "Other"
    };

    Console.WriteLine($"Switch expression: {number} -> {text}");
}

static void ShowTypePatternExample()
{
    object value = "Hello";

    var description = value switch
    {
        int number => $"Integer: {number}",
        string text => $"String: {text}",
        _ => "Unknown"
    };

    Console.WriteLine($"Type pattern: {description}");
}

static void ShowRelationalPatternExample()
{
    var score = 77;

    var grade = score switch
    {
        < 50 => "Fail",
        >= 50 and < 75 => "Pass",
        _ => "Excellent"
    };

    Console.WriteLine($"Relational pattern: score {score} -> {grade}");
}

static void ShowLogicalPatternExample()
{
    var age = 30;

    var category = age switch
    {
        < 18 => "Minor",
        >= 18 and < 65 => "Adult",
        _ => "Senior"
    };

    Console.WriteLine($"Logical pattern: age {age} -> {category}");
}

static void ShowNullHandlingExample()
{
    string? name = null;

    var result = name switch
    {
        null => "No name provided",
        string text => text
    };

    Console.WriteLine($"Null handling: {result}");
}

static void ShowWhenClauseExample()
{
    var number = 9;

    var result = number switch
    {
        var n when n % 3 == 0 => "Divisible by 3",
        _ => "Not divisible by 3"
    };

    Console.WriteLine($"When clause: {number} -> {result}");
}
