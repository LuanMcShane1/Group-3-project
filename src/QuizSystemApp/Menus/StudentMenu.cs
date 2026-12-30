using QuizSystemApp.Models;
using QuizSystemApp.Services;

namespace QuizSystemApp.Menus;

public class StudentMenu
{
    private readonly QuizSystem _system;

    public StudentMenu(QuizSystem system)
    {
        _system = system;
    }

    public void Show()
    {
        while (true)
        {
            var available = _system.Categories.Where(c => c.Questions.Count > 0).ToList();
            if (available.Count == 0)
            {
                Console.WriteLine("There are no quizzes yet. Ask an admin to add some questions.");
                return;
            }

            Console.WriteLine("\n=== CHOOSE A QUIZ ===");
            for (var i = 0; i < available.Count; i++)
                Console.WriteLine($"{i + 1}) {available[i].CategoryName} ({available[i].Questions.Count} questions)");
            Console.WriteLine("0) Back");

            var choice = Prompt.Number("Choose", 0, available.Count);
            if (choice == 0) return;
            TakeQuiz(available[choice - 1]);
        }
    }

    private static void TakeQuiz(Category category)
    {
        var attempt = new QuizAttempt(category);

        for (var i = 0; i < attempt.Questions.Count; i++)
        {
            var question = attempt.Questions[i];
            Console.WriteLine($"\nQuestion {i + 1} of {attempt.Questions.Count} [{question.QuestionDifficultyLevel}]");
            Console.WriteLine(question.QuestionText);

            var answer = Prompt.Pick("Your answer", question.QuestionOptions);
            Console.WriteLine(attempt.Answer(question, answer)
                ? "Correct!"
                : $"Not quite. The answer is {question.QuestionCorrectAnswer}.");
        }

        Console.WriteLine($"\nYou scored {attempt.Score} out of {attempt.Questions.Count} ({attempt.Percentage}%).");
    }
}
