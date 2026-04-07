# Prompt 23 - Teach Me Like a Tutor

## 1. Switch Expressions

Simple idea: one input goes in, one result comes out.

```csharp
int number = 2;

var text = number switch
{
    1 => "One",
    2 => "Two",
    _ => "Other"
};
```

Small exercise: change the code so `3` returns `"Three"`.

## 2. Type Patterns

Simple idea: check what kind of value you have.

```csharp
object value = "hello";

var result = value switch
{
    string text => $"String: {text}",
    int number => $"Integer: {number}",
    _ => "Unknown"
};
```

Small exercise: add a case for `double`.

## 3. Relational Patterns

Simple idea: compare values with rules like `<`, `>`, `>=`, and `<=`.

```csharp
int score = 72;

var grade = score switch
{
    < 50 => "Fail",
    >= 50 and < 75 => "Pass",
    _ => "Excellent"
};
```

Small exercise: add a rule for `"Perfect"` when the score is `100`.

## 4. Logical Patterns

Simple idea: combine multiple rules with `and` or `or`.

```csharp
int age = 30;

var category = age switch
{
    < 18 => "Minor",
    >= 18 and < 65 => "Adult",
    _ => "Senior"
};
```

Small exercise: write a rule that treats age `13` to `17` as `"Teen"`.

## 5. Null Handling

Simple idea: handle missing values safely.

```csharp
string? name = null;

var message = name switch
{
    null => "No name",
    string text => text
};
```

Small exercise: change the non-null case so it prints `Hello, name`.

## 6. When Clauses

Simple idea: add an extra condition after a pattern matches.

```csharp
int number = 8;

var result = number switch
{
    var n when n % 2 == 0 => "Even",
    _ => "Odd"
};
```

Small exercise: change it so numbers divisible by `3` return `"Divisible by 3"`.
