using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuApp.Data;
using MathieuApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MathieuApp;

public partial class ManageUsersPage : UserControl
{
    private List<Role> _roles = new();

    public ManageUsersPage()
    {
        InitializeComponent();
        LoadRoles();
        LoadUsers();
    }

    private void LoadRoles()
    {
        _roles = App.dbContext.Roles.ToList();
    }

    private void LoadUsers()
    {
        var users = App.dbContext.Users
            .Include(u => u.Role)
            .OrderBy(u => u.Id)
            .ToList();
        UsersList.ItemsSource = users;
    }

    private async void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is User user)
        {
            var dialog = new Window
            {
                Title = "Редактирование пользователя",
                Width = 350,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(20) };

            stack.Children.Add(new TextBlock { Text = "ФИО:" });
            var nameBox = new TextBox { Text = user.FullName };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Email:", Margin = new Thickness(0, 10, 0, 5) });
            var emailBox = new TextBox { Text = user.Email };
            stack.Children.Add(emailBox);

            stack.Children.Add(new TextBlock { Text = "Роль:", Margin = new Thickness(0, 10, 0, 5) });
            var roleCombo = new ComboBox();
            roleCombo.ItemsSource = _roles.Select(r => r.Name).ToList();
            var roleIndex = _roles.FindIndex(r => r.Id == user.RoleId);
            roleCombo.SelectedIndex = roleIndex >= 0 ? roleIndex : 0;
            stack.Children.Add(roleCombo);

            stack.Children.Add(new TextBlock { Text = "Баланс:", Margin = new Thickness(0, 10, 0, 5) });
            var balanceBox = new NumericUpDown { Minimum = 0, Maximum = 1000000, Value = user.Balance };
            stack.Children.Add(balanceBox);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 20, 0, 0) };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;

            saveBtn.Click += async (s, args) =>
            {
                user.FullName = nameBox.Text;
                user.Email = emailBox.Text;
                if (roleCombo.SelectedIndex >= 0 && roleCombo.SelectedIndex < _roles.Count)
                {
                    user.RoleId = _roles[roleCombo.SelectedIndex].Id;
                }
                user.Balance = balanceBox.Value ?? 0;

                await App.dbContext.SaveChangesAsync();
                await MessageBoxHelper.ShowMessage("Успех", "Данные обновлены");
                dialog.Close();
                LoadUsers();
            };

            await dialog.ShowDialog(GetWindow());
        }
    }

    private async void AddStaffButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "Добавление сотрудника",
            Width = 350,
            Height = 350,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var stack = new StackPanel { Margin = new Thickness(20) };

        stack.Children.Add(new TextBlock { Text = "Email:" });
        var emailBox = new TextBox();
        stack.Children.Add(emailBox);

        stack.Children.Add(new TextBlock { Text = "Пароль:", Margin = new Thickness(0, 10, 0, 5) });
        var passBox = new TextBox();
        stack.Children.Add(passBox);

        stack.Children.Add(new TextBlock { Text = "ФИО:", Margin = new Thickness(0, 10, 0, 5) });
        var nameBox = new TextBox();
        stack.Children.Add(nameBox);

        stack.Children.Add(new TextBlock { Text = "Роль:", Margin = new Thickness(0, 10, 0, 5) });
        var roleCombo = new ComboBox();
        var staffRoles = _roles.Where(r => r.Name != "client").Select(r => r.Name).ToList();
        roleCombo.ItemsSource = staffRoles;
        roleCombo.SelectedIndex = 0;
        stack.Children.Add(roleCombo);

        var saveBtn = new Button { Content = "Добавить", Margin = new Thickness(0, 20, 0, 0) };
        stack.Children.Add(saveBtn);

        dialog.Content = stack;

        saveBtn.Click += async (s, args) =>
        {
            if (string.IsNullOrWhiteSpace(emailBox.Text) || string.IsNullOrWhiteSpace(passBox.Text) || string.IsNullOrWhiteSpace(nameBox.Text))
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Заполните все поля");
                return;
            }

            // Проверяем, не существует ли пользователь
            var existingUser = App.dbContext.Users.FirstOrDefault(u => u.Email == emailBox.Text);
            if (existingUser != null)
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Пользователь с таким email уже существует");
                return;
            }

            var selectedRole = roleCombo.SelectedIndex >= 0 && roleCombo.SelectedIndex < staffRoles.Count
                ? _roles.FirstOrDefault(r => r.Name == staffRoles[roleCombo.SelectedIndex])
                : _roles.FirstOrDefault(r => r.Name == "moderator");

            var user = new User
            {
                Email = emailBox.Text,
                PasswordHash = passBox.Text,
                FullName = nameBox.Text,
                RoleId = selectedRole?.Id ?? 19,
                Balance = 0,
                CreatedAt = DateTime.Now
            };

            App.dbContext.Users.Add(user);
            await App.dbContext.SaveChangesAsync();

            // Если это мастер, добавляем запись в таблицу masters
            if (user.RoleId == 18)
            {
                var master = new Master
                {
                    UserId = user.Id,
                    QualificationId = 16, // Стажёр по умолчанию
                    HireDate = DateOnly.FromDateTime(DateTime.Now)
                };
                App.dbContext.Masters.Add(master);
                await App.dbContext.SaveChangesAsync();
            }

            await MessageBoxHelper.ShowMessage("Успех", "Сотрудник добавлен");
            dialog.Close();
            LoadUsers();
        };

        await dialog.ShowDialog(GetWindow());
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadUsers();
    }

    private Window? GetWindow() => this.VisualRoot as Window;
}