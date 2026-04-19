using Avalonia.Controls;
using MathieuApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MathieuApp;

public partial class MasterAppointmentsPage : UserControl
{
    public MasterAppointmentsPage()
    {
        InitializeComponent();
        LoadAppointments();
    }

    private void LoadAppointments()
    {
        var master = App.dbContext.Masters.FirstOrDefault(m => m.UserId == Auth.CurrentUserId);
        if (master == null) return;

        var appointments = App.dbContext.Appointments
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Where(a => a.MasterId == master.Id)
            .OrderByDescending(a => a.AppointmentTime)
            .ToList();

        AppointmentsList.ItemsSource = appointments;
    }
}