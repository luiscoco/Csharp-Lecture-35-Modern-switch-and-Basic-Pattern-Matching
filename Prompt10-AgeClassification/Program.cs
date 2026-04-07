var age = 70;

var category = age switch
{
    < 18 => "Minor",
    >= 18 and < 65 => "Adult",
    >= 65 => "Senior"
};

Console.WriteLine($"Age {age} is classified as: {category}");

/*
The use of and
- and combines multiple required comparisons into one pattern.

How multiple conditions are combined
- >= 18 and < 65 means the age must be at least 18 and also less than 65.
- This makes range checks short and readable.
*/
