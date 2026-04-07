int number = 2;

var text = number switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};

Console.WriteLine(text);
