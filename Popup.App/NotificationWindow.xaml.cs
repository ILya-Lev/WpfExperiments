using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Popup.App;

public partial class NotificationWindow : Window
{
    public event EventHandler? ClosedAnimationCompleted;
    private readonly DispatcherTimer _closeTimer;

    public NotificationWindow(string title, string message)
    {
        InitializeComponent();
        TitleTextBlock.Text = title;
        MessageTextBlock.Text = message;

        _closeTimer = new DispatcherTimer()
        {
            Interval = TimeSpan.FromSeconds(5)
        };
        _closeTimer.Tick += CloseTimer_Tick;
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // Start the fade-in animation.
        var fadeInStoryboard = (Storyboard)Resources["FadeInStoryboard"]!;
        fadeInStoryboard.Begin(this);

        // Start the auto-close timer.
        _closeTimer.Start();
    }

    public void AnimateClose()
    {
        _closeTimer.Stop(); // Stop the timer if closing is initiated manually.
        var fadeOutStoryboard = (Storyboard)Resources["FadeOutStoryboard"]!;

        // Hook into the completed event to properly close the window and notify the manager.
        fadeOutStoryboard.Completed += (s, e) =>
        {
            Close();
            ClosedAnimationCompleted?.Invoke(this, EventArgs.Empty);
        };

        fadeOutStoryboard.Begin(this);
    }


    private void CloseTimer_Tick(object? sender, EventArgs e)
    {
        AnimateClose();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        AnimateClose();
    }
}