var number = 12;

var result = number switch
{
    var n when n % 3 == 0 => "Divisible by 3",
    _ => "Not divisible by 3"
};

Console.WriteLine($"{number}: {result}");

/*
Step by step
- var n captures the current number in a local variable.
- when n % 3 == 0 checks whether there is no remainder after division by 3.
- If that condition is false, the _ arm handles every other number.
*/
