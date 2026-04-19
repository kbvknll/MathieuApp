using Avalonia.Controls;
using MathieuApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MathieuApp;

public partial class MyClientsPage : UserControl
{
    public MyClientsPage()
    {
        InitializeComponent();
        LoadClients();
    }

    private void LoadClients()
    {
        // ѕолучаем ID мастера по текущему пользователю
        var master = App.dbContext.Masters.FirstOrDefault(m => m.UserId == Auth.CurrentUserId);
        if (master == null) return;

        var appointments = App.dbContext.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Where(a => a.MasterId == master.Id)
            .OrderByDescending(a => a.AppointmentTime)
            .ToList();

        ClientsList.ItemsSource = appointments;
    }
}