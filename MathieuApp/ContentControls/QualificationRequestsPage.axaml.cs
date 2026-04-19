using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuApp.Data;
using MathieuApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MathieuApp;

public partial class QualificationRequestsPage : UserControl
{
    public QualificationRequestsPage()
    {
        InitializeComponent();
        LoadRequests();
    }

    private void LoadRequests()
    {
        var requests = App.dbContext.QualificationRequests
            .Include(q => q.Master)
            .ThenInclude(m => m.User)
            .Include(q => q.RequestedQualification)
            .Where(q => q.Status == "pending")
            .OrderByDescending(q => q.CreatedAt)
            .ToList();

        RequestsList.ItemsSource = requests;
    }

    private async void ApproveButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is QualificationRequest request)
        {
            request.Status = "approved";
            request.ReviewedBy = Auth.CurrentUserId;

            // Обновляем квалификацию мастера
            var master = App.dbContext.Masters.Find(request.MasterId);
            if (master != null)
            {
                master.QualificationId = request.RequestedQualificationId;
            }

            await App.dbContext.SaveChangesAsync();
            await MessageBoxHelper.ShowMessage("Успех", "Заявка одобрена. Квалификация мастера повышена!");
            LoadRequests();
        }
    }

    private async void RejectButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is QualificationRequest request)
        {
            request.Status = "rejected";
            request.ReviewedBy = Auth.CurrentUserId;
            await App.dbContext.SaveChangesAsync();
            await MessageBoxHelper.ShowMessage("Уведомление", "Заявка отклонена");
            LoadRequests();
        }
    }
}