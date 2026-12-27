using Microsoft.UI.Windowing;
using Windows.Graphics;

namespace Postern.App.Services;

/// <summary>Opens a window at a size that fits its screen, and wholly on it.</summary>
public static class WindowFit
{
    /// <summary>
    /// Sizes the window (in effective pixels, <paramref name="scale"/> is the screen's), at most the
    /// screen without the taskbar, and moves it back when Windows placed it so that an edge would be
    /// off the screen or under the taskbar.
    /// </summary>
    public static void Size(AppWindow window, double width, double height, double scale)
    {
        var work = DisplayArea.GetFromWindowId(window.Id, DisplayAreaFallback.Nearest).WorkArea;
        var size = new SizeInt32(Math.Min((int)(width * scale), work.Width), Math.Min((int)(height * scale), work.Height));
        var x = Math.Clamp(window.Position.X, work.X, work.X + work.Width - size.Width);
        var y = Math.Clamp(window.Position.Y, work.Y, work.Y + work.Height - size.Height);
        window.MoveAndResize(new RectInt32(x, y, size.Width, size.Height));
    }
}
