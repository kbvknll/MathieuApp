using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using MathieuApp.Data;
using MathieuApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MathieuApp;

public partial class ServicesPage : UserControl
{
    private List<Service> _allServices = new();
    private List<Service> _filteredServices = new();
    private string _currentFilter = "all";
    private int _currentPage = 1;
    private int _pageSize = 5;

    public ServicesPage()
    {
        InitializeComponent();
        LoadServices();
        LoadCollections();
    }

    private void LoadServices()
    {
        _allServices = App.dbContext.Services
            .Include(s => s.Direction)
            .ThenInclude(d => d.Collection)
            .ToList();

        FilterServices();
    }

    private void LoadCollections()
    {
        var collections = App.dbContext.Collections.ToList();
        var collectionList = new List<Collection> { new Collection { Id = 0, Name = "Все" } };
        collectionList.AddRange(collections);
        CollectionCombo.ItemsSource = collectionList;
        CollectionCombo.SelectedIndex = 0;
    }

    private void FilterServices()
    {
        // Фильтр по типу
        if (_currentFilter == "custom")
        {
            _filteredServices = _allServices.Where(s => s.Direction.Name == "Кастом").ToList();
        }
        else if (_currentFilter == "cosplay")
        {
            _filteredServices = _allServices.Where(s => s.Direction.Name == "Косплей").ToList();
        }
        else
        {
            _filteredServices = _allServices.ToList();
        }

        // Фильтр по коллекции
        if (CollectionCombo.SelectedItem is Collection selectedCollection && selectedCollection.Id != 0)
        {
            _filteredServices = _filteredServices.Where(s => s.Direction.CollectionId == selectedCollection.Id).ToList();
        }

        // Фильтр по поиску
        string search = SearchBox.Text?.ToLower() ?? "";
        if (!string.IsNullOrEmpty(search))
        {
            _filteredServices = _filteredServices.Where(s =>
                s.Name.ToLower().Contains(search) ||
                (s.Description != null && s.Description.ToLower().Contains(search))).ToList();
        }

        // Сбрасываем на первую страницу и отображаем
        _currentPage = 1;
        DisplayCurrentPage();
    }

    private void DisplayCurrentPage()
    {
        var pagedServices = _filteredServices
            .Skip((_currentPage - 1) * _pageSize)
            .Take(_pageSize)
            .ToList();

        ServicesItemsControl.ItemsSource = pagedServices;

        // Обновляем информацию о странице
        int totalPages = (int)Math.Ceiling((double)_filteredServices.Count / _pageSize);
        PageInfoText.Text = $"{_currentPage} / {Math.Max(1, totalPages)}";

        // Обновляем счетчик внизу списка
        if (_filteredServices.Count == 0)
        {
            CounterText.Text = "Показано: 0 из 0 услуг";
        }
        else
        {
            int startIndex = (_currentPage - 1) * _pageSize + 1;
            int endIndex = Math.Min(_currentPage * _pageSize, _filteredServices.Count);
            CounterText.Text = $"Показано: {startIndex}-{endIndex} из {_filteredServices.Count} услуг";
        }
    }

    private void CustomButton_Click(object? sender, RoutedEventArgs e)
    {
        _currentFilter = "custom";
        FilterServices();
    }

    private void CosplayButton_Click(object? sender, RoutedEventArgs e)
    {
        _currentFilter = "cosplay";
        FilterServices();
    }

    private void PrevButton_Click(object? sender, RoutedEventArgs e)
    {
        int totalPages = (int)Math.Ceiling((double)_filteredServices.Count / _pageSize);
        if (_currentPage > 1)
        {
            _currentPage--;
            DisplayCurrentPage();
        }
    }

    private void NextButton_Click(object? sender, RoutedEventArgs e)
    {
        int totalPages = (int)Math.Ceiling((double)_filteredServices.Count / _pageSize);
        if (_currentPage < totalPages)
        {
            _currentPage++;
            DisplayCurrentPage();
        }
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => FilterServices();
    private void CollectionCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e) => FilterServices();

    private async void BookButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Service service)
        {
            var masters = App.dbContext.MasterServices
                .Where(ms => ms.ServiceId == service.Id)
                .Include(ms => ms.Master)
                .ThenInclude(m => m.User)
                .Select(ms => ms.Master)
                .ToList();

            if (masters.Count == 0)
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Нет доступных мастеров для этой услуги");
                return;
            }

            var bookWindow = new Window
            {
                Title = "Запись на услугу",
                Width = 350,
                Height = 350,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(20) };

            stack.Children.Add(new TextBlock { Text = $"Услуга: {service.Name}", FontWeight = FontWeight.Bold });
            stack.Children.Add(new TextBlock { Text = $"Цена: {service.Price:F2} руб.", Margin = new Thickness(0, 10, 0, 10) });

            stack.Children.Add(new TextBlock { Text = "Мастер:" });
            var masterCombo = new ComboBox();
            masterCombo.ItemsSource = masters.Select(m => m.User.FullName).ToList();
            stack.Children.Add(masterCombo);

            stack.Children.Add(new TextBlock { Text = "Дата:", Margin = new Thickness(0, 10, 0, 5) });
            var datePicker = new DatePicker();
            stack.Children.Add(datePicker);

            stack.Children.Add(new TextBlock { Text = "Время:", Margin = new Thickness(0, 10, 0, 5) });
            var timePicker = new TimePicker();
            stack.Children.Add(timePicker);

            var confirmBtn = new Button { Content = "Записаться", Margin = new Thickness(0, 20, 0, 0) };
            stack.Children.Add(confirmBtn);

            bookWindow.Content = stack;

            confirmBtn.Click += async (s, args) =>
            {
                if (masterCombo.SelectedIndex >= 0 && datePicker.SelectedDate.HasValue && timePicker.SelectedTime.HasValue)
                {
                    var selectedMaster = masters[masterCombo.SelectedIndex];
                    var appointmentTime = datePicker.SelectedDate.Value.DateTime + timePicker.SelectedTime.Value;

                    if (appointmentTime < DateTime.Now)
                    {
                        await MessageBoxHelper.ShowMessage("Ошибка", "Нельзя записаться на прошедшую дату");
                        return;
                    }

                    var appointment = new Appointment
                    {
                        ClientId = Auth.CurrentUserId,
                        MasterId = selectedMaster.Id,
                        ServiceId = service.Id,
                        AppointmentTime = appointmentTime,
                        Status = "scheduled",
                        CreatedAt = DateTime.Now
                    };

                    App.dbContext.Appointments.Add(appointment);
                    await App.dbContext.SaveChangesAsync();

                    int queueNumber = App.dbContext.Queues
                        .Where(q => q.MasterId == selectedMaster.Id && q.QueueDate == DateOnly.FromDateTime(appointmentTime.Date))
                        .Count() + 1;

                    var queue = new Queue
                    {
                        MasterId = selectedMaster.Id,
                        AppointmentId = appointment.Id,
                        QueueNumber = queueNumber,
                        QueueDate = DateOnly.FromDateTime(appointmentTime.Date)
                    };
                    App.dbContext.Queues.Add(queue);
                    await App.dbContext.SaveChangesAsync();

                    await MessageBoxHelper.ShowMessage("Успех", $"Вы записаны! Ваш номер в очереди: {queueNumber}");
                    bookWindow.Close();
                }
                else
                {
                    await MessageBoxHelper.ShowMessage("Ошибка", "Заполните все поля");
                }
            };

            await bookWindow.ShowDialog(GetWindow());
        }
    }

    private Window? GetWindow() => this.VisualRoot as Window;
}