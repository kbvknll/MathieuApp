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

public partial class ManageServicesPage : UserControl
{
    private List<Direction> _directions = new();
    private List<Master> _allMasters = new();

    public ManageServicesPage()
    {
        InitializeComponent();
        LoadServices();
        LoadDirections();
    }

    private void LoadServices()
    {
        var services = App.dbContext.Services
            .Include(s => s.Direction)
            .ThenInclude(d => d.Collection)
            .OrderBy(s => s.Id)
            .ToList();
        ServicesList.ItemsSource = services;
    }

    private void LoadDirections()
    {
        _directions = App.dbContext.Directions.Include(d => d.Collection).ToList();
    }

    private async void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new Window
        {
            Title = "Добавление услуги",
            Width = 400,
            Height = 500,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var stack = new StackPanel { Margin = new Thickness(20) };

        stack.Children.Add(new TextBlock { Text = "Название:" });
        var nameBox = new TextBox();
        stack.Children.Add(nameBox);

        stack.Children.Add(new TextBlock { Text = "Описание:", Margin = new Thickness(0, 10, 0, 5) });
        var descBox = new TextBox { Height = 80, TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        stack.Children.Add(descBox);

        stack.Children.Add(new TextBlock { Text = "Цена:", Margin = new Thickness(0, 10, 0, 5) });
        var priceBox = new NumericUpDown { Minimum = 0, Maximum = 100000, Value = 1000 };
        stack.Children.Add(priceBox);

        stack.Children.Add(new TextBlock { Text = "Длительность (мин):", Margin = new Thickness(0, 10, 0, 5) });
        var durationBox = new NumericUpDown { Minimum = 15, Maximum = 600, Value = 60 };
        stack.Children.Add(durationBox);

        stack.Children.Add(new TextBlock { Text = "Направление:", Margin = new Thickness(0, 10, 0, 5) });
        var directionCombo = new ComboBox();
        directionCombo.ItemsSource = _directions.Select(d => d.Name).ToList();
        stack.Children.Add(directionCombo);

        var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 20, 0, 0) };
        stack.Children.Add(saveBtn);

        dialog.Content = stack;

