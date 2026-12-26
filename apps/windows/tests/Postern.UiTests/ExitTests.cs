using System.Diagnostics;
using System.Runtime.InteropServices;
using FlaUI.Core.Definitions;

namespace Postern.UiTests;

/// <summary>
/// Postern really ends when it is quit. A PDF preview leaves a Direct3D device inside
/// Windows.Data.Pdf; releasing it while Windows unloads the process's DLLs (ExitProcess, after every
/// other thread is gone) can spin for ever in the graphics driver: a windowless Postern on a full
/// core that Task Manager can't end. So the app ends itself without unloading DLLs (ProcessEnd).
/// </summary>
public partial class IntegrationTests
{
    [Fact]
    public void Quit_AfterAPdfPreview_TheProcessEnds()
    {
        Skip();
        var runs = int.TryParse(Environment.GetEnvironmentVariable("POSTERN_UITEST_EXIT_RUNS"), out var n) ? n : 1;
        var stuck = new List<string>();
        for (var run = 0; run < runs; run++)
        {
            using var app = new App();
            FirstRow(app);
            SearchAndOpen(app, "Invoice #2026-117");
            if (!Shown(app.TryFind("Attachments", seconds: 3)))
                app.Find("MessageList").FindAllChildren(app.By.ByControlType(ControlType.ListItem)).First().Click();
            var files = app.Find("Attachments", seconds: 15);
            WaitUntil(() => files.FindAllChildren(app.By.ByControlType(ControlType.ListItem)).Length == 1, 15, "the invoice");
            var from = App.LogText().Length;
            files.FindAllChildren(app.By.ByControlType(ControlType.ListItem)).First().Click();
            app.Find("PreviewPdf", seconds: 20);
            App.WaitForLog("attachment: preview .pdf shown", from, 20);
            // With several runs: quit at different moments after the PDF was drawn, with the preview
            // closed again or still open.
            App.Wait((run % 4) * 4000);
            if (run % 2 == 0)
            {
                app.Click("PreviewClose");
                WaitUntil(() => !Shown(app.TryFind("PreviewTitle", seconds: 0.5)), 10, "the preview to close");
            }

            // The handle is only signalled once the last thread is gone (HasExited is true earlier).
            using var process = Process.GetProcessById(app.ProcessId);
            _ = process.SafeHandle;
            app.Window.Close();
            if (process.WaitForExit(20_000)) continue;
            process.Refresh();
            var cpu = process.TotalProcessorTime;
            var threads = process.Threads.Cast<ProcessThread>().Select(t => t.Id).ToList();
            // Don't leave it burning a core on the test machine: only ending its last thread helps.
            foreach (var id in threads)
            {
                var thread = OpenThread(0x0001 /* THREAD_TERMINATE */, false, id);
                if (thread == 0) continue;
                TerminateThread(thread, 1);
                CloseHandle(thread);
            }
            stuck.Add($"run {run + 1}: pid {process.Id}, {threads.Count} thread(s), {cpu.TotalSeconds:0} s CPU, ended by force: {process.WaitForExit(10_000)}");
        }
        Assert.True(stuck.Count == 0, $"Postern did not end in {stuck.Count} of {runs} runs: {string.Join("; ", stuck)}");
    }

    [DllImport("kernel32.dll")]
    private static extern nint OpenThread(uint access, bool inherit, int id);

    [DllImport("kernel32.dll")]
    private static extern bool TerminateThread(nint thread, uint code);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(nint handle);
}
