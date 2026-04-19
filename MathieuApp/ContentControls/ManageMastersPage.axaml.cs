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

public partial class ManageMastersPage : UserControl
{
    private List<Qualification> _qualifications = new();

    public ManageMastersPage()
    {
        InitializeComponent();
        LoadMasters();
        LoadQualifications();
    }

    private void LoadMasters()
    {
        var masters = App.dbContext.Masters
            .Include(m => m.User)
            .Include(m => m.Qualification)
            .OrderBy(m => m.Id)
            .ToList();
        MastersList.ItemsSource = masters;
    }

    private void LoadQualifications()
    {
        _qualifications = App.dbContext.Qualifications.OrderBy(q => q.Level).ToList();
    }

    private async void UpgradeButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Master master)
        {
            var availableQualifications = _qualifications
                .Where(q => q.Level > master.Qualification.Level)
                .ToList();

            if (availableQualifications.Count == 0)
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Нет доступных уровней для повышения");
                return;
            }

            var dialog = new Window
            {
                Title = "Повышение квалификации",
                Width = 300,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(20) };
            stack.Children.Add(new TextBlock { Text = $"Мастер: {master.User.FullName}" });
            stack.Children.Add(new TextBlock { Text = $"Текущий уровень: {master.Qualification.Title}", Margin = new Thickness(0, 10, 0, 5) });

            stack.Children.Add(new TextBlock { Text = "Новый уровень:" });
            var qualCombo = new ComboBox();
            qualCombo.ItemsSource = availableQualifications.Select(q => q.Title).ToList();
            stack.Children.Add(qualCombo);

            var confirmBtn = new Button { Content = "Повысить", Margin = new Thickness(0, 20, 0, 0) };
            stack.Children.Add(confirmBtn);

            dialog.Content = stack;

            confirmBtn.Click += async (s, args) =>
            {
                if (qualCombo.SelectedIndex >= 0 && qualCombo.SelectedIndex < availableQualifications.Count)
                {
                    var selectedQual = availableQualifications[qualCombo.SelectedIndex];
                    master.QualificationId = selectedQual.Id;
                    await App.dbContext.SaveChangesAsync();
                    await MessageBoxHelper.ShowMessage("Успех", "Квалификация повышена");
                    dialog.Close();
                    LoadMasters();
                }
            };

            await dialog.ShowDialog(GetWindow());
        }
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "Добавление мастера",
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

        stack.Children.Add(new TextBlock { Text = "Квалификация:", Margin = new Thickness(0, 10, 0, 5) });
        var qualCombo = new ComboBox();
        qualCombo.ItemsSource = _qualifications.Select(q => q.Title).ToList();
        qualCombo.SelectedIndex = 0;
        stack.Children.Add(qualCombo);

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

            // Проверяем, не существует ли уже пользователь с таким email
            var existingUser = App.dbContext.Users.FirstOrDefault(u => u.Email == emailBox.Text);
            if (existingUser != null)
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Пользователь с таким email уже существует");
                return;
            }

            var user = new User
            {
                Email = emailBox.Text,
                PasswordHash = passBox.Text,
                FullName = nameBox.Text,
                RoleId = 18, // master
                Balance = 0,
                CreatedAt = DateTime.Now
            };

            App.dbContext.Users.Add(user);
            await App.dbContext.SaveChangesAsync();

            var selectedQual = qualCombo.SelectedIndex >= 0 && qualCombo.SelectedIndex < _qualifications.Count
                ? _qualifications[qualCombo.SelectedIndex]
                : _qualifications.FirstOrDefault();

            var master = new Master
            {
                UserId = user.Id,
                QualificationId = selectedQual?.Id ?? 16,
                HireDate = DateOnly.FromDateTime(DateTime.Now)
            };

            App.dbContext.Masters.Add(master);
            await App.dbContext.SaveChangesAsync();

            await MessageBoxHelper.ShowMessage("Успех", "Мастер добавлен");
            dialog.Close();
            LoadMasters();
        };

        await dialog.ShowDialog(GetWindow());
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadMasters();
    }

    private Window? GetWindow() => this.VisualRoot as Window;
}