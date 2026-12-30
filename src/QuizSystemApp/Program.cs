using QuizSystemApp.Menus;
using QuizSystemApp.Services;

var system = new QuizSystem();
system.LoadSampleData();

new MainMenu(system).Show();
