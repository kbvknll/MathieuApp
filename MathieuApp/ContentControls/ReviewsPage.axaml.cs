using Avalonia.Controls;
using MathieuApp.Data;
using System.Linq;

namespace MathieuApp;

public partial class ReviewsPage : UserControl
{
    public ReviewsPage()
    {
        InitializeComponent();
        LoadReviews();
    }

    private void LoadReviews()
    {
        var reviews = App.dbContext.Reviews
            .Where(r => r.ClientId == Auth.CurrentUserId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
        ReviewsList.ItemsSource = reviews;
    }
}