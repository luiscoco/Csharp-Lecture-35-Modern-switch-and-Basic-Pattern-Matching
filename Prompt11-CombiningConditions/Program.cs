var number = 14;

var description = (number, number % 2 == 0) switch
{
    (>= 0 and < 10, true) => "Small even",
    (< 0 or >= 10, true) => "Large even",
    (_, false) => "Odd"
};

Console.WriteLine($"{number} is classified as: {description}");

/*
Condition guide
- >= 0 and < 10 uses and, so both parts must be true for "Small even".
- < 0 or >= 10 uses or, so either side can match for "Large even".
- (_, false) means any number with an odd remainder check becomes "Odd".
*/
