using QuizSystemApp.Models;
using QuizSystemApp.Services;

namespace QuizSystemApp.Menus;

public class AdminMenu
{
    private readonly QuizSystem _system;
    private readonly Admin _admin;

    public AdminMenu(QuizSystem system, Admin admin)
    {
        _system = system;
        _admin = admin;
    }

    public void Show() => RunMenu($"ADMIN MENU (Logged in: {_admin.Username})", "Log out",
        ("Manage categories", ManageCategories),
        ("Manage questions", ManageQuestions));

    private void ManageCategories() => RunMenu("CATEGORIES", "Back",
        ("View categories", ViewCategories),
        ("Add category", AddCategory),
        ("Update category", UpdateCategory),
        ("Remove category", RemoveCategory));

    private void ManageQuestions() => RunMenu("QUESTIONS", "Back",
        ("View all questions", ViewAllQuestions),
        ("Add question", AddQuestion),
        ("Update question", UpdateQuestion),
        ("Remove question", RemoveQuestion));

    /// <summary>Shows numbered actions until the user picks 0.</summary>
    private static void RunMenu(string title, string exitLabel, params (string Label, Action Run)[] items)
    {
        while (true)
        {
            Console.WriteLine($"\n=== {title} ===");
            for (var i = 0; i < items.Length; i++) Console.WriteLine($"{i + 1}) {items[i].Label}");
            Console.WriteLine($"0) {exitLabel}");

            var choice = Prompt.Number("Choose", 0, items.Length);
            if (choice == 0) return;
            items[choice - 1].Run();
        }
    }

    /* ---------- Categories ---------- */

    private void ViewCategories()
    {
        Console.WriteLine();
        foreach (var category in _system.Categories) Console.WriteLine(category);
    }

    private Category? AskForCategory()
    {
        ViewCategories();
        var category = _system.FindCategory(Prompt.Number("Category ID"));
        if (category == null) Console.WriteLine("Category not found.");
        return category;
    }

    private void AddCategory()
    {
        _system.AddCategory(Prompt.Text("Category name"), Prompt.Text("Category description"));
        Console.WriteLine("Category added.");
    }

    private void UpdateCategory()
    {
        if (AskForCategory() is not { } category) return;

        category.CategoryName = Prompt.Optional($"New name (Enter to keep '{category.CategoryName}')") ?? category.CategoryName;
        category.CategoryDescription = Prompt.Optional("New description (Enter to keep current)") ?? category.CategoryDescription;
        Console.WriteLine("Category updated.");
    }

    private void RemoveCategory()
    {
        if (AskForCategory() is not { } category) return;

        if (category.Questions.Count > 0 && !Confirm($"This also removes its {category.Questions.Count} question(s). Continue?")) return;
        _system.Categories.Remove(category);
        Console.WriteLine("Category removed.");
    }

    /* ---------- Questions ---------- */

    private void ViewAllQuestions()
    {
        foreach (var category in _system.Categories)
        {
            Console.WriteLine($"\n{category.CategoryName}");
            foreach (var q in category.Questions)
            {
                Console.WriteLine($"  ID {q.QuestionID}: {q.QuestionText} [{q.QuestionDifficultyLevel}]");
                foreach (var option in q.QuestionOptions)
                    Console.WriteLine($"    {(q.IsCorrect(option) ? "*" : "-")} {option}");
            }
        }
        Console.WriteLine("\n* marks the correct answer.");
    }

    private Question? AskForQuestion()
    {
        ViewAllQuestions();
        var question = _system.FindQuestion(Prompt.Number("Question ID"));
        if (question == null) Console.WriteLine("Question not found.");
        return question;
    }

    private void AddQuestion()
    {
        if (AskForCategory() is not { } category) return;

        var text = Prompt.Text("Question text");
        var options = AskForOptions();
        var correct = Prompt.Pick("Correct answer", options);
        var difficulty = Prompt.Pick("Difficulty", Question.DifficultyLevels);

        _system.AddQuestion(category, text, options, correct, difficulty);
        Console.WriteLine("Question added.");
    }

    private void UpdateQuestion()
    {
        if (AskForQuestion() is not { } question) return;

        question.QuestionText = Prompt.Optional("New text (Enter to keep current)") ?? question.QuestionText;
        if (Confirm("Change the options and answer?"))
        {
            var options = AskForOptions();
            question.SetOptions(options, Prompt.Pick("Correct answer", options));
        }
        if (Confirm($"Change the difficulty from {question.QuestionDifficultyLevel}?"))
            question.QuestionDifficultyLevel = Prompt.Pick("Difficulty", Question.DifficultyLevels);

        Console.WriteLine("Question updated.");
    }

    private void RemoveQuestion()
    {
        if (AskForQuestion() is not { } question) return;

        _system.RemoveQuestion(question.QuestionID);
        Console.WriteLine("Question removed.");
    }

    private static List<string> AskForOptions()
    {
        var options = new List<string>();
        while (options.Count < 4)
        {
            var option = Prompt.Text($"Option {options.Count + 1}");
            if (options.Contains(option)) Console.WriteLine("That option is already there.");
            else options.Add(option);
        }
        return options;
    }

    private static bool Confirm(string question)
        => Prompt.Optional($"{question} (y/N)")?.StartsWith("y", StringComparison.OrdinalIgnoreCase) == true;
}
