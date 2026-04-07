var number = 15;

var classification = number switch
{
    < 10 => "Less than 10",
    >= 10 and < 20 => "Between 10 and 20",
    _ => "20 or more"
};

Console.WriteLine($"{number} is classified as: {classification}");

/*
Relational operators in switch expressions
- Patterns such as < 10 or >= 10 compare the input to fixed values.

How and works
- and joins two required conditions together.
- >= 10 and < 20 means the number must satisfy both checks at the same time.
*/
