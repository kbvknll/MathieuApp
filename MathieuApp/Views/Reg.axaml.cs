using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuApp.Data;
using MathieuApp.Helpers;
using MathieuApp.Views;
using System;
using System.Linq;

namespace MathieuApp;

public partial class Reg : Window
{
    public Reg()
    {
        InitializeComponent();

        btnReg.Click += RegButton_Click;
        btnBack.Click += BackButton_Click;
    }

    private void RegButton_Click(object? sender, RoutedEventArgs e)
    {
        var fullName = tbFullName.Text;
        var email = tbEmail.Text;
        var password = tbPassword.Text;
        var repeatPassword = tbRepeatPassword.Text;

        // Проверка совпадения паролей
        if (password != repeatPassword)
        {
            MessageBoxHelper.ShowMessage("Ошибка", "Пароли не совпадают");
            return;
        }

        // Проверка заполнения обязательных полей
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fullName))
        {
            MessageBoxHelper.ShowMessage("Ошибка", "Заполните все обязательные поля");
            return;
        }

        // Проверка длины пароля
        if (password.Length < 4)
        {
            MessageBoxHelper.ShowMessage("Ошибка", "Пароль должен быть не менее 4 символов");
            return;
        }

        try
        {
            // Проверка существования пользователя
            var existingUser = App.dbContext.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                MessageBoxHelper.ShowMessage("Ошибка", "Пользователь с таким email уже существует");
                return;
            }

            // Создаем нового пользователя (role_id = 17 - это client)
            var newUser = new User
            {
                Email = email,
                PasswordHash = password,
                FullName = fullName,
                RoleId = 17, // client
                Balance = 0,
                CreatedAt = DateTime.Now
            };

            App.dbContext.Users.Add(newUser);
            App.dbContext.SaveChanges();

            // Устанавливаем текущего пользователя
            Auth.CurrentUserId = newUser.Id;
            Auth.CurrentUserFullName = newUser.FullName;
            Auth.CurrentUserRoleId = newUser.RoleId;

            // Открываем главное окно
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        catch (System.Exception ex)
        {
            MessageBoxHelper.ShowMessage("Ошибка", $"Не удалось зарегистрировать пользователя: {ex.Message}");
        }
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        var authWindow = new Auth();
        authWindow.Show();
        this.Close();
    }
}