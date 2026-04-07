var temperature = 24;

var description = temperature switch
{
    < 0 => "Freezing",
    >= 0 and < 20 => "Cold",
    >= 20 and < 30 => "Warm",
    _ => "Hot"
};

Console.WriteLine($"{temperature}°C is classified as: {description}");

/*
How ranges are implemented
- Each arm uses relational patterns like < 0 or >= 20 and < 30.
- Those rules define clear non-overlapping ranges.

Why switch expressions are ideal here
- The temperature rules read like a compact decision table.
- Each range maps directly to one output string.
*/