        saveBtn.Click += async (s, args) =>
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Введите название");
                return;
            }
            if (directionCombo.SelectedIndex < 0)
            {
                await MessageBoxHelper.ShowMessage("Ошибка", "Выберите направление");
                return;
            }

            var selectedDirection = _directions[directionCombo.SelectedIndex];

            var service = new Service
            {
                Name = nameBox.Text,
                Description = descBox.Text,
                Price = priceBox.Value ?? 1000,
                DurationMinutes = (int)(durationBox.Value ?? 60),
                DirectionId = selectedDirection.Id,
                LastModified = DateTime.Now
            };

            App.dbContext.Services.Add(service);
            await App.dbContext.SaveChangesAsync();
            await MessageBoxHelper.ShowMessage("Успех", "Услуга добавлена");
            dialog.Close();
            LoadServices();
        };

        await dialog.ShowDialog(GetWindow());
    }

    private async void EditButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Service service)
        {
            var dialog = new Window
            {
                Title = "Редактирование услуги",
                Width = 400,
                Height = 500,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(20) };

            stack.Children.Add(new TextBlock { Text = "Название:" });
            var nameBox = new TextBox { Text = service.Name };
            stack.Children.Add(nameBox);

            stack.Children.Add(new TextBlock { Text = "Описание:", Margin = new Thickness(0, 10, 0, 5) });
            var descBox = new TextBox { Text = service.Description, Height = 80, TextWrapping = Avalonia.Media.TextWrapping.Wrap };
            stack.Children.Add(descBox);

            stack.Children.Add(new TextBlock { Text = "Цена:", Margin = new Thickness(0, 10, 0, 5) });
            var priceBox = new NumericUpDown { Minimum = 0, Maximum = 100000, Value = service.Price };
            stack.Children.Add(priceBox);

            stack.Children.Add(new TextBlock { Text = "Длительность (мин):", Margin = new Thickness(0, 10, 0, 5) });
            var durationBox = new NumericUpDown { Minimum = 15, Maximum = 600, Value = service.DurationMinutes };
            stack.Children.Add(durationBox);

            stack.Children.Add(new TextBlock { Text = "Направление:", Margin = new Thickness(0, 10, 0, 5) });
            var directionCombo = new ComboBox();
            directionCombo.ItemsSource = _directions.Select(d => d.Name).ToList();
            var directionIndex = _directions.FindIndex(d => d.Id == service.DirectionId);
            directionCombo.SelectedIndex = directionIndex >= 0 ? directionIndex : 0;
            stack.Children.Add(directionCombo);

            var saveBtn = new Button { Content = "Сохранить", Margin = new Thickness(0, 20, 0, 0) };
            stack.Children.Add(saveBtn);

            dialog.Content = stack;

            saveBtn.Click += async (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    await MessageBoxHelper.ShowMessage("Ошибка", "Введите название");
                    return;
                }

                service.Name = nameBox.Text;
                service.Description = descBox.Text;
                service.Price = priceBox.Value ?? 1000;
                service.DurationMinutes = (int)(durationBox.Value ?? 60);
                if (directionCombo.SelectedIndex >= 0)
                {
                    var selectedDirection = _directions[directionCombo.SelectedIndex];
                    service.DirectionId = selectedDirection.Id;
                }
                service.LastModified = DateTime.Now;

                await App.dbContext.SaveChangesAsync();
                await MessageBoxHelper.ShowMessage("Успех", "Услуга обновлена");
                dialog.Close();
                LoadServices();
            };

            await dialog.ShowDialog(GetWindow());
        }
    }

    private async void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Service service)
        {
            var confirmed = await MessageBoxHelper.ShowConfirmation("Удаление", $"Удалить услугу '{service.Name}'?");
            if (confirmed)
            {
                App.dbContext.Services.Remove(service);
                await App.dbContext.SaveChangesAsync();
                await MessageBoxHelper.ShowMessage("Успех", "Услуга удалена");
                LoadServices();
            }
        }
    }

    private async void MastersButton_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Service service)
        {
            // Загружаем всех мастеров
            _allMasters = App.dbContext.Masters
                .Include(m => m.User)
                .ToList();

            var assignedMasters = App.dbContext.MasterServices
                .Where(ms => ms.ServiceId == service.Id)
                .Include(ms => ms.Master)
                .ThenInclude(m => m.User)
                .Select(ms => ms.Master)
                .ToList();

            var dialog = new Window
            {
                Title = $"Мастера для услуги: {service.Name}",
                Width = 450,
                Height = 450,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stack = new StackPanel { Margin = new Thickness(20) };

            stack.Children.Add(new TextBlock { Text = "Текущие мастера:", FontWeight = Avalonia.Media.FontWeight.Bold });
            var assignedList = new ListBox { Height = 150 };
            assignedList.ItemsSource = assignedMasters.Select(m => m.User.FullName).ToList();
            stack.Children.Add(assignedList);

            stack.Children.Add(new TextBlock { Text = "Добавить мастера:", Margin = new Thickness(0, 15, 0, 5) });
            var unassignedMasters = _allMasters.Where(m => !assignedMasters.Contains(m)).ToList();
            var masterCombo = new ComboBox();
            masterCombo.ItemsSource = unassignedMasters.Select(m => m.User.FullName).ToList();
            stack.Children.Add(masterCombo);

            var addBtn = new Button { Content = "Добавить", Margin = new Thickness(0, 5, 0, 0) };
            stack.Children.Add(addBtn);

            var removeBtn = new Button { Content = "Удалить выбранного", Margin = new Thickness(0, 10, 0, 0) };
            stack.Children.Add(removeBtn);

            var closeBtn = new Button { Content = "Закрыть", Margin = new Thickness(0, 20, 0, 0) };
            stack.Children.Add(closeBtn);

            dialog.Content = stack;

            addBtn.Click += async (s, args) =>
            {
                if (masterCombo.SelectedIndex >= 0 && masterCombo.SelectedIndex < unassignedMasters.Count)
                {
                    var selectedMaster = unassignedMasters[masterCombo.SelectedIndex];
                    var ms = new MasterService { MasterId = selectedMaster.Id, ServiceId = service.Id };
                    App.dbContext.MasterServices.Add(ms);
                    await App.dbContext.SaveChangesAsync();
                    await MessageBoxHelper.ShowMessage("Успех", "Мастер добавлен");
                    dialog.Close();
                    LoadServices();
                }
            };

            removeBtn.Click += async (s, args) =>
            {
                if (assignedList.SelectedIndex >= 0 && assignedList.SelectedIndex < assignedMasters.Count)
                {
                    var selectedMaster = assignedMasters[assignedList.SelectedIndex];
                    var ms = App.dbContext.MasterServices.FirstOrDefault(x => x.MasterId == selectedMaster.Id && x.ServiceId == service.Id);
                    if (ms != null)
                    {
                        App.dbContext.MasterServices.Remove(ms);
                        await App.dbContext.SaveChangesAsync();
                        await MessageBoxHelper.ShowMessage("Успех", "Мастер удален");
                        dialog.Close();
                        LoadServices();
                    }
                }
            };

            closeBtn.Click += (s, args) => dialog.Close();

            await dialog.ShowDialog(GetWindow());
        }
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadServices();
    }

    private Window? GetWindow() => this.VisualRoot as Window;
}