using QuizSystemApp.Services;

namespace QuizSystemApp.Models;

public class User
{
    public int UserID { get; }
    public string Username { get; set; }
    public string PasswordHash { get; private set; }
    public string Email { get; set; }
    public string Role { get; }

    public User(int userID, string username, string password, string email, string role)
    {
        UserID = userID;
        Username = username;
        PasswordHash = PasswordHasher.Hash(password); // the password itself is never kept
        Email = email;
        Role = role;
    }

    public virtual bool Login(string username, string password)
        => Username == username && PasswordHasher.Verify(password, PasswordHash);
}
