namespace QuizSystemApp.Models;

public class Admin : User
{
    public DateTime? LoginDate { get; private set; }

    public Admin(int userID, string username, string password, string email)
        : base(userID, username, password, email, role: "Admin")
    {
    }

    public override bool Login(string username, string password)
    {
        if (!base.Login(username, password)) return false;
        LoginDate = DateTime.Now;
        return true;
    }

    public static List<Admin> CreateSampleAdmins() =>
    [
        new Admin(1, "admin", "admin123", "admin@example.com"),
    ];
}
