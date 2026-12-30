using QuizSystemApp.Models;

namespace QuizSystemApp.Services;

/// <summary>One student's go at a category, with the questions in a random order.</summary>
public class QuizAttempt
{
    public IReadOnlyList<Question> Questions { get; }
    public int Score { get; private set; }
    public int Percentage => Questions.Count == 0 ? 0 : (int)Math.Round(100.0 * Score / Questions.Count);

    public QuizAttempt(Category category, Random? random = null)
    {
        var questions = category.Questions.ToArray();
        (random ?? Random.Shared).Shuffle(questions);
        Questions = questions;
    }

    public bool Answer(Question question, string answer)
    {
        var correct = question.IsCorrect(answer);
        if (correct) Score++;
        return correct;
    }
}
