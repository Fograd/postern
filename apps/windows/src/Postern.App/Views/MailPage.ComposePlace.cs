using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Postern.App.Services;
using Postern.App.Services.Desktop;
using Postern.Core.Localization;

namespace Postern.App.Views;

/// <summary>
/// A message written in the mail window instead of in a window of its own
/// (<see cref="DesktopSettings.ComposePlace"/>): in the reading pane's place, or on a card in the lower
/// right corner. Its header has "Open in its own window" and Close (which keeps the draft).
///
/// In the reading pane, opening a conversation puts the message aside (nothing is closed or lost): a
/// button in the lower right corner brings it back.
/// </summary>
public sealed partial class MailPage
{
    private ComposeWindow? _own;
    private Border? _ownFrame;
    private Grid? _ownHost;
    private TextBlock? _ownTitle, _ownAsideText;
    private Button? _ownFold, _ownAside;
    private bool _ownFolded;

    private void InitComposePlace()
    {
        ComposeWindow.Placer = PlaceCompose;
        RootGrid.SizeChanged += (_, _) => LayoutOwn();
        // The conversation that is open already: a click on its row goes back to it, too.
        ThreadList.Tapped += (_, e) =>
        {
            if ((e.OriginalSource as FrameworkElement)?.DataContext is ThreadItem { IsHeader: false } t && t.Id == _shownThreadId) PutOwnAside();
        };
    }

    /// <summary>Writes the message here when the setting says so and there is room; false: a window of its own.</summary>
    private bool PlaceCompose(AppSession s, ComposeRequest r)
    {
        if (s != _s || DesktopSettings.ComposePlace == "window" || Settings.SettingsView.IsOpen || !IsLoaded) return false;
        if (HostWindow is not { AppWindow.IsVisible: true } window) return false;
        // An answer to the open conversation goes under it.
        if (r.Mode is "reply" or "replyAll" or "forward" && _detail is { } d && Reader.Visibility == Visibility.Visible && d.Messages.Any(m => m.Id == r.MessageId))
        {
            window.Activate();
            if (_inline is not null) _inline.Activate();
            else WriteInline(r with { ThreadId = d.Thread.Id }, d.Thread.Id);
            return true;
        }
        if (_own is not null) return false; // one here; another gets its own window
        BuildOwn();
        var w = ComposeWindow.OpenInline(_s, r, _ownHost!, _windowHandle, standalone: true);
        if (w is null) return false;
        _own = w;
        _ownFolded = false;
        w.HeadingChanged += t =>
        {
            _ownTitle!.Text = t;
            // "Continue writing: Lunch on Friday"; the bare "New message" would read like the button that starts one.
            _ownAsideText!.Text = t == Loc.Get("Compose_TitleNew") ? Loc.Get("ComposePlace_ContinueTip") : Loc.Format("ComposePlace_Continue", t);
            AutomationProperties.SetName(_ownAside!, _ownAsideText.Text);
        };
        w.Closed += (_, _) =>
        {
            if (_own != w) return;
            _own = null;
            _ownFrame!.Visibility = _ownAside!.Visibility = Visibility.Collapsed;
            FocusList();
        };
        _ownFrame!.Visibility = Visibility.Visible;
        _ownAside!.Visibility = Visibility.Collapsed;
        LayoutOwn();
        window.Activate();
        Log.Info($"compose: here ({DesktopSettings.ComposePlace})");
        return true;
    }

    private void BuildOwn()
    {
        if (_ownFrame is not null) return;
        static Button Quiet(string glyph, string id, string name, Action act)
        {
            var b = new Button { Content = new FontIcon { Glyph = glyph, FontSize = 12 }, Width = 32, Height = 28, Padding = new Thickness(0), Background = Ui.Transparent, BorderThickness = new Thickness(0) };
            AutomationProperties.SetAutomationId(b, id);
            AutomationProperties.SetName(b, name);
            ToolTipService.SetToolTip(b, name);
            b.Click += (_, _) => act();
            return b;
        }
        _ownTitle = new TextBlock { Style = Settings.SettingsUi.StyleRes("BodyStrongTextBlockStyle"), TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
        AutomationProperties.SetAutomationId(_ownTitle, "ComposeHereTitle");
        _ownFold = Quiet("\uE921", "ComposeHereFold", Loc.Get("ComposePlace_Fold"), () =>
        {
            _ownFolded = !_ownFolded;
            LayoutOwn();
            if (!_ownFolded) _own?.Activate();
        });
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, VerticalAlignment = VerticalAlignment.Center };
        buttons.Children.Add(_ownFold);
        buttons.Children.Add(Quiet("\uE8A7", "ComposeHerePopOut", Loc.Get("ComposePlace_PopOut"), () => _ = _own?.PopOutAsync()));
        buttons.Children.Add(Quiet("\uE711", "ComposeHereClose", Loc.Get("Compose_CloseKeep"), () => _ = _own?.CloseAndKeepDraftAsync()));
        var head = new Grid { Height = 44, Padding = new Thickness(16, 0, 8, 0), ColumnSpacing = 8 };
        head.ColumnDefinitions.Add(new ColumnDefinition());
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(_ownTitle);
        Grid.SetColumn(buttons, 1);
        head.Children.Add(buttons);
        _ownHost = new Grid();
        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition());
        body.Children.Add(head);
        Grid.SetRow(_ownHost, 1);
        body.Children.Add(_ownHost);
        _ownFrame = new Border
        {
            Child = body, CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Visibility = Visibility.Collapsed,
            Background = Settings.SettingsUi.Res("SolidBackgroundFillColorBaseBrush"), BorderBrush = Settings.SettingsUi.Res("CardStrokeColorDefaultBrush"),
            Shadow = new ThemeShadow(),
        };
        AutomationProperties.SetAutomationId(_ownFrame, "ComposeHere");
        Canvas.SetZIndex(_ownFrame, 6);
        RootGrid.Children.Add(_ownFrame);

