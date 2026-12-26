using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace Postern.App.Views.Settings;

/// <summary>
/// The inside of a settings card: icon, texts and the control at the right. The control goes under
/// the texts when beside them it would squeeze them into a narrow column (a narrow window, long
/// German words), or always with <c>stack</c>. A grid can't decide that.
/// </summary>
public sealed partial class SettingsRow : Panel
{
    private const double Gap = 16, RowGap = 10, MinText = 240, MinRow = 44;
    private readonly FrameworkElement? _icon, _control;
    private readonly FrameworkElement _texts;
    private readonly bool _stack;
    private bool _under;

    public SettingsRow(FrameworkElement? icon, FrameworkElement texts, FrameworkElement? control, bool stack)
    {
        (_icon, _texts, _control, _stack) = (icon, texts, control, stack);
        if (icon is not null) Children.Add(icon);
        Children.Add(texts);
        if (control is not null) Children.Add(control);
    }

    private double IconSpace => _icon is null ? 0 : _icon.DesiredSize.Width + Gap;

    protected override Size MeasureOverride(Size availableSize)
    {
        var any = new Size(double.PositiveInfinity, double.PositiveInfinity);
        _icon?.Measure(any);
        _control?.Measure(any);
        var width = availableSize.Width;
        var control = _control?.DesiredSize.Width ?? 0;
        if (double.IsInfinity(width))
        {
            _texts.Measure(any);
            width = IconSpace + _texts.DesiredSize.Width + (control > 0 ? Gap + control : 0);
        }
        var room = Math.Max(0, width - IconSpace);
        var beside = Math.Max(0, room - (control > 0 ? control + Gap : 0));
        _under = _control is not null && _stack;
        if (!_under && control > 0)
        {
            _texts.Measure(any);
            _under = beside < Math.Min(_texts.DesiredSize.Width, MinText);
        }
        _texts.Measure(new Size(_under ? room : beside, double.PositiveInfinity));
        if (_under) _control!.Measure(new Size(room, double.PositiveInfinity));
        var texts = _texts.DesiredSize.Height;
        var below = _control?.DesiredSize.Height ?? 0;
        var height = _under ? texts + (below > 0 ? RowGap + below : 0) : Math.Max(texts, below);
        return new Size(width, Math.Max(MinRow, Math.Max(height, _icon?.DesiredSize.Height ?? 0)));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var left = IconSpace;
        var room = Math.Max(0, finalSize.Width - left);
        var texts = _texts.DesiredSize.Height;
        if (_under)
        {
            var control = _control!.DesiredSize.Height;
            var all = texts + (control > 0 ? RowGap + control : 0);
            var top = Math.Max(0, (finalSize.Height - all) / 2);
            _icon?.Arrange(new Rect(0, top, _icon.DesiredSize.Width, Math.Max(texts, _icon.DesiredSize.Height)));
            _texts.Arrange(new Rect(left, top, room, texts));
            // A control asked to go under keeps the whole line; one that moved there keeps its own width.
            var w = _stack ? room : Math.Min(room, _control.DesiredSize.Width);
            _control.Arrange(new Rect(left, top + texts + RowGap, w, control));
        }
        else
        {
            var w = _control?.DesiredSize.Width ?? 0;
            _icon?.Arrange(new Rect(0, 0, _icon.DesiredSize.Width, finalSize.Height));
            _texts.Arrange(new Rect(left, 0, Math.Max(0, room - (w > 0 ? w + Gap : 0)), finalSize.Height));
            _control?.Arrange(new Rect(finalSize.Width - w, 0, w, finalSize.Height));
        }
        return finalSize;
    }
}
