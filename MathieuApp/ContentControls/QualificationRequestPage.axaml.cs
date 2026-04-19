using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuApp.Data;
using MathieuApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MathieuApp;

public partial class QualificationRequestPage : UserControl
{
    public QualificationRequestPage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        // Загружаем уровни квалификации
        var qualifications = App.dbContext.Qualifications.ToList();
        QualificationCombo.ItemsSource = qualifications;
        QualificationCombo.SelectedIndex = 0;

        // Загружаем текущую квалификацию мастера
        var master = App.dbContext.Masters
            .Include(m => m.Qualification)
            .FirstOrDefault(m => m.UserId == Auth.CurrentUserId);

        if (master != null)
        {
            CurrentQualText.Text = $"Текущий уровень: {master.Qualification.Title}";
        }

        // Проверяем, есть ли уже активная заявка
        if (master != null)
        {
            var existingRequest = App.dbContext.QualificationRequests
                .FirstOrDefault(q => q.MasterId == master.Id && q.Status == "pending");

            if (existingRequest != null)
            {
                StatusText.Text = "У вас уже есть активная заявка на повышение!";
                SubmitButton.IsEnabled = false;
            }
        }
    }

    private async void SubmitButton_Click(object? sender, RoutedEventArgs e)
    {
        if (QualificationCombo.SelectedItem is Qualification selectedQual)
        {
            var master = App.dbContext.Masters
                .Include(m => m.Qualification)
                .FirstOrDefault(m => m.UserId == Auth.CurrentUserId);

            if (master == null) return;

            // Проверяем, не выше ли выбранный уровень текущего
            if (selectedQual.Level <= master.Qualification.Level)
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Выберите уровень выше текущего");
                return;
            }

            var request = new QualificationRequest
            {
                MasterId = master.Id,
                RequestedQualificationId = selectedQual.Id,
                Status = "pending",
                CreatedAt = System.DateTime.Now
            };

            App.dbContext.QualificationRequests.Add(request);
            await App.dbContext.SaveChangesAsync();

            StatusText.Text = "Заявка отправлена! Ожидайте решения модератора.";
            SubmitButton.IsEnabled = false;

            await MessageBoxHelper.ShowMessage("Успех", "Заявка на повышение квалификации отправлена");
        }
    }
}