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
        _notificationService.Show("popup triggered", "you've just clicked the show popup button and here I am");
    }
}