var number = 2;

string traditionalText;

switch (number)
{
    case 1:
        traditionalText = "One";
        break;
    case 2:
        traditionalText = "Two";
        break;
    default:
        traditionalText = "Other";
        break;
}

var modernText = number switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};

Console.WriteLine($"Traditional switch statement: {traditionalText}");
Console.WriteLine($"Modern switch expression: {modernText}");

/*
Differences
- The traditional switch statement runs blocks of code and usually needs break statements.
- The modern switch expression returns a value directly, so it fits naturally into an assignment.
- The modern version is more concise because each case maps straight to a result without extra boilerplate.
*/
