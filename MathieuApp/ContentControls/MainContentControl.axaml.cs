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

public partial class MainContentControl : UserControl
{
    public MainContentControl()
    {
        InitializeComponent();

        // Подписываем кнопки меню
        ServicesButton.Click += ServicesButton_Click;
        MyAppointmentsButton.Click += MyAppointmentsButton_Click;
        BalanceButton.Click += BalanceButton_Click;
        ReviewsButton.Click += ReviewsButton_Click;
        LogoutButton.Click += LogoutButton_Click;

        // Подписываем кнопки окна
        MinimizeButton.Click += MinimizeButton_Click;
        CloseButton.Click += CloseButton_Click;

        // Показываем услуги по умолчанию
        ShowServices();

        // Показываем меню по роли
        UpdateMenuByRole();
    }

    private void UpdateMenuByRole()
    {
        bool isMaster = Auth.CurrentUserRoleId == 18;
        bool isModerator = Auth.CurrentUserRoleId == 19;
        bool isAdmin = Auth.CurrentUserRoleId == 20;

        MasterSection.IsVisible = isMaster;
        MyClientsButton.IsVisible = isMaster;
        MyMasterAppointmentsButton.IsVisible = isMaster;
        QualificationRequestButton.IsVisible = isMaster;

        bool hasAdminRights = isModerator || isAdmin;
        AdminSection.IsVisible = hasAdminRights;
        ManageServicesButton.IsVisible = hasAdminRights;
        ManageMastersButton.IsVisible = hasAdminRights;
        QualificationRequestsButton.IsVisible = hasAdminRights;
        ManageUsersButton.IsVisible = isAdmin;

        // Подписываем кнопки для мастера
        if (isMaster)
        {
            MyClientsButton.Click += MyClientsButton_Click;
            MyMasterAppointmentsButton.Click += MyMasterAppointmentsButton_Click;
            QualificationRequestButton.Click += QualificationRequestButton_Click;
        }

        // Подписываем кнопки для админа
        if (hasAdminRights)
        {
            ManageServicesButton.Click += ManageServicesButton_Click;
            ManageMastersButton.Click += ManageMastersButton_Click;
            QualificationRequestsButton.Click += QualificationRequestsButton_Click;
        }

        if (isAdmin)
        {
            ManageUsersButton.Click += ManageUsersButton_Click;
        }
    }

    private void ShowServices()
    {
        ContentControl.Content = new ServicesPage();
    }

    // Обработчики меню
    private void ServicesButton_Click(object? sender, RoutedEventArgs e) => ShowServices();
    private void MyAppointmentsButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new MyAppointmentsPage();
    private void BalanceButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new BalancePage();
    private void ReviewsButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new ReviewsPage();

    private void MyClientsButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new MyClientsPage();
    private void MyMasterAppointmentsButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new MasterAppointmentsPage();
    private void QualificationRequestButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new QualificationRequestPage();

    private void ManageServicesButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new ManageServicesPage();
    private void ManageMastersButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new ManageMastersPage();
    private void ManageUsersButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new ManageUsersPage();
    private void QualificationRequestsButton_Click(object? sender, RoutedEventArgs e) => ContentControl.Content = new QualificationRequestsPage();

    private void LogoutButton_Click(object? sender, RoutedEventArgs e)
    {
        var auth = new Auth();
        auth.Show();
        GetWindow()?.Close();
    }

    // Обработчики кнопок окна
    private void MinimizeButton_Click(object? sender, RoutedEventArgs e)
    {
        var window = GetWindow();
        if (window != null) window.WindowState = WindowState.Minimized;
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => GetWindow()?.Close();

    private Window? GetWindow() => this.VisualRoot as Window;
}

public interface IFilterable
{
    void ApplyFilter();
}