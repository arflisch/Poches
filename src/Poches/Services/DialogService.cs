using Poches.Localization;
using Helix.Maui;

namespace Poches.Services;

public interface IDialogService
{
    Task AlertAsync(string title, string message);

    Task<bool> ConfirmAsync(string title, string message, string accept, string? cancel = null);

    /// <summary>Shows an action sheet and returns the chosen option, or null when cancelled.</summary>
    Task<string?> ChooseAsync(string title, string? destructive, params string[] options);

    /// <summary>Asks for a short text; returns null when cancelled.</summary>
    Task<string?> PromptAsync(string title, string placeholder, string initialValue, int maxLength);
}

/// <summary>Dialogs and action sheets drawn by Helix, on top of the current page (modal sheets included).</summary>
public sealed class DialogService : IDialogService
{
    private static string Cancel => Loc.Get("Common_Cancel");

    private static string Ok => Loc.Get("Common_Ok");

    public async Task AlertAsync(string title, string message)
    {
        await PresentationGuard.WaitUntilSettledAsync();
        using var _ = HideTabBar();
        var ok = new HelixButton { Text = Ok, HorizontalOptions = LayoutOptions.End };
        var content = new VerticalStackLayout { Spacing = 16, Children = { Message(message), ok } };
        ok.Clicked += (_, _) => HelixDialogs.Close(content);
        await HelixDialogs.ShowAsync<object>(content, title);
    }

    public async Task<bool> ConfirmAsync(string title, string message, string accept, string? cancel = null)
    {
        await PresentationGuard.WaitUntilSettledAsync();
        using var _ = HideTabBar();
        return await HelixConfirm.AskAsync(title, message, accept, cancel ?? Cancel);
    }

    public async Task<string?> ChooseAsync(string title, string? destructive, params string[] options)
    {
        await PresentationGuard.WaitUntilSettledAsync();
        using var _ = HideTabBar();
        string? choice = null;
        // The menu button is never shown: only its action sheet is, which Helix opens on the current page.
        var menu = new HelixMenuButton { MenuTitle = title };
        if (destructive is not null)
            menu.Items.Add(Option(destructive, isDanger: true));
        foreach (var option in options)
            menu.Items.Add(Option(option, isDanger: false));
        await menu.OpenAsync();
        return choice;

        HelixMenuItem Option(string text, bool isDanger)
        {
            var item = new HelixMenuItem { Text = text, IsDanger = isDanger };
            item.Clicked += (_, _) => choice = text;
            return item;
        }
    }

    public async Task<string?> PromptAsync(string title, string placeholder, string initialValue, int maxLength)
    {
        await PresentationGuard.WaitUntilSettledAsync();
        using var _ = HideTabBar();
        return await PromptFieldAsync(title, null, initialValue, placeholder, maxLength, Keyboard.Text);
    }

    /// <summary>A field with Cancel / OK; the text, or null when cancelled (×, Cancel or a tap outside).</summary>
    private static async Task<string?> PromptFieldAsync(string title, string? message, string value, string placeholder,
        int maxLength, Keyboard keyboard)
    {
        var field = new HelixTextField
        {
            Text = value,
            Placeholder = placeholder,
            MaxLength = maxLength,
            Keyboard = keyboard,
            IsClearable = true,
        };
        var cancel = new HelixButton { Text = Cancel, Variant = HelixVariant.Outline, Tone = HelixTone.Neutral };
        var ok = new HelixButton { Text = Ok };
        var content = new VerticalStackLayout
        {
            Spacing = 12,
            Children =
            {
                field,
                new HorizontalStackLayout { Spacing = 8, HorizontalOptions = LayoutOptions.End, Children = { cancel, ok } },
            },
        };
        if (!string.IsNullOrEmpty(message))
            content.Children.Insert(0, Message(message));

        void Submit() => HelixDialogs.Close(content, field.Text ?? string.Empty);
        cancel.Clicked += (_, _) => HelixDialogs.Close(content);
        ok.Clicked += (_, _) => Submit();
        field.Completed += (_, _) => Submit();
        field.Loaded += (_, _) => field.Focus();
        return await HelixDialogs.ShowAsync<string>(content, title);
    }

    /// <summary>
    /// Hides the tab bar while a dialog is open over a tab page: Helix draws the dialog and its dim inside the page, so
    /// the floating iOS tab bar would stay bright and over the bottom of an action sheet. The native call, not
    /// Shell.TabBarIsVisible: with that one, the hidden bar still takes the taps meant for the sheet's Cancel button.
    /// </summary>
    private static TabBarRestore HideTabBar()
    {
#if IOS
        if (OperatingSystem.IsIOSVersionAtLeast(18)
            && Shell.Current is { } shell && shell.Navigation.ModalStack.Count == 0
            && FindTabBarController(Platform.GetCurrentUIViewController()) is { TabBarHidden: false } tabs)
        {
            tabs.SetTabBarHidden(true, true);
            return new TabBarRestore(() =>
            {
                if (OperatingSystem.IsIOSVersionAtLeast(18))
                    tabs.SetTabBarHidden(false, true);
            });
        }
#endif
        return new TabBarRestore(null);
    }

#if IOS
    private static UIKit.UITabBarController? FindTabBarController(UIKit.UIViewController? controller)
    {
        if (controller is null or UIKit.UITabBarController)
            return controller as UIKit.UITabBarController;
        foreach (var child in controller.ChildViewControllers)
        {
            if (FindTabBarController(child) is { } tabs)
                return tabs;
        }
        return null;
    }
#endif

    private sealed class TabBarRestore(Action? restore) : IDisposable
    {
        public void Dispose() => restore?.Invoke();
    }

    private static Label Message(string text)
    {
        var label = new Label { Text = text, FontSize = 14 };
        label.SetDynamicResource(Label.TextColorProperty, HelixKeys.TextMuted);
        return label;
    }
}
