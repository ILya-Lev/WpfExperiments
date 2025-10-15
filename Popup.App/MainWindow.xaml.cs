using System.Windows;

namespace Popup.App;

public partial class MainWindow : Window
{
    private readonly INotificationService _notificationService;

    public MainWindow(INotificationService notificationService)
    {
        _notificationService = notificationService;
        InitializeComponent();
    }

    private void ShowNotificationButton_Click(object sender, RoutedEventArgs e)
    {
        var dt = DateTime.Now;
        _notificationService.Show(this, "popup triggered", $"{dt:F} {dt.Millisecond}");
    }
}