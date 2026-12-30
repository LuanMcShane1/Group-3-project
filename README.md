# Quiz System

[![Build and test](https://github.com/LuanMcShane1/Group-3-project/actions/workflows/ci.yml/badge.svg)](https://github.com/LuanMcShane1/Group-3-project/actions/workflows/ci.yml)

A console quiz app in C# (.NET 10). Admins manage categories and multiple-choice questions, and students take quizzes and get a score.

```
Question 1 of 2 [Easy]
Which structure removes the last item added first?
  1) Queue
  2) Stack
  3) Tree
  4) Array
Your answer: 2
Correct!
```

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
git clone https://github.com/LuanMcShane1/Group-3-project.git
cd Group-3-project
dotnet run --project src/QuizSystemApp
```

Choose **Student** to take a quiz. To try the admin side, log in with the demo account: `admin` and `admin123`.

Run the tests with `dotnet test`.

## Design

```mermaid
classDiagram
    User <|-- Admin
    QuizSystem o-- Admin
    QuizSystem o-- Category
    Category o-- Question
    QuizAttempt --> Question
    class User { Username; PasswordHash; Login() }
    class Category { CategoryName; Questions }
    class Question { QuestionText; QuestionOptions; IsCorrect() }
    class QuizAttempt { Score; Percentage; Answer() }
```

| Folder | What it does |
| --- | --- |
| `Models` | Users, categories and questions |
| `Services` | The rules: logging in, managing questions, scoring and password hashing |
| `Menus` | Everything that reads from or writes to the console |

Keeping the console code separate means the rules can be tested without anyone typing.

**Passwords** are hashed with PBKDF2-SHA256, using a random salt and 600,000 iterations. They're hidden while you type and never stored.

## Limitations

- Everything is kept in memory, so changes are lost when the app closes.
- There is one demo admin account and no way to add more.

## Background

This began as Group 3's coursework at Ulster University, which covered the admin features. Student mode, password hashing and the tests were added afterwards.
