using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuApp.Helpers;
using MathieuApp.Views;
using System.Linq;

namespace MathieuApp;

public partial class Auth : Window
{
    public static int CurrentUserId { get; set; }
    public static string CurrentUserFullName { get; set; } = "";
    public static int CurrentUserRoleId { get; set; }

    public Auth()
    {
        InitializeComponent();

        // Сбрасываем данные при создании окна авторизации
        CurrentUserId = 0;
        CurrentUserFullName = "";
        CurrentUserRoleId = 0;

        btnAuth.Click += AuthButton_Click;
        btnReg.Click += RegButton_Click;
    }

    private void AuthButton_Click(object? sender, RoutedEventArgs e)
    {
        var email = tbEmail.Text;
        var password = tbPassword.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            MessageBoxHelper.ShowMessage("Ошибка", "Заполните email и пароль");
            return;
        }

        // Поиск пользователя в базе данных
        var user = App.dbContext.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);

        if (user != null)
        {
            CurrentUserId = user.Id;
            CurrentUserFullName = user.FullName;
            CurrentUserRoleId = user.RoleId;

            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        else
        {
            MessageBoxHelper.ShowMessage("Ошибка", "Неверный email или пароль");
        }
    }

    private void RegButton_Click(object? sender, RoutedEventArgs e)
    {
        var registerWindow = new Reg();
        registerWindow.Show();
        this.Close();
    }
}