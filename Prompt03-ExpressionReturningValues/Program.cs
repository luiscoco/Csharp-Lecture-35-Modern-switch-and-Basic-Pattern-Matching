var number = 1;

var result = number switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};

Console.WriteLine($"Switch expression result: {result}");

/*
Why switch expressions return values
- A switch expression is designed to produce one result for one input.
- That result can be stored in a variable and used later in the program.

How this differs from a traditional switch
- A traditional switch statement performs actions inside case blocks.
- A switch expression focuses on choosing and returning a value.
*/
