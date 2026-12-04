using System;
using System.Globalization;
using System.Text.Json;
using Alternet.UI;

namespace CertExam_Studios_AlterNETUI_Test;

public partial class MainWindow
{
    private sealed class DetachedPane(Window window, WebBrowser view)
    {
        internal Window Window { get; } = window;
        internal WebBrowser View { get; } = view;
        internal string? LastHtml { get; set; }
        internal bool RequestPending { get; set; }
        internal bool RedockOnClose { get; set; }
    }

    private static readonly string[] DockablePaneNames = ["Exam Explorer", "Properties", "Menu Bar", "Toolbar", "Formatting Toolbar"];
    private readonly DetachedPane?[] detachedPanes = new DetachedPane?[DockablePaneNames.Length];
    private const string PaneNavigation = "https://certexam.invalid/pane/";
    private const int PaneRequestId = 4100;
    private const int PaneDropRequestId = 4200;
    private bool closingPanes;

    private void InitializeDetachedPanes()
    {
        Closing += (_, args) =>
        {
            if (args.Cancel) return;
            closingPanes = true;
            foreach (var pane in detachedPanes)
                pane?.Window.Close();
        };
        browser.ScriptResult += (_, args) =>
        {
            long request = args.ClientData.ToInt64();
            long dropIndex = request - PaneDropRequestId;
            if (dropIndex >= 0 && dropIndex < detachedPanes.Length)
            {
                if (!args.IsError && args.Text?.Trim('"') == "true" && detachedPanes[dropIndex] is { } dropped)
                    App.InvokeIdle(() => { if (detachedPanes[dropIndex] == dropped) DockPane(dropped); });
                return;
            }
            long index = request - PaneRequestId;
            if (index < 0 || index >= detachedPanes.Length || detachedPanes[index] is not { } pane) return;
            pane.RequestPending = false;
            if (args.IsError || string.IsNullOrEmpty(args.Text)) return;

            string html = args.Text;
            if (html.StartsWith('"'))
            {
                try { html = JsonSerializer.Deserialize<string>(html) ?? ""; }
                catch (JsonException) { return; }
            }
            if (!html.StartsWith('<') || html == pane.LastHtml) return;
            pane.LastHtml = html;
            pane.View.RunScriptAsync($"window.renderPane({JsonSerializer.Serialize(html)});", null);
        };
    }

    private bool HandlePaneNavigation(string url)
    {
        if (!url.StartsWith(PaneNavigation, StringComparison.Ordinal)) return false;
        if (url == PaneNavigation + "reset")
        {
            App.InvokeIdle(() =>
            {
                foreach (var pane in detachedPanes)
                    if (pane != null) DockPane(pane);
                SavePaneLayout("0/0");
                browser.RunScriptAsync("window.resetPaneLayout();", null);
            });
            return true;
        }
        if (url[PaneNavigation.Length..].Split('/') is [string action, string id] &&
            int.TryParse(id, out int index) && index >= 0 && index < detachedPanes.Length)
        {
            if (action == "open") App.InvokeIdle(() => Run(() => OpenDetachedPane(index)));
            else if (action == "drag")
                App.InvokeIdle(() => Run(() => OpenDetachedPane(index, Mouse.GetPosition(1f))));
            else if (action == "close")
                App.InvokeIdle(() =>
                {
                    if (detachedPanes[index] is { } pane) DockPane(pane);
                });
        }
        return true;
    }

    private static void DockPane(DetachedPane pane)
    {
        pane.RedockOnClose = true;
        pane.Window.Close();
    }

