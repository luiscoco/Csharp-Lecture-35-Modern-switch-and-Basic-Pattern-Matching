# Prompt 24 - Mental Model Explanation

Think of a switch expression like a small decision table.

- You give it one input.
- It checks the rules from top to bottom.
- The first matching rule produces the answer.

That is why it feels like a tiny rule engine. Each arm is one rule.

```csharp
var text = number switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};
```

Pattern matching in plain English:

- "Does this value look like this rule?"
- If yes, use it in that matching shape.

Examples:

- `int n` means "if this value is an integer, call it `n`."
- `null` means "if there is no value at all."
- `>= 10 and < 20` means "if the number is inside this range."

So switch expressions are the rule table, and pattern matching is the way each rule recognizes the input.
