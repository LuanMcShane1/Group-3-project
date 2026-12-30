using QuizSystemApp.Services;

namespace QuizSystemApp.Menus;

public class MainMenu
{
    private readonly QuizSystem _system;

    public MainMenu(QuizSystem system)
    {
        _system = system;
    }

    public void Show()
    {
        try
        {
            while (true)
            {
                Console.WriteLine("\n=== QUIZ SYSTEM ===");
                Console.WriteLine("1) Admin");
                Console.WriteLine("2) Student");
                Console.WriteLine("0) Exit");

                switch (Prompt.Text("Choose"))
                {
                    case "0": return;
                    case "1": LogInAsAdmin(); break;
                    case "2": new StudentMenu(_system).Show(); break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }
        catch (Prompt.InputEndedException)
        {
            Console.WriteLine();
        }
    }

    private void LogInAsAdmin()
    {
        var username = Prompt.Text("Admin username");
        var password = Prompt.Password("Admin password");

        var admin = _system.AuthenticateAdmin(username, password);
        if (admin == null) Console.WriteLine("Wrong username or password.");
        else new AdminMenu(_system, admin).Show();
    }
}
