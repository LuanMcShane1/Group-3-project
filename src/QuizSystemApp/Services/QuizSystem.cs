using QuizSystemApp.Models;

namespace QuizSystemApp.Services;

/// <summary>Holds the data and the rules. It never reads from or writes to the console.</summary>
public class QuizSystem
{
    public List<Admin> AdminUsers { get; private set; } = [];
    public List<Category> Categories { get; private set; } = [];

    public void LoadSampleData()
    {
        AdminUsers = Admin.CreateSampleAdmins();
        Categories = [];

        var oop = AddCategory("OOP Fundamentals", "Classes, objects, inheritance, polymorphism");
        AddQuestion(oop, "What does OOP stand for?",
            ["Object-Oriented Programming", "Open Online Protocol", "Operating Output Process", "Object-Only Paradigm"],
            "Object-Oriented Programming", "Easy");
        AddQuestion(oop, "Which keyword lets a C# method be replaced in a subclass?",
            ["static", "virtual", "sealed", "readonly"], "virtual", "Medium");

        var structures = AddCategory("Data Structures", "Arrays, lists, stacks, queues, trees");
        AddQuestion(structures, "Which structure removes the last item added first?",
            ["Queue", "Stack", "Tree", "Array"], "Stack", "Easy");
        AddQuestion(structures, "What is the average time to look up a key in a hash table?",
            ["O(1)", "O(log n)", "O(n)", "O(n log n)"], "O(1)", "Medium");
    }

    public Admin? AuthenticateAdmin(string username, string password)
        => AdminUsers.FirstOrDefault(a => a.Login(username, password));

    public Category? FindCategory(int id) => Categories.Find(c => c.CategoryID == id);

    public Question? FindQuestion(int id)
        => Categories.SelectMany(c => c.Questions).FirstOrDefault(q => q.QuestionID == id);

    public Category AddCategory(string name, string description)
    {
        var id = Categories.Select(c => c.CategoryID).DefaultIfEmpty(0).Max() + 1;
        var category = new Category(id, name, description);
        Categories.Add(category);
        return category;
    }

    public Question AddQuestion(Category category, string text, List<string> options, string correctAnswer, string difficulty)
    {
        var id = Categories.SelectMany(c => c.Questions).Select(q => q.QuestionID).DefaultIfEmpty(0).Max() + 1;
        var question = new Question(id, text, options, correctAnswer, difficulty);
        category.Questions.Add(question);
        return question;
    }

    public bool RemoveQuestion(int id) => Categories.Any(c => c.Questions.RemoveAll(q => q.QuestionID == id) > 0);
}
