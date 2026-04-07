Console.Write("Type something and press Enter: ");
string? input = Console.ReadLine();

var message = input switch
{
    null => "No input was received. The input stream may have ended.",
    "" => "You pressed Enter without typing anything.",
    string text => $"You entered: {text}"
};

Console.WriteLine(message);

/*
This example is beginner friendly because it handles the risky null case first,
then gives a clear message for valid text input.
*/
