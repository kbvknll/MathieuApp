using Avalonia.Controls;

namespace MathieuApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainControl.Content = new MainContentControl();
        }
    }
}