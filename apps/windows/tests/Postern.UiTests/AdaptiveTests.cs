using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;

namespace Postern.UiTests;

/// <summary>
/// What gives way as the window gets small: the sidebar becomes a rail that opens over the list,
/// the reading pane takes the list's place (with Back, Esc and Alt+Left), and the search filters
/// stay on one line. Resized live, in both directions.
/// </summary>
public partial class MailActionTests
{
    private static void Resize(App app, int width, int height)
    {
        app.Window.Patterns.Transform.Pattern.Move(0, 0);
        app.Window.Patterns.Transform.Pattern.Resize(width, height);
        App.Wait(1200);
    }

    private static bool Visible(App app, string id) => Shown(app.TryFind(id, seconds: 0.5));

    [Theory]
    [InlineData("light", "en")]
    [InlineData("dark", "de")]
    public void List_NarrowWindowGivesTheMailTheRoom(string theme, string lang)
    {
        Skip();
        var stamp = Stamp();
        using var app = new App(theme, lang: lang);
        _current = app;
        _useEngine = false;
        var subject = "Narrow " + stamp;
        List(app);
        Inject(subject);
        WaitForMail(app, subject);

        // Wide: the whole sidebar beside list and reading pane.
        Resize(app, 1400, 800);
        Assert.False(Visible(app, "SidebarButton"));
        Assert.True(Visible(app, "ReaderEmptyText"));
        Assert.True(app.Find("NavList").BoundingRectangle.Width > 200);

        // Medium: a rail of icons, still two panes.
        Resize(app, 1000, 800);
        Assert.True(Visible(app, "SidebarButton"));
        Assert.True(app.Find("NavList").BoundingRectangle.Width < 60);
        Assert.True(Visible(app, "ReaderEmptyText"));

        // The whole sidebar opens over the list, and Esc or choosing closes it.
        app.Click("SidebarButton");
        WaitUntil(() => app.Find("NavList").BoundingRectangle.Width > 200, 10, "the sidebar over the list");
        Keyboard.Press(VirtualKeyShort.ESCAPE);
        Keyboard.Release(VirtualKeyShort.ESCAPE);
        WaitUntil(() => app.Find("NavList").BoundingRectangle.Width < 60, 10, "the rail again");

        // Narrow: no sliver of a reading pane; a conversation opens in the list's place.
        Resize(app, 780, 600);
        Assert.False(Visible(app, "ReaderEmptyText"));
        Assert.True(List(app).BoundingRectangle.Width > 600);
        Row(app, subject, 20)!.Click();
        WaitUntil(() => Visible(app, "ReaderBack"), 15, "the conversation with a way back");
        Assert.False(Visible(app, "ThreadList"));
        Keyboard.Press(VirtualKeyShort.ESCAPE);
        Keyboard.Release(VirtualKeyShort.ESCAPE);
        WaitUntil(() => Visible(app, "ThreadList"), 10, "the list after Esc");

        Row(app, subject, 20)!.Click();
        WaitUntil(() => Visible(app, "ReaderBack"), 15, "the conversation again");
        Keyboard.TypeSimultaneously(VirtualKeyShort.ALT, VirtualKeyShort.LEFT);
        WaitUntil(() => Visible(app, "ThreadList"), 10, "the list after Alt+Left");

        // Open, widen (side by side, same conversation), narrow again (still open).
        Row(app, subject, 20)!.Click();
        WaitSubject(app, s => s?.Contains(subject, StringComparison.Ordinal) == true, subject);
        Resize(app, 1400, 800);
        Assert.True(Visible(app, "ThreadList"));
        Assert.False(Visible(app, "ReaderBack"));
        WaitSubject(app, s => s?.Contains(subject, StringComparison.Ordinal) == true, subject);
        Resize(app, 780, 600);
        Assert.True(Visible(app, "ReaderBack"));
        app.Click("ReaderBack");
        WaitUntil(() => Visible(app, "ThreadList"), 10, "the list after Back");
        // The focus stayed with the mail: the search box didn't get it (and drop its suggestions).
        App.Wait(500);
        Assert.NotEqual("TextBox", app.Automation.FocusedElement().ClassName);

        // Search filters: one line at any width, and a search with few hits lists each mail once.
        app.Window.SetForeground();
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_F);
        App.Wait(600);
        App.Type(stamp);
        Keyboard.Press(VirtualKeyShort.RETURN);
        Keyboard.Release(VirtualKeyShort.RETURN);
        var chips = app.Find("SearchChips", seconds: 20);
        var buttons = chips.FindAllDescendants(app.By.ByControlType(ControlType.Button));
        Assert.True(buttons.Length >= 5);
        Assert.Single(buttons.Select(b => b.BoundingRectangle.Top).Distinct());
        WaitRow(app, subject, true);
        Assert.False(Visible(app, "TopResult"));
        app.Shot("narrow-search-" + lang);
    }
}
