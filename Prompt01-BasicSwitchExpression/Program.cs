var number = 2;

// A switch expression checks an input against cases and returns a value.
var text = number switch
{
    1 => "One",
    2 => "Two",
    // _ is the catch-all pattern, so it works like the default case.
    _ => "Other"
};

Console.WriteLine($"The number {number} becomes \"{text}\".");
