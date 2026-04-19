using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace MathieuApp.Converters;

public class ServiceImagePathConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string imageFileName && !string.IsNullOrEmpty(imageFileName))
        {
            try
            {
                var uri = new Uri($"avares://MathieuApp/Assets/{imageFileName}");
                return new Bitmap(AssetLoader.Open(uri));
            }
            catch
            {
                return GetDefaultImage();
            }
        }
        return GetDefaultImage();
    }

    private Bitmap? GetDefaultImage()
    {
        try
        {
            var uri = new Uri("avares://MathieuApp/Assets/default.jpg");
            return new Bitmap(AssetLoader.Open(uri));
        }
        catch
        {
            return null;
        }
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}