var number = 7;

var text = number switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};

Console.WriteLine($"The result for {number} is \"{text}\".");

/*
What _ means
- _ is the discard pattern. Here it means "match anything that is left over."

Why it is required
- The switch expression needs a result for every possible input.
- _ makes sure unexpected values still get handled.
*/
