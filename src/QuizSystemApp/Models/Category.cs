namespace QuizSystemApp.Models;

public class Category
{
    public int CategoryID { get; }
    public string CategoryName { get; set; }
    public string CategoryDescription { get; set; }

    // Category HAS Questions (UML association)
    public List<Question> Questions { get; } = [];

    public Category(int categoryID, string categoryName, string categoryDescription)
    {
        CategoryID = categoryID;
        CategoryName = categoryName;
        CategoryDescription = categoryDescription;
    }

    public override string ToString()
        => $"{CategoryID}: {CategoryName} - {CategoryDescription} (Questions: {Questions.Count})";
}
