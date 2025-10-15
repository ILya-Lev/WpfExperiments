using System.Windows;

namespace Popup.App;

public interface INotificationService
{
    void Show(Window owner, string title, string message);
}

public class NotificationService : INotificationService
{
    // A list to keep track of currently open notifications.
    private static readonly List<NotificationWindow> OpenNotifications = new();
    private const double Margin = 10.0; // Margin from the screen edges.

    public void Show(Window owner, string title, string message)
    {
        var notification = new NotificationWindow(title, message) { Owner = owner };

        // Subscribe to the close event to manage the list and reposition others.
        notification.ClosedAnimationCompleted += OnNotificationClosed;

        PositionAndShow(notification);
    }

    private static void PositionAndShow(NotificationWindow notification)
    {
        var owner = notification.Owner;
        if (owner is null) return;

        // Get the primary screen's working area (excludes the taskbar).
        var workArea = new Rect(owner.Left, owner.Top, owner.ActualWidth, owner.ActualHeight);

        // Calculate the total height of existing notifications.
        double totalHeight = OpenNotifications
            .Where(n => n.Owner == owner)
            .Sum(win => win.ActualHeight > 0 ? win.ActualHeight + Margin : win.Height + Margin);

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
        foreach (var group in OpenNotifications.GroupBy(n => n.Owner))
        {
            var owner = group.Key;
            if (owner == null) continue;

            var workArea = new Rect(owner.Left, owner.Top, owner.ActualWidth, owner.ActualHeight);
            double currentTop = workArea.Bottom - Margin;

            foreach (var win in group)
            {
                var windowHeight = win.ActualHeight > 0 ? win.ActualHeight : win.Height;
                currentTop -= (windowHeight + Margin);
                // In a real app, you would animate this position change.
                // For simplicity, we are setting it directly.
                win.Top = currentTop;
            }
        }
    }
}
