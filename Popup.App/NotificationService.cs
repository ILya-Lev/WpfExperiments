using System.Windows;

namespace Popup.App;

public interface INotificationService
{
    void Show(string title, string message);
}

public class NotificationService : INotificationService
{
    // A list to keep track of currently open notifications.
    private static readonly List<NotificationWindow> OpenNotifications = new();
    private const double Margin = 10.0; // Margin from the screen edges.

    public void Show(string title, string message)
    {
        var notification = new NotificationWindow(title, message);
        
        // Subscribe to the close event to manage the list and reposition others.
        notification.ClosedAnimationCompleted += OnNotificationClosed;
        
        PositionAndShow(notification);
    }
    
    private static void PositionAndShow(NotificationWindow notification)
    {
        // Get the primary screen's working area (excludes the taskbar).
        var workArea = SystemParameters.WorkArea;

        // Calculate the total height of existing notifications.
        double totalHeight = OpenNotifications.Sum(win => win.ActualHeight + Margin);

        // Position the new notification at the bottom-right of the screen,
        // stacked on top of any existing notifications.
        notification.Left = workArea.Right - notification.Width - Margin;
        notification.Top = workArea.Bottom - notification.Height - totalHeight - Margin;
        
        OpenNotifications.Add(notification);
        notification.Show();
    }

    private static void OnNotificationClosed(object? sender, System.EventArgs e)
    {
        if (sender is not NotificationWindow closedWindow) return;

        // Unsubscribe from the event to prevent memory leaks.
        closedWindow.ClosedAnimationCompleted -= OnNotificationClosed;
        
        // Remove the closed window from our list.
        OpenNotifications.Remove(closedWindow);
        
        // Reposition the remaining windows to fill the gap.
        RepositionAll();
    }
    
    private static void RepositionAll()
    {
        var workArea = SystemParameters.WorkArea;
        double currentTop = workArea.Bottom - Margin;

        // Iterate through open notifications in reverse to stack from the bottom up.
        foreach (var win in OpenNotifications.AsEnumerable().Reverse())
        {
            currentTop -= (win.ActualHeight + Margin);
            // In a real app, you would animate this position change.
            // For simplicity, we are setting it directly.
            win.Top = currentTop;
        }
    }
}