    private void OpenDetachedPane(int index, Alternet.Drawing.PointD? position = null)
    {
        if (closingPanes || detachedPanes[index] != null) return;
        string name = DockablePaneNames[index];
        var window = new Window
        {
            Owner = this, Title = name + " — CertExam Studio",
            Width = index switch { 2 => 460, 4 => 745, _ => 360 },
            Height = index switch { 2 => 90, 3 or 4 => 115, _ => 470 },
            Layout = LayoutStyle.Dock, Resizable = true, MinimizeEnabled = true, MaximizeEnabled = true
        };
        if (position is { } point)
        {
            window.StartLocation = WindowStartLocation.Manual;
            window.LocationInPixels = new((int)point.X - 16, (int)point.Y - 12);
        }
        var view = new WebBrowser("about:blank") { Dock = DockStyle.Fill, HasBorder = false, ContextMenuEnabled = false };
        var pane = new DetachedPane(window, view);
        detachedPanes[index] = pane;
        bool loading = false;
        view.Loaded += (_, _) =>
        {
            if (loading) return;
            loading = true;
            App.InvokeIdle(() =>
            {
                if (detachedPanes[index] == pane) view.NavigateToString(DetachedPaneHtml(), "about:blank");
            });
        };
        Timer? dragTimer = null;
        bool shown = false;
        void StartDrag(bool moveWindow, bool allowDock)
        {
            if (dragTimer != null || Mouse.LeftButton != MouseButtonState.Pressed) return;
            var start = Mouse.GetPosition(1f);
            var origin = window.LocationInPixels;
            Alternet.Drawing.PointD? lastPointer = null;
            dragTimer = new Timer(24);
            dragTimer.Tick += (_, _) =>
            {
                var pointer = Mouse.GetPosition(1f);
                bool released = Mouse.LeftButton != MouseButtonState.Pressed;
                if (released)
                {
                    dragTimer?.Dispose();
                    dragTimer = null;
                }
                else if (moveWindow)
                {
                    var location = new Alternet.Drawing.PointI(
                        origin.X + (int)(pointer.X - start.X), origin.Y + (int)(pointer.Y - start.Y));
                    if (window.LocationInPixels != location) window.LocationInPixels = location;
                }
                if (allowDock && (released || lastPointer != pointer))
                {
                    lastPointer = pointer;
                    var client = Mouse.GetPosition(browser);
                    string point = FormattableString.Invariant($"{client.X}, {client.Y}");
                    browser.RunScriptAsync($"window.previewPaneDock({index}, {point}, {(released ? "true" : "false")});",
                        released ? new IntPtr(PaneDropRequestId + index) : null);
                }
            };
            dragTimer.Start();
        }

        window.LocationChanged += (_, _) =>
        {
            if (shown) StartDrag(moveWindow: false, allowDock: true);
        };
        view.Navigating += (_, args) =>
        {
            string url = args.Url ?? "";
            if (url == "about:blank" || (loading && url.StartsWith("data:text/html", StringComparison.OrdinalIgnoreCase)))
                return;
            args.Cancel = true;
            const string sizedSync = PaneNavigation + "sync/";
            if (url == PaneNavigation + "sync" || (index == 2 && url.StartsWith(sizedSync, StringComparison.Ordinal)))
                App.InvokeIdle(() =>
                {
                    if (detachedPanes[index] != pane) return;
                    if (index == 2 && url.Length > sizedSync.Length &&
                        int.TryParse(url.AsSpan(sizedSync.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int height))
                    {
                        int target = Math.Clamp(height, 90, 560);
                        if (window.Height != target) window.Height = target;
                        if (view.Size != window.ClientSize)
                        {
                            window.PerformLayout();
                            view.Size = window.ClientSize;
                        }
                    }
                    RequestPaneSnapshot(index, pane);
                });
            else if (url == PaneNavigation + "move")
                App.InvokeIdle(() => { if (detachedPanes[index] == pane) StartDrag(moveWindow: true, allowDock: true); });
            else if (url.StartsWith(PaneNavigation + "shortcut/", StringComparison.Ordinal))
            {
                string shortcut = Uri.UnescapeDataString(url[(PaneNavigation.Length + "shortcut/".Length)..]);
                App.InvokeIdle(() => browser.RunScriptAsync($"window.runFileShortcut({JsonSerializer.Serialize(shortcut)});", null));
            }
            else if (url.StartsWith(PaneNavigation + "action/", StringComparison.Ordinal))
            {
                var payload = url[(PaneNavigation.Length + "action/".Length)..];
                App.InvokeIdle(() =>
                {
                    if (detachedPanes[index] != pane) return;
                    try
                    {
                        if (JsonSerializer.Deserialize<PaneAction>(Uri.UnescapeDataString(payload)) is { } action)
                        {
                            if (index == 4 && action.Command is "click" or "change")
                            {
                                Activate();
                                browser.Focus();
                            }
                            browser.RunScriptAsync($"window.handlePaneAction({index}, {JsonSerializer.Serialize(action.Command)}, " +
                                $"{JsonSerializer.Serialize(action.Key)}, {JsonSerializer.Serialize(action.Value)}, " +
                                $"{(action.Checked ? "true" : "false")});", null);
                        }
                    }
                    catch (JsonException) { }
                });
            }
        };
        window.Closed += (_, _) =>
        {
            dragTimer?.Dispose();
            dragTimer = null;
            detachedPanes[index] = null;
            if (!closingPanes)
            {
                var state = pane.RedockOnClose || index >= 2 ? "docked" : "hidden";
                browser.RunScriptAsync($"window.clearPaneDockTarget(); window.setPaneState({index}, '{state}');", null);
            }
            App.InvokeIdle(window.Dispose);
        };
        window.Children.Add(view);
        browser.RunScriptAsync($"window.setPaneState({index}, 'floating');", null);
        try
        {
            window.Show();
            if (position != null) StartDrag(moveWindow: true, allowDock: false);
            shown = true;
        }
        catch
        {
            detachedPanes[index] = null;
            browser.RunScriptAsync($"window.setPaneState({index}, 'docked');", null);
            window.Dispose();
            throw;
        }
    }

    private void RequestPaneSnapshot(int index, DetachedPane pane)
    {
        if (detachedPanes[index] != pane || pane.RequestPending) return;
        pane.RequestPending = true;
        browser.RunScriptAsync($"window.paneSnapshot({index});", new IntPtr(PaneRequestId + index));
    }

    private sealed record PaneAction(string Command, string Key, string Value, bool Checked);

    private static string DetachedPaneHtml()
    {
        string html = TableEditorPage.Html;
        int start = html.IndexOf("<style>", StringComparison.Ordinal) + "<style>".Length;
        int end = html.IndexOf("</style>", start, StringComparison.Ordinal);
        return """
            <!doctype html><html><head><meta charset="utf-8">
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <meta http-equiv="Content-Security-Policy" content="default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'">
            <style>
            """ + html[start..end] + """
            html,body{margin:0;min-height:100%;overflow:auto}
            #explorer{padding:8px}
            #explorer > section:first-child,#explorer-details{min-height:0}
            #explorer .workspace-card{overflow:visible}
            #exam-tree{max-height:none}
            #explorer > .format-toolbar{margin:0}
            #explorer .pane-header{cursor:grab;touch-action:none;user-select:none}
            #explorer:has(> .menu-bar){min-height:100vh}
            #explorer > .menu-bar{position:relative}
            #explorer .menu-bar details{position:static}
            #explorer .menu-bar .menu-items{top:100%;left:0;right:0;max-height:470px;overflow:auto}
            </style></head><body><aside id="explorer"></aside><script>
            const root = document.getElementById('explorer');
            const route = 'https://certexam.invalid/pane/';
            let inputTimer = 0;
            let menuHeight = 90;
            function resizeMenuWindow() {
              const menu = root.querySelector('.menu-bar');
              if (!menu) return;
              const dropdown = menu.querySelector('details[open] > .menu-items');
              const height = dropdown ? Math.ceil(dropdown.offsetHeight + menu.offsetHeight + 60) : 90;
              if (height === menuHeight) return;
              menuHeight = height;
              sync();
            }
            root.addEventListener('toggle', event => {
              if (event.target.matches('.menu-bar details')) resizeMenuWindow();
            }, true);
            let dragStart = null;
            root.addEventListener('pointerdown', event => {
              const handle = event.target.closest('.pane-header, .bar-grip');
              if (!handle || event.button !== 0 || event.target.closest('button')) return;
              dragStart = {id: event.pointerId, x: event.clientX, y: event.clientY};
              handle.setPointerCapture(event.pointerId);
            });
            root.addEventListener('pointermove', event => {
              if (dragStart?.id !== event.pointerId ||
                  Math.hypot(event.clientX - dragStart.x, event.clientY - dragStart.y) < 8) return;
              dragStart = null;
              window.location.href = route + 'move';
            });
            root.addEventListener('lostpointercapture', () => { dragStart = null; });
            const sync = () => { window.location.href = route + 'sync' + (root.querySelector('.menu-bar') ? '/' + menuHeight : ''); };
            function send(command, field, value = field.value || '') {
              window.location.href = route + 'action/' + encodeURIComponent(JSON.stringify({
                Command: command, Key: field.dataset.paneKey, Value: value, Checked: !!field.checked
              }));
            }
            window.renderPane = html => {
              const focused = document.activeElement;
              const key = focused?.dataset.paneKey;
              const editing = focused?.matches('input[type="text"], input[type="search"], input[type="number"], textarea');
              const value = editing ? focused.value : null;
              const from = editing ? focused.selectionStart : null;
              const to = editing ? focused.selectionEnd : null;
              const scroll = window.scrollY;
              const treeScroll = root.querySelector('#exam-tree')?.scrollLeft ?? 0;
              const objectivesOpen = root.querySelector('#assign-objectives')?.open;
              const openMenus = new Set([...root.querySelectorAll('.menu-bar details[open] summary[data-pane-key]')]
                .map(summary => summary.dataset.paneKey));
              root.innerHTML = html;
              for (const summary of root.querySelectorAll('.menu-bar details > summary'))
                summary.parentElement.open = openMenus.has(summary.dataset.paneKey);
              const menu = root.querySelector('#explorer-menu');
              if (menu) {
                menu.style.left = Math.max(0, Math.min(parseFloat(menu.style.left), innerWidth - menu.offsetWidth)) + 'px';
                menu.style.top = Math.max(0, Math.min(parseFloat(menu.style.top), innerHeight - menu.offsetHeight)) + 'px';
              }
              if (objectivesOpen) {
                const objectives = root.querySelector('#assign-objectives');
                if (objectives) objectives.open = true;
              }
              if (key) {
                const next = root.querySelector('[data-pane-key="' + key + '"]');
                if (next) {
                  if (editing) next.value = value;
                  next.focus({preventScroll:true});
                  if (from !== null && to !== null) next.setSelectionRange(from,to);
                }
              }
              const tree = root.querySelector('#exam-tree');
              if (tree) tree.scrollLeft = treeScroll;
              window.scrollTo(0,scroll);
              resizeMenuWindow();
            };
            const contextRow = '.tree-question, #practice-set-tree summary, #exam-root';
            root.addEventListener('contextmenu', event => {
              const row = event.target.closest(contextRow);
              if (!row) return;
              event.preventDefault();
              send('context', row, event.clientX + ',' + event.clientY);
            });
            root.addEventListener('pointerdown', event => {
              const menu = root.querySelector('#explorer-menu');
              if (!menu || menu.contains(event.target) || event.button === 2) return;
              const row = root.querySelector(contextRow);
              if (row) send('dismiss', row);
            });
            root.addEventListener('click', event => {
              const field = event.target.closest('button[data-pane-key], summary[data-pane-key]');
              if (field?.matches('.menu-bar summary')) {
                for (const menu of root.querySelectorAll('.menu-bar details[open]'))
                  if (menu !== field.parentElement) menu.open = false;
                return;
              }
              for (const menu of root.querySelectorAll('.menu-bar details[open]')) menu.open = false;
              if (!field || field.closest('#assign-objectives summary')) return;
              event.preventDefault();
              send('click',field);
            });
            document.addEventListener('keydown', event => {
              if (!(event.ctrlKey || event.metaKey) || event.altKey) return;
              const key = (event.shiftKey ? 'Shift+' : '') + event.code;
              if (!['KeyN', 'KeyO', 'KeyW', 'KeyP', 'KeyS', 'Shift+KeyS', 'Shift+KeyL'].includes(key)) return;
              event.preventDefault();
              if (!event.repeat) window.location.href = route + 'shortcut/' + encodeURIComponent(key);
            });
            root.addEventListener('input', event => {
              const field = event.target;
              if (!field.matches('input[type="search"]')) return;
              clearTimeout(inputTimer);
              inputTimer = setTimeout(() => send('input',field),120);
            });
            root.addEventListener('change', event => {
              if (event.target.dataset.paneKey && !event.target.matches('[data-format="fontSize"]'))
                send('change',event.target);
            });
            root.addEventListener('keydown', event => {
              if (event.key === 'Enter' && !event.isComposing && event.target.matches('[data-format="fontSize"]')) {
                event.preventDefault();
                send('change',event.target);
              }
              if (event.key === 'Enter' && event.target.matches('input[type="search"]')) {
                event.preventDefault();
                clearTimeout(inputTimer);
                send('find',event.target);
              }
            });
            setInterval(sync,150);
            sync();
            </script></body></html>
            """;
    }
}
