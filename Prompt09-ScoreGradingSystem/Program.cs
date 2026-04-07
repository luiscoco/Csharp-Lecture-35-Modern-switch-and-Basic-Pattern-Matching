var score = 82;

var grade = score switch
{
    < 50 => "Fail",
    >= 50 and < 75 => "Pass",
    >= 75 => "Excellent"
};

Console.WriteLine($"Score {score} gives grade: {grade}");

/*
Why switch expressions improve readability over if/else
- Each rule sits on its own line, so the grading logic reads like a list of decisions.
- You can scan the cases from top to bottom without tracing several nested branches.
*/