        _ownAsideText = new TextBlock { MaxWidth = 240, TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis };
        var aside = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        aside.Children.Add(new FontIcon { Glyph = "\uE70F", FontSize = 14 });
        aside.Children.Add(_ownAsideText);
        _ownAside = new Button
        {
            Content = aside, Style = Settings.SettingsUi.StyleRes("AccentButtonStyle"), CornerRadius = new CornerRadius(18), Padding = new Thickness(16, 8, 16, 8), Visibility = Visibility.Collapsed,
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 32, 76), Shadow = new ThemeShadow(), Translation = new System.Numerics.Vector3(0, 0, 32),
        };
        AutomationProperties.SetAutomationId(_ownAside, "ComposeHereContinue");
        ToolTipService.SetToolTip(_ownAside, Loc.Get("ComposePlace_ContinueTip"));
        _ownAside.Click += (_, _) =>
        {
            _ownAside.Visibility = Visibility.Collapsed;
            _ownFrame.Visibility = Visibility.Visible;
            _own?.Activate();
        };
        Place(_ownAside, 1, 1, 2, _ownAside.Margin);
        Grid.SetRowSpan(_ownAside, 2);
        Canvas.SetZIndex(_ownAside, 5);
        RootGrid.Children.Add(_ownAside);
        ActualThemeChanged += (_, _) =>
        {
            _ownFrame.Background = Settings.SettingsUi.Res("SolidBackgroundFillColorBaseBrush");
            _ownFrame.BorderBrush = Settings.SettingsUi.Res("CardStrokeColorDefaultBrush");
        };
    }

    /// <summary>Where the message stands now: the reading pane's place (the whole mail area without one beside the list), or the corner.</summary>
    private void LayoutOwn()
    {
        if (_ownFrame is null || _own is null) return;
        var corner = DesktopSettings.ComposePlace == "corner";
        _ownFold!.Visibility = corner ? Visibility.Visible : Visibility.Collapsed;
        if (!corner) _ownFolded = false;
        _ownHost!.Visibility = _ownFolded ? Visibility.Collapsed : Visibility.Visible;
        ((FontIcon)_ownFold.Content).Glyph = _ownFolded ? "\uE70E" : "\uE921";
        var foldName = Loc.Get(_ownFolded ? "ComposePlace_Unfold" : "ComposePlace_Fold");
        AutomationProperties.SetName(_ownFold, foldName);
        ToolTipService.SetToolTip(_ownFold, foldName);
        Grid.SetRowSpan(_ownFrame, 2);
        if (corner)
        {
            var room = RootGrid.ActualWidth - RootGrid.ColumnDefinitions[0].ActualWidth - 40;
            Place(_ownFrame, 1, 1, 2, new Thickness(0, 0, 24, 24));
            _ownFrame.HorizontalAlignment = HorizontalAlignment.Right;
            _ownFrame.VerticalAlignment = VerticalAlignment.Bottom;
            _ownFrame.Width = _ownFolded ? Math.Min(320, room) : Math.Clamp(room, 320, 640);
            _ownFrame.Height = _ownFolded ? 46 : Math.Clamp(RootGrid.ActualHeight - 80, 320, 620);
            _ownFrame.Translation = new System.Numerics.Vector3(0, 0, 48);
            return;
        }
        var beside = _paneMode == "right";
        Place(_ownFrame, 1, beside ? 2 : 1, beside ? 1 : 2, new Thickness(beside ? 4 : 0, 0, 8, 8));
        _ownFrame.HorizontalAlignment = HorizontalAlignment.Stretch;
        _ownFrame.VerticalAlignment = VerticalAlignment.Stretch;
        _ownFrame.Width = _ownFrame.Height = double.NaN;
        _ownFrame.Translation = default;
    }

    /// <summary>A conversation opens where the message is being written: the message steps aside, unfinished and untouched.</summary>
    private void PutOwnAside()
    {
        if (_own is null || _ownFrame is not { Visibility: Visibility.Visible } || DesktopSettings.ComposePlace == "corner") return;
        _ownFrame.Visibility = Visibility.Collapsed;
        _ownAside!.Visibility = Visibility.Visible;
    }

    /// <summary>The choice changed while writing here: between pane and corner the message only moves.</summary>
    private void OnComposePlaceChanged()
    {
        if (_own is null) return;
        if (DesktopSettings.ComposePlace == "window")
        {
            _ = _own.PopOutAsync();
            return;
        }
        _ownAside!.Visibility = Visibility.Collapsed;
        _ownFrame!.Visibility = Visibility.Visible;
        LayoutOwn();
    }

    /// <summary>The keyboard goes back to the conversation list.</summary>
    public void FocusList()
    {
        if (ListPane.Visibility == Visibility.Visible && ThreadList.Visibility == Visibility.Visible) ThreadList.Focus(FocusState.Programmatic);
    }
}
