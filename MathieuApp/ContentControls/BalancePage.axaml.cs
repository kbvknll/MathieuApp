using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Data.Converters;
using MathieuApp.Data;
using MathieuApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;

namespace MathieuApp;

// Конвертер для цвета суммы
public class AmountToColorConverter : IValueConverter
{
    public static AmountToColorConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is decimal amount)
        {
            return amount >= 0 ? "Green" : "Red";
        }
        return "Black";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public partial class BalancePage : UserControl
{
    public BalancePage()
    {
        InitializeComponent();
        LoadBalance();
        LoadTransactions();
    }

    private void LoadBalance()
    {
        var user = App.dbContext.Users.Find(Auth.CurrentUserId);
        BalanceText.Text = $"{user?.Balance:F2} руб.";
    }

    private void LoadTransactions()
    {
        var transactions = App.dbContext.BalanceTransactions
            .Where(t => t.UserId == Auth.CurrentUserId)
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
        TransactionsList.ItemsSource = transactions;
    }

    private async void DepositButton_Click(object? sender, RoutedEventArgs e)
    {
        var depositWindow = new Window
        {
            Title = "Пополнение баланса",
            Width = 300,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var stack = new StackPanel { Margin = new Thickness(20) };
        stack.Children.Add(new TextBlock { Text = "Сумма пополнения:" });
        var amountBox = new NumericUpDown { Minimum = 1, Maximum = 100000, Value = 100 };
        stack.Children.Add(amountBox);

        var confirmBtn = new Button { Content = "Пополнить", Margin = new Thickness(0, 20, 0, 0) };
        stack.Children.Add(confirmBtn);

        depositWindow.Content = stack;

        confirmBtn.Click += async (s, args) =>
        {
            var amount = amountBox.Value ?? 100;

            var user = App.dbContext.Users.Find(Auth.CurrentUserId);
            if (user != null)
            {
                user.Balance += amount;

                var transaction = new BalanceTransaction
                {
                    UserId = Auth.CurrentUserId,
                    Amount = amount,
                    Type = "deposit",
                    Description = "Пополнение с карты",
                    CreatedAt = DateTime.Now
                };

                App.dbContext.BalanceTransactions.Add(transaction);
                await App.dbContext.SaveChangesAsync();

                await MessageBoxHelper.ShowMessage("Успех", $"Баланс пополнен на {amount:F2} руб.");
                LoadBalance();
                LoadTransactions();
                depositWindow.Close();
            }
        };

        await depositWindow.ShowDialog(GetWindow());
    }

    private Window? GetWindow() => this.VisualRoot as Window;
}