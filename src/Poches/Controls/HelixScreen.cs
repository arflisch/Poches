using Helix.Maui;

namespace Poches.Controls;

/// <summary>
/// Root of a screen drawn with Helix. It hosts the screen's dialogs, sheets and toasts (so they dim the whole page and
/// open without moving the page into a host first), and gives the labels and fields under it, Helix's own included,
/// the system font that Helix uses: the app-wide implicit styles still set Open Sans for the screens not migrated yet.
/// </summary>
public class HelixScreen : HelixHost
{
    public HelixScreen()
    {
        Resources.Add(SystemFont(typeof(Label), Label.FontFamilyProperty));
        Resources.Add(SystemFont(typeof(Entry), Entry.FontFamilyProperty));
        Resources.Add(SystemFont(typeof(Editor), Editor.FontFamilyProperty));
    }

    private static Style SystemFont(Type type, BindableProperty fontFamily) =>
        new(type) { Setters = { new Setter { Property = fontFamily, Value = null } } };
}
