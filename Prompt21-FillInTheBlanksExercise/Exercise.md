# Prompt 21 - Fill In The Blanks

Fill in the 10 blanks.

```csharp
int number = 12;
string? input = null;
object value = "hello";

var numberText = number switch
{
    ___1___ => "Less than ten",
    ___2___ and < 20 => "Between ten and nineteen",
    ___3___ => "Twenty or more"
};

var typeText = value switch
{
    int n => $"Integer: {n}",
    ___4___ text => $"String: {text}",
    ___5___ => "Unknown"
};

var nullText = input switch
{
    ___6___ => "No value",
    string text => text
};

var evenOdd = number switch
{
    var n ___7___ n % 2 == 0 => "Even",
    ___8___ => "Odd"
};

bool matches = value is ___9___ greeting && greeting.Length > ___10___;
```
