# Lecture 35 Practice Prompts

This workspace contains one folder per prompt.

- Prompts that ask for runnable C# code contain a small `.NET 10` console app with a `.csproj` and `Program.cs`.
- Prompts that are explanation-only, quiz-style, or Codex-practice prompts contain markdown files instead of runnable projects.

To run any console app, use:

```powershell
dotnet run --project .\Prompt01-BasicSwitchExpression\Prompt01-BasicSwitchExpression.csproj
```

To build every runnable project in the workspace, use:

```powershell
Get-ChildItem -Recurse -Filter *.csproj | ForEach-Object { dotnet build $_.FullName }
```
