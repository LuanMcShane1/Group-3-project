namespace QuizSystemApp.Models;

public class Question
{
    public static readonly string[] DifficultyLevels = ["Easy", "Medium", "Hard"];

    public int QuestionID { get; }
    public string QuestionText { get; set; }
    public List<string> QuestionOptions { get; private set; } = [];
    public string QuestionCorrectAnswer { get; private set; } = "";
    public string QuestionDifficultyLevel { get; set; }

    public Question(int questionID, string questionText, List<string> questionOptions,
        string questionCorrectAnswer, string questionDifficultyLevel)
    {
        QuestionID = questionID;
        QuestionText = questionText;
        QuestionDifficultyLevel = questionDifficultyLevel;
        SetOptions(questionOptions, questionCorrectAnswer);
    }

    /// <summary>Options and answer change together, so the answer is always one of the options.</summary>
    public void SetOptions(List<string> options, string correctAnswer)
    {
        if (options.Distinct().Count() != options.Count)
            throw new ArgumentException("Every option must be different.");
        if (!options.Contains(correctAnswer))
            throw new ArgumentException("The correct answer must be one of the options.");

        QuestionOptions = options;
        QuestionCorrectAnswer = correctAnswer;
    }

    public bool IsCorrect(string answer) => answer == QuestionCorrectAnswer;
}
