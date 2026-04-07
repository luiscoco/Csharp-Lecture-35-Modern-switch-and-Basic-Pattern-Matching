var number = 11;

var result = number switch
{
    var n when n % 2 == 0 => "Even",
    _ => "Odd"
};

Console.WriteLine($"{number} is {result}.");

/*
What a guard condition is
- A guard condition is an extra boolean test that must also be true after a pattern matches.

How when works
- var n matches the current value and stores it in n.
- when n % 2 == 0 filters that match so only even numbers use the first arm.
*/
