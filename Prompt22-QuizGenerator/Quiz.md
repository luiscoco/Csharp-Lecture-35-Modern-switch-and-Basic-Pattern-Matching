# Prompt 22 - Multiple Choice Quiz

## 1. What does a switch expression do?

A. Repeats code blocks
B. Returns a value based on matching rules
C. Declares a method
D. Creates a loop

Correct answer: B  
Explanation: A switch expression evaluates one input and returns the result from the first matching arm.

## 2. What does `_` usually represent in a switch expression?

A. A variable name
B. A namespace
C. A catch-all pattern
D. A comment marker

Correct answer: C  
Explanation: `_` matches any remaining value and acts like the default case.

## 3. Which version is more concise for value mapping?

A. `if`
B. `for`
C. Traditional `switch` statement
D. `switch` expression

Correct answer: D  
Explanation: A switch expression maps inputs to outputs directly without extra boilerplate.

## 4. What does `value is string text` do?

A. Converts every value to a string
B. Checks whether `value` is a string and stores it in `text`
C. Declares two variables
D. Compares two strings

Correct answer: B  
Explanation: It is a type pattern that both checks the type and creates a typed variable.

## 5. Which arm uses a relational pattern?

A. `string text => text`
B. `< 10 => "Small"`
C. `_ => "Other"`
D. `null => "Missing"`

Correct answer: B  
Explanation: `< 10` compares the input against a numeric boundary.

## 6. What does `>= 10 and < 20` mean?

A. The value can be anything
B. The value must satisfy both comparisons
C. The value must satisfy one comparison
D. The value must be null

Correct answer: B  
Explanation: `and` requires both parts of the pattern to be true.

## 7. What does `or` do in a pattern?

A. Requires both sides to match
B. Stops compilation
C. Matches if either side matches
D. Creates a new variable

Correct answer: C  
Explanation: `or` broadens the rule so one of multiple patterns can succeed.

## 8. Which case is best for handling missing data?

A. `null => "No value"`
B. `0 => "No value"`
C. `"" => "No value"`
D. `false => "No value"`

Correct answer: A  
Explanation: `null` explicitly handles the absence of a value reference.

## 9. Why are null checks important?

A. They improve font size
B. They prevent errors from using missing values
C. They remove all warnings
D. They replace methods

Correct answer: B  
Explanation: Accessing members on null can cause runtime failures.

## 10. What does `when` add to a pattern?

A. A loop
B. A guard condition
C. A namespace
D. A constructor

Correct answer: B  
Explanation: `when` adds an extra boolean test after a pattern matches.

## 11. Which example uses a type pattern?

A. `>= 65 => "Senior"`
B. `null => "Empty"`
C. `int number => $"Integer: {number}"`
D. `_ => "Other"`

Correct answer: C  
Explanation: `int number` checks the runtime type and stores the matched value.

## 12. What is a good reason to use switch expressions?

A. They make simple branching rules easier to read
B. They replace all classes
C. They only work with strings
D. They remove the need for variables

Correct answer: A  
Explanation: They are especially useful when one input maps to one result.

## 13. What happens if no earlier arm matches and `_` exists?

A. The program always crashes
B. `_` handles the remaining input
C. The previous arm runs again
D. The switch becomes a loop

Correct answer: B  
Explanation: `_` is the fallback arm.

## 14. Which expression best classifies even and odd with a guard?

A. `var n when n % 2 == 0 => "Even"`
B. `for n when n % 2 == 0 => "Even"`
C. `switch if n % 2 == 0`
D. `_ when even`

Correct answer: A  
Explanation: `var n when ...` captures the value and applies a guard condition.

## 15. What is pattern matching in plain English?

A. Drawing shapes on screen
B. Checking whether data fits a rule and then using the matched parts
C. Repeating the same string
D. Turning code into comments

Correct answer: B  
Explanation: Pattern matching compares data to a shape or rule and lets your code react clearly.
