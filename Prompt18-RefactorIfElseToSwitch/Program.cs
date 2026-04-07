var severity = 3;

var before = GetPriorityWithIfElse(severity);
var after = GetPriorityWithSwitch(severity);

Console.WriteLine($"If/else result: {before}");
Console.WriteLine($"Switch expression result: {after}");

/*
Before vs after
- The if/else version works, but you have to read each branch as a separate statement block.
- The switch expression shows the same mapping as a short set of rules.

Readability improvements
- The modern version removes repeated "return" checks in multiple branches.
- It is easier to scan because every input maps directly to one output.
*/

static string GetPriorityWithIfElse(int severity)
{
    if (severity == 1)
    {
        return "Low";
    }
    else if (severity == 2)
    {
        return "Medium";
    }
    else if (severity == 3)
    {
        return "High";
    }
    else
    {
        return "Unknown";
    }
}

static string GetPriorityWithSwitch(int severity) => severity switch
{
    1 => "Low",
    2 => "Medium",
    3 => "High",
    _ => "Unknown"
};
