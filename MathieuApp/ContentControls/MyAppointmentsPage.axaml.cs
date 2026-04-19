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

// Вспомогательный класс для отображения записи с номером очереди
public class AppointmentWithQueue
{
    public int Id { get; set; }
    public Service? Service { get; set; }
    public Master? Master { get; set; }
    public DateTime AppointmentTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? QueueNumber { get; set; }
    public int ClientId { get; set; }
    public int MasterId { get; set; }
    public int ServiceId { get; set; }
}

public partial class MyAppointmentsPage : UserControl
{
    public MyAppointmentsPage()
    {
        InitializeComponent();
        LoadAppointments();
    }

    private void LoadAppointments()
    {
        var appointments = App.dbContext.Appointments
            .Include(a => a.Service)
            .Include(a => a.Master)
            .ThenInclude(m => m.User)
            .Where(a => a.ClientId == Auth.CurrentUserId)
            .OrderByDescending(a => a.AppointmentTime)
            .ToList();

        // Создаем список с номерами очереди
        var appointmentsWithQueue = new List<AppointmentWithQueue>();

        foreach (var appointment in appointments)
        {
            var queue = App.dbContext.Queues.FirstOrDefault(q => q.AppointmentId == appointment.Id);

            appointmentsWithQueue.Add(new AppointmentWithQueue
            {
                Id = appointment.Id,
                Service = appointment.Service,
                Master = appointment.Master,
                AppointmentTime = appointment.AppointmentTime,
                Status = appointment.Status,
                ClientId = appointment.ClientId,
                MasterId = appointment.MasterId,
                ServiceId = appointment.ServiceId,
                QueueNumber = queue?.QueueNumber
            });
        }

        AppointmentsList.ItemsSource = appointmentsWithQueue;
    }

    private async void ReviewButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is AppointmentWithQueue appointment)
        {
            var reviewWindow = new Window
            {
                Title = "Написать отзыв",
                Width = 350,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(20) };

            stack.Children.Add(new TextBlock { Text = $"Услуга: {appointment.Service?.Name}", FontWeight = Avalonia.Media.FontWeight.Bold });
            stack.Children.Add(new TextBlock { Text = $"Мастер: {appointment.Master?.User?.FullName}", Margin = new Thickness(0, 5, 0, 10) });

            stack.Children.Add(new TextBlock { Text = "Оценка (1-5):" });
            var ratingBox = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5 };
            stack.Children.Add(ratingBox);

            stack.Children.Add(new TextBlock { Text = "Комментарий:", Margin = new Thickness(0, 10, 0, 5) });
            var commentBox = new TextBox { Height = 80, TextWrapping = Avalonia.Media.TextWrapping.Wrap };
            stack.Children.Add(commentBox);

            var submitBtn = new Button { Content = "Отправить отзыв", Margin = new Thickness(0, 15, 0, 0) };
            stack.Children.Add(submitBtn);

            reviewWindow.Content = stack;

            submitBtn.Click += async (s, args) =>
            {
                var review = new Review
                {
                    ClientId = Auth.CurrentUserId,
                    MasterId = appointment.MasterId,
                    ServiceId = appointment.ServiceId,
                    Rating = (int)ratingBox.Value,
                    Comment = commentBox.Text,
                    CreatedAt = DateTime.Now
                };

                App.dbContext.Reviews.Add(review);
                await App.dbContext.SaveChangesAsync();

                await MessageBoxHelper.ShowMessage("Успех", "Спасибо за отзыв!");
                reviewWindow.Close();
            };

            await reviewWindow.ShowDialog(GetWindow());
        }
    }

    private Window? GetWindow() => this.VisualRoot as Window;
}