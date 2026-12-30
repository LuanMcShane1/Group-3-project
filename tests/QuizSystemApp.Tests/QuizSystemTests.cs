using QuizSystemApp.Models;
using QuizSystemApp.Services;

namespace QuizSystemApp.Tests;

public class QuizSystemTests
{
    private readonly QuizSystem _system = new();

    public QuizSystemTests() => _system.LoadSampleData();

    [Fact]
    public void Admin_logs_in_with_the_right_password()
    {
        var admin = _system.AuthenticateAdmin("admin", "admin123");

        Assert.NotNull(admin);
        Assert.NotNull(admin.LoginDate);
    }

    [Theory]
    [InlineData("admin", "wrong")]
    [InlineData("admin", "ADMIN123")]
    [InlineData("nobody", "admin123")]
    [InlineData("admin", "")]
    public void Wrong_details_are_refused(string username, string password)
    {
        Assert.Null(_system.AuthenticateAdmin(username, password));
        Assert.Null(_system.AdminUsers[0].LoginDate);
    }

    [Fact]
    public void Passwords_are_salted_and_never_stored()
    {
        var first = PasswordHasher.Hash("admin123");
        var second = PasswordHasher.Hash("admin123");

        Assert.NotEqual(first, second);
        Assert.DoesNotContain("admin123", _system.AdminUsers[0].PasswordHash);
        Assert.True(PasswordHasher.Verify("admin123", first));
    }

    [Fact]
    public void New_ids_follow_the_highest_one()
    {
        Assert.Equal(3, _system.AddCategory("Networks", "TCP, UDP").CategoryID);

        _system.RemoveQuestion(1);
        var question = _system.AddQuestion(_system.Categories[0], "2 + 2?", ["3", "4"], "4", "Easy");
        Assert.Equal(5, question.QuestionID);
    }

    [Fact]
    public void Removing_a_question_reports_whether_it_existed()
    {
        Assert.True(_system.RemoveQuestion(2));
        Assert.Null(_system.FindQuestion(2));
        Assert.False(_system.RemoveQuestion(2));
    }

    [Fact]
    public void A_question_needs_different_options_that_include_the_answer()
    {
        Assert.Throws<ArgumentException>(() => new Question(1, "?", ["a", "b"], "c", "Easy"));
        Assert.Throws<ArgumentException>(() => new Question(1, "?", ["a", "a"], "a", "Easy"));
    }

    [Fact]
    public void Attempt_asks_every_question_once_and_keeps_score()
    {
        var category = _system.Categories[0];
        var attempt = new QuizAttempt(category, new Random(1));

        Assert.Equal(category.Questions.OrderBy(q => q.QuestionID), attempt.Questions.OrderBy(q => q.QuestionID));
        Assert.True(attempt.Answer(attempt.Questions[0], attempt.Questions[0].QuestionCorrectAnswer));
        Assert.False(attempt.Answer(attempt.Questions[1], "not an option"));
        Assert.Equal((1, 50), (attempt.Score, attempt.Percentage));
    }
}
