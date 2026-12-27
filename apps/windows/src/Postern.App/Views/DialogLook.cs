using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace Postern.App.Views;

/// <summary>
/// How the app's dialogs weigh their buttons (docs/dev/DESIGN.md): the thing you came to do is the accent
/// button. What can't be undone is red, and Enter then cancels, without painting Cancel in the accent.
/// </summary>
public static class DialogLook
{
    public static void Buttons(ContentDialog d, bool danger)
    {
        if (danger)
        {
            d.PrimaryButtonStyle = Settings.SettingsUi.DangerButtonStyle;
            d.DefaultButton = ContentDialogButton.None;
            d.Opened += (_, _) => (Part(d, "CloseButton") as Control)?.Focus(FocusState.Programmatic);
        }
        else
        {
            d.DefaultButton = ContentDialogButton.Primary;
        }
        FitLabels(d);
    }

    /// <summary>The buttons share the width evenly: as wide as the longest label needs, so none is cut off.</summary>
    private static void FitLabels(ContentDialog d)
    {
        string[] labels = [.. new[] { d.PrimaryButtonText, d.SecondaryButtonText, d.CloseButtonText }.Where(t => !string.IsNullOrEmpty(t))];
        double longest = 0;
        foreach (var label in labels)
        {
            var t = new TextBlock { Text = label, FontSize = 14, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold };
            t.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            longest = Math.Max(longest, t.DesiredSize.Width);
        }
        // A button's padding and border, the gaps between, the dialog's own padding.
        var need = Math.Ceiling(labels.Length * (longest + 28) + (labels.Length - 1) * 8 + 50);
        if (need <= 320) return;
        d.Resources["ContentDialogMinWidth"] = need;
        if (!d.Resources.TryGetValue("ContentDialogMaxWidth", out var max) || max is not double m || m < need) d.Resources["ContentDialogMaxWidth"] = Math.Max(548, need);
    }

    private static DependencyObject? Part(DependencyObject root, string name)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var c = VisualTreeHelper.GetChild(root, i);
            if (c is FrameworkElement { Name: var n } && n == name) return c;
            if (Part(c, name) is { } found) return found;
        }
        return null;
    }
}
