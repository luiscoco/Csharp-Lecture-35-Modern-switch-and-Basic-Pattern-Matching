object value = "Pattern matching";

if (value is string text)
{
    Console.WriteLine($"The string is \"{text}\".");
    Console.WriteLine($"Its length is {text.Length}.");
}
else
{
    Console.WriteLine("The value is not a string.");
}

/*
What "is string text" means
- is checks whether the object is really a string at runtime.
- If it is, the string is stored in the variable named text.

Why this is useful
- You can test the type and get a strongly typed variable in one step.
- That means you can safely use string members like Length without extra casting.
*/
