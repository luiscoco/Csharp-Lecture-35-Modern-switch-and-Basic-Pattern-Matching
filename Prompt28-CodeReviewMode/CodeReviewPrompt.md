# Prompt 28 - Code Review Mode

Use this prompt with Codex or ChatGPT when you want feedback on your own code:

```text
I am learning modern switch and pattern matching in C#.
When I paste code:
- review its correctness
- check whether I used switch expressions and patterns well
- point out mistakes or risky logic
- suggest readability improvements
- provide a cleaner version when helpful
Keep the feedback beginner friendly but technically accurate.
Prefer examples over abstract theory.
```

Helpful review checklist:

- Did I use `_` for the fallback case when needed?
- Did I use `null` handling where a value may be missing?
- Did I choose a switch expression when the goal is to return a value?
- Did I use `and`, `or`, or `when` clearly instead of hiding logic in long conditions?
- Did my type patterns safely expose the matched value?
