using Helix.Maui;

namespace Poches.Services;

/// <summary>
/// Brief confirmation that something was saved: a Helix success toast that goes away on its own. Most saves close
/// their page right after, so the toast waits for that navigation and shows on the page the user lands on.
/// </summary>
public static class SuccessToast
{
    private static readonly TimeSpan Duration = TimeSpan.FromSeconds(2.5);
    private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(120);

    public static void Show(string message) => MainThread.BeginInvokeOnMainThread(async () =>
    {
        try
        {
            Haptic();
            await NavigationSettledAsync();
            HelixToasts.Show(message, new HelixToastOptions { Severity = HelixSeverity.Success, CloseAfter = Duration });
            SemanticScreenReader.Announce(message);
        }
        catch (Exception)
        {
            // A confirmation is a nicety: never let it break the action that was just saved.
        }
    });

    /// <summary>Waits until the top page has stayed the same for a moment (at most about 1.5 s).</summary>
    private static async Task NavigationSettledAsync()
    {
        var page = TopPage();
        var stable = 0;
        for (var attempt = 0; attempt < 12 && stable < 2; attempt++)
        {
            await Task.Delay(Step);
            var now = TopPage();
            stable = now == page ? stable + 1 : 0;
            page = now;
        }

        await PresentationGuard.WaitUntilSettledAsync();
    }

    private static Page? TopPage() =>
        Application.Current?.Windows.FirstOrDefault()?.Page is { } root
            ? root.Navigation.ModalStack.LastOrDefault() ?? Shell.Current?.CurrentPage ?? root
            : null;

    private static void Haptic()
    {
#if IOS
        new UIKit.UINotificationFeedbackGenerator().NotificationOccurred(UIKit.UINotificationFeedbackType.Success);
#else
        Palette.Haptic();
#endif
    }
}
