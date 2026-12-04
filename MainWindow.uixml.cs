using Alternet.UI;
using HtmlAgilityPack;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace CertExam_Studios_AlterNETUI_Test;

public partial class MainWindow : Window
{
    private const long MaxDocumentBytes = 4 * 1024 * 1024;
    private const string OpenLinkPrefix = "https://certexam.invalid/open-link?url=";
    private readonly WebBrowser browser = new("about:blank") { Dock = DockStyle.Fill, HasBorder = false };
    private BetaExam? exam;
    private bool saveRecoveryAs;
    private bool editorReady;
    private bool closeApproved;
    private Action<bool>? draftCloseDecision;
    private static readonly List<MainWindow> designerWindows = new();
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<BetaExam, RecoveryPath> recoveryPaths = new();
    private sealed record RecoveryPath(string FileName);
    private sealed record AutosaveSettings(bool Enabled, int Minutes);
    private static string AutosaveDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CertExamStudio", "DesignerBeta", "Recovery");
    private static string AutosaveSettingsPath => Path.Combine(Path.GetDirectoryName(AutosaveDirectory)!, "autosave.json");
    private static BetaExam.PracticeSetClip? copiedPracticeSet;

    public MainWindow()
    {
        InitializeComponent();
        Closing += (_, args) =>
        {
            if (closeApproved || !editorReady) return;
            args.Cancel = true;
            App.InvokeIdle(() => RequestDraftClose(approved => { if (approved) CloseApproved(); }));
        };
        InitializeDetachedPanes();
        designerWindows.Add(this);
        Closed += (_, _) => designerWindows.Remove(this);
        Title = "CertExam Studio";
        Width = 1080;
        Height = 780;
        Layout = LayoutStyle.Dock;

        bool initialized = false;
        bool loadingDocument = false;
        browser.Loaded += (_, _) =>
        {
            if (initialized) return;
            initialized = true;
            App.InvokeIdle(() =>
            {
                loadingDocument = true;
                var (width, height) = ReadPaneLayout();
                string layout = $"restorePaneSizes({width}, {height});";
                var autosave = ReadAutosaveSettings();
                string autosaveScript = $"configureAutosave({(autosave.Enabled ? "true" : "false")}, {autosave.Minutes});";
                string html = TableEditorPage.Html.Replace("restorePaneSizes(0, 0);", layout)
                    .Replace("configureAutosave(false, 5);", autosaveScript)
                    .Replace("</script>", $"window.showRecentExams({JsonSerializer.Serialize(ReadRecentExams())});</script>");
                browser.NavigateToString(html, "about:blank");
            });
        };
        browser.Navigating += (_, args) =>
        {
            string url = args.Url?.ToString() ?? "";
            if (url == "about:blank") return;
            if (loadingDocument && url.StartsWith("data:text/html", StringComparison.OrdinalIgnoreCase))
            {
                loadingDocument = false;
                return;
            }
            args.Cancel = true;
            if (HandlePaneNavigation(url)) return;
            const string panePrefix = "https://certexam.invalid/pane-layout/";
            if (url.StartsWith(panePrefix, StringComparison.Ordinal))
            {
                SavePaneLayout(url[panePrefix.Length..]);
                return;
            }
            if (url == "https://certexam.invalid/open") App.InvokeIdle(() => Run(OpenDocument));
            if (url == "https://certexam.invalid/new-window") App.InvokeIdle(() => Run(() => new MainWindow().Show()));
            if (url == "https://certexam.invalid/open-exam") App.InvokeIdle(() => Run(() => OpenExam()));
            const string recentPrefix = "https://certexam.invalid/recent-exam/";
            if (url.StartsWith(recentPrefix, StringComparison.Ordinal))
                App.InvokeIdle(() => Run(() => OpenRecentExam(Uri.UnescapeDataString(url[recentPrefix.Length..]))));
            if (url == "https://certexam.invalid/save-exam") App.InvokeIdle(() => Run(() => SaveExam()));
            if (url == "https://certexam.invalid/save-exam-as") App.InvokeIdle(() => Run(() => SaveExam(saveAs: true)));
            if (url == "https://certexam.invalid/autosave") App.InvokeIdle(AutosaveExam);
            if (url == "https://certexam.invalid/open-recovery") App.InvokeIdle(() => Run(() => OpenExam(AutosaveDirectory)));
            const string autosavePrefix = "https://certexam.invalid/autosave-settings/";
            if (url.StartsWith(autosavePrefix, StringComparison.Ordinal))
                App.InvokeIdle(() => Run(() => SaveAutosaveSettings(url[autosavePrefix.Length..])));
            if (url == "https://certexam.invalid/print-exam") App.InvokeIdle(() => Run(PrintExam));
            if (url == "https://certexam.invalid/import-pbqs") App.InvokeIdle(() => Run(ImportPerformanceQuestions));
            if (url == "https://certexam.invalid/new-exam") App.InvokeIdle(() => Run(NewExam));
            if (url == "https://certexam.invalid/close-exam")
                App.InvokeIdle(() => RequestDraftClose(approved => { if (approved) CloseExam(); }));
            const string titlePrefix = "https://certexam.invalid/draft-title/";
            if (url.StartsWith(titlePrefix, StringComparison.Ordinal))
            {
                editorReady = true;
                Title = Uri.UnescapeDataString(url[titlePrefix.Length..]);
                return;
            }
            if (url == "https://certexam.invalid/draft-close/approve") App.InvokeIdle(() => FinishDraftClose(true));
            if (url == "https://certexam.invalid/draft-close/cancel") App.InvokeIdle(() => FinishDraftClose(false));
            if (url == "https://certexam.invalid/save-before-close")
                App.InvokeIdle(() => SaveBeforeClose(completed => SaveExam(completed: completed)));
            if (url == "https://certexam.invalid/draft-close/save-html")
                App.InvokeIdle(() => SaveBeforeClose(completed => SaveDocument(completed)));
            if (url == "https://certexam.invalid/exit") App.InvokeIdle(ExitDesigner);
            if (url == "https://certexam.invalid/add-practice-set") App.InvokeIdle(() => Run(AddPracticeSet));
            const string casePrefix = "https://certexam.invalid/case/";
            if (url.StartsWith(casePrefix, StringComparison.Ordinal))
                App.InvokeIdle(() => Run(() => EditCaseStudy(url[casePrefix.Length..])));
            if (url == "https://certexam.invalid/add-question/single") App.InvokeIdle(() => Run(() => AddQuestion(false)));
            if (url == "https://certexam.invalid/add-question/select-place")
                App.InvokeIdle(() => Run(() => AddQuestion(false, selectPlace: true)));
            if (url == "https://certexam.invalid/add-question/hotspot")
                App.InvokeIdle(() => Run(() => AddQuestion(false, hotspot: true)));
            if (url == "https://certexam.invalid/add-question/multiple") App.InvokeIdle(() => Run(() => AddQuestion(true)));
            const string organizePrefix = "https://certexam.invalid/organize/";
            if (url.StartsWith(organizePrefix, StringComparison.Ordinal))
                App.InvokeIdle(() => Run(() => OrganizeExam(url[organizePrefix.Length..])));
            const string questionPrefix = "https://certexam.invalid/exam-question/";
            if (url.StartsWith(questionPrefix, StringComparison.Ordinal) &&
                int.TryParse(url.AsSpan(questionPrefix.Length), out int questionNumber))
                App.InvokeIdle(() => Run(() => NavigateExam(questionNumber - 1)));
            if (url == "https://certexam.invalid/save") App.InvokeIdle(() => Run(() => SaveDocument()));
            if (url.StartsWith(OpenLinkPrefix, StringComparison.Ordinal))
                App.InvokeIdle(() => Run(() => OpenWebLink(url[OpenLinkPrefix.Length..])));
            if (url == "https://certexam.invalid/paste") App.InvokeIdle(() => Run(PasteFormatted));
            if (url == "https://certexam.invalid/paste-plain") App.InvokeIdle(() => Run(() =>
            {
                if (Clipboard.GetText() is { Length: > 0 } text)
                    browser.RunScriptAsync($"window.pasteEditorText({JsonSerializer.Serialize(text)});", null);
            }));
        };
        Children.Add(browser);
    }

    private static string PaneLayoutPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CertExamStudio", "DesignerBeta", "pane-layout.json");

    private static bool ValidPaneSize(int size) => size is >= 0 and <= 10000;

    private static (int Width, int Height) ReadPaneLayout()
    {
        try
        {
            if (File.Exists(PaneLayoutPath) &&
                JsonSerializer.Deserialize<int[]>(File.ReadAllText(PaneLayoutPath)) is [int width, int height] &&
                ValidPaneSize(width) && ValidPaneSize(height))
                return (width, height);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { }
        return (0, 0);
    }

    private static void SavePaneLayout(string address)
    {
        if (address.Split('/') is not [string horizontal, string vertical] ||
            !int.TryParse(horizontal, out int width) || !int.TryParse(vertical, out int height) ||
            !ValidPaneSize(width) || !ValidPaneSize(height)) return;
        try
        {
            string path = PaneLayoutPath;
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(new[] { width, height }));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
    }

    private static void OpenWebLink(string address)
    {
        if (!Uri.TryCreate(Uri.UnescapeDataString(address), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
            return;

        using var process = Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
    }

    private void PasteFormatted()
    {
        string? html = Clipboard.GetData(DataFormats.Html) switch
        {
            string text => text,
            byte[] bytes => System.Text.Encoding.UTF8.GetString(bytes),
            _ => null
        };
        if (string.IsNullOrWhiteSpace(html) && OperatingSystem.IsWindows())
            html = WindowsHtmlClipboard.Read();
        if (string.IsNullOrWhiteSpace(html))
        {
            browser.Paste();
            return;
        }

        // Windows CF_HTML can prefix the markup with offsets and a source URL.
        html = html.Trim('\uFEFF', '\0', '\r', '\n', ' ');
        if (html.StartsWith("Version:", StringComparison.OrdinalIgnoreCase))
        {
            int markup = html.IndexOf('<');
            if (markup >= 0) html = html[markup..];
            else
            {
                browser.Paste();
                return;
            }
        }
        browser.RunScriptAsync($"window.pasteEditorHtml({JsonSerializer.Serialize(html)}, {JsonSerializer.Serialize(Clipboard.GetText())});", null);
    }

    private void CloseExam()
    {
        if (exam == null) return;
        exam = null;
        browser.RunScriptAsync("window.closeExam();", null);
    }

    private void RequestDraftClose(Action<bool> decision)
    {
        if (draftCloseDecision != null)
        {
            decision(false);
            return;
        }
        if (!editorReady)
        {
            decision(true);
            return;
        }
        draftCloseDecision = decision;
        Activate();
        browser.RunScriptAsync("window.requestDraftClose();", null);
    }

    private void FinishDraftClose(bool approved)
    {
        var decision = draftCloseDecision;
        draftCloseDecision = null;
        decision?.Invoke(approved);
    }

    private void SaveBeforeClose(Action<Action<bool>> save)
    {
        if (draftCloseDecision == null) return;
        Run(() =>
        {
            try { save(FinishDraftClose); }
            catch
            {
                FinishDraftClose(false);
                throw;
            }
        });
    }

    private void CloseApproved()
    {
        closeApproved = true;
        Close();
    }

    private void ExitDesigner()
    {
        var windows = designerWindows.Where(window => window != this).Prepend(this).ToArray();
        void CheckWindow(int index)
        {
            if (index == windows.Length)
            {
                foreach (var window in windows.Reverse()) window.CloseApproved();
                return;
            }
            windows[index].RequestDraftClose(approved => { if (approved) CheckWindow(index + 1); });
        }
        CheckWindow(0);
    }

    private void NewExam()
    {
        var created = BetaExam.Create();
        ShowExamQuestion(created, -1, newExam: true, created: true);
        exam = created;
        saveRecoveryAs = false;
    }

    private void AddQuestion(bool multiple, bool hotspot = false, bool selectPlace = false)
    {
        if (exam is not { } current) return;
        string? practiceSet = CaptureExamQuestion(current);
        int index = current.AddQuestion(multiple, practiceSet ?? current.PracticeSetId, hotspot: hotspot, selectPlace: selectPlace);
        ShowExamQuestion(current, index, refreshWorkspace: true);
    }

    private void EditCaseStudy(string action)
    {
        if (exam is not { } current) return;
        string? setId = CaptureExamQuestion(current);
        if (action == "create")
        {
            ShowExamQuestion(current, current.Index, refreshWorkspace: true, selectedCaseStudy: current.AddCaseStudy());
            return;
        }
        var parts = action.Split('/');
        if (parts.Length < 2) return;
        string id = Uri.UnescapeDataString(parts[1]);
        if (parts[0] == "link")
        {
            current.SetQuestionCaseStudy(id.Length == 0 ? null : id, setId);
            ShowExamQuestion(current, current.Index, refreshWorkspace: true);
            return;
        }
        if (current.FindCaseStudy(id) == null) return;
        switch (parts[0])
        {
            case "select":
                ShowExamQuestion(current, current.Index, refreshWorkspace: true, selectedCaseStudy: id);
                break;
            case "add-single":
            case "add-multiple":
            case "add-hotspot":
            case "add-select-place":
                int index = current.AddQuestion(parts[0] == "add-multiple", null, id,
                    hotspot: parts[0] == "add-hotspot", selectPlace: parts[0] == "add-select-place");
                ShowExamQuestion(current, index, refreshWorkspace: true);
                break;
            case "delete":
                int remaining = current.DeleteCaseStudy(id);
                ShowExamQuestion(current, remaining, refreshWorkspace: true);
                break;
            case "remove-exhibit" when parts.Length == 3 && int.TryParse(parts[2], out int exhibit):
                current.RemoveCaseExhibit(id, exhibit);
                ShowExamQuestion(current, current.Index, refreshWorkspace: true, selectedCaseStudy: id);
                break;
            case "attach":
                var dialog = new OpenFileDialog { Filter = "Exhibits (*.txt;*.log;*.csv;*.json;*.xml;*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.pdf)|*.txt;*.log;*.csv;*.json;*.xml;*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.pdf|All files (*.*)|*.*" };
                dialog.ShowAsync(this, accepted => App.InvokeIdle(() =>
                {
                    using (dialog)
                    {
                        if (!accepted || exam != current || dialog.FileName is not { Length: > 0 } path) return;
                        Run(() =>
                        {
                            current.AttachCaseExhibit(id, path);
                            ShowExamQuestion(current, current.Index, refreshWorkspace: true, selectedCaseStudy: id);
                        });
                    }
                }));
                break;
        }
    }

    private void ImportPerformanceQuestions()
    {
        if (exam is not { } current) return;
        CaptureExamQuestion(current);
        var dialog = new OpenFileDialog { Filter = "CertExam Studio Exam (*.cesx)|*.cesx" };
        dialog.ShowAsync(this, accepted => App.InvokeIdle(() =>
        {
            using (dialog)
            {
                if (!accepted || exam != current || dialog.FileName is not { Length: > 0 } path) return;
                Run(() =>
                {
                    var (clip, caseStudyQuestions) = BetaExam.Open(path).CopyPerformanceQuestions();
                    string caseMessage = caseStudyQuestions > 0
                        ? $" {caseStudyQuestions} case-study PBQ(s) remain in the source exam."
                        : "";
                    if (clip == null)
                    {
                        MessageBox.Show("This exam has no standalone PBQs to import." + caseMessage, "Import PBQs");
                        return;
                    }
                    int first = current.Count;
                    var added = current.PastePracticeSet(clip);
                    ShowExamQuestion(current, first, refreshWorkspace: true, addedPracticeSet: added);
                    string message = $"Imported {clip.Questions.Length} PBQ(s) into {added.Title}." + caseMessage;
                    browser.RunScriptAsync($"window.showImportResult({JsonSerializer.Serialize(message)});", null);
                });
            }
        }));
    }

    private void AddPracticeSet()
    {
        if (exam is not { } current) return;
        CaptureExamQuestion(current);
        var added = current.AddPracticeSet();
        ShowExamQuestion(current, current.Index, refreshWorkspace: true, addedPracticeSet: added);
    }

    private void OrganizeExam(string action)
    {
        if (exam is not { } current) return;
        string? setId = CaptureExamQuestion(current);
        if (action == "copy-set")
        {
            if (current.CopyPracticeSet(setId) is { } clip)
            {
                copiedPracticeSet = clip;
                browser.RunScriptAsync("window.practiceSetCopied();", null);
            }
            return;
        }
        if (action == "paste-set")
        {
            if (copiedPracticeSet == null) throw new InvalidOperationException("Copy a practice set from an open exam first.");
            var added = current.PastePracticeSet(copiedPracticeSet);
            ShowExamQuestion(current, current.Index, refreshWorkspace: true, addedPracticeSet: added);
            return;
        }

        var reorder = action.Split('/');
        if (reorder.Length == 4 && reorder[0] == "reorder" &&
            int.TryParse(reorder[1], out int source) && int.TryParse(reorder[2], out int target) &&
            reorder[3] is "before" or "after")
        {
            int reordered = current.ReorderQuestion(source - 1, target - 1, reorder[3] == "after");
            ShowExamQuestion(current, reordered, refreshWorkspace: true);
            return;
        }

        int originalIndex = current.Index;
        var parts = action.Split('/');
        if (parts.Length > 2) return;
        if (parts.Length == 2)
        {
            if (!int.TryParse(parts[1], out int number) || number < 1 || number > current.Count) return;
            current.Index = number - 1;
        }
        int index = current.Index;
        try
        {
            switch (parts[0])
            {
                case "copy":
                    if (current.CopyQuestion()) browser.RunScriptAsync("window.questionCopied();", null);
                    return;
                case "paste": index = current.PasteQuestion(setId); break;
                case "delete-question": index = current.DeleteQuestion(); break;
                case "delete-set": index = current.DeletePracticeSet(setId); break;
                case "up": index = current.MoveQuestion(-1); break;
                case "down": index = current.MoveQuestion(1); break;
                default: return;
            }
        }
        finally
        {
            current.Index = originalIndex;
        }
        ShowExamQuestion(current, index, refreshWorkspace: true);
    }

    private static AutosaveSettings ReadAutosaveSettings()
    {
        try
        {
            if (File.Exists(AutosaveSettingsPath) &&
                JsonSerializer.Deserialize<AutosaveSettings>(File.ReadAllText(AutosaveSettingsPath)) is { } saved)
                return saved with { Minutes = Math.Clamp(saved.Minutes, 1, 30) };
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { }
        return new AutosaveSettings(false, 5);
    }

    private static void SaveAutosaveSettings(string value)
    {
        if (value.Split('/') is not [string enabled, string interval] ||
            !int.TryParse(interval, out int minutes) || minutes is < 1 or > 30) return;
        Directory.CreateDirectory(AutosaveDirectory);
        File.WriteAllText(AutosaveSettingsPath, JsonSerializer.Serialize(new AutosaveSettings(enabled == "1", minutes)));
    }

    private void AutosaveExam()
    {
        if (exam is not { } current) return;
        try
        {
            CaptureExamQuestion(current);
            Directory.CreateDirectory(AutosaveDirectory);
            var recovery = recoveryPaths.GetValue(current, draft =>
            {
                string title = string.Join("_", draft.Title.Split(Path.GetInvalidFileNameChars())).TrimEnd(' ', '.');
                if (title.Length > 80) title = title[..80];
                return new RecoveryPath(Path.Combine(AutosaveDirectory, $"{title} - {Guid.NewGuid():N}.cesx"));
            });
            current.SaveRecoveryCopy(recovery.FileName);
            browser.RunScriptAsync("window.examAutosaved();", null);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException
            or Microsoft.Data.Sqlite.SqliteException or JsonException or ArgumentException)
        {
            browser.RunScriptAsync("window.examAutosaved(" + JsonSerializer.Serialize(error.Message) + ");", null);
        }
    }

    private void OpenExam(string? initialDirectory = null)
    {
        var dialog = new OpenFileDialog { Filter = "CertExam Studio Exam (*.cesx)|*.cesx" };
        if (initialDirectory != null)
        {
            Directory.CreateDirectory(initialDirectory);
            var copies = new DirectoryInfo(initialDirectory).GetFiles("*.cesx");
            if (copies.Length == 0)
            {
                dialog.Dispose();
                MessageBox.Show("There are no Auto Save recovery copies yet.", "CertExam Studio Designer");
                return;
            }
            var latest = copies[0];
            foreach (var copy in copies)
                if (copy.LastWriteTimeUtc > latest.LastWriteTimeUtc) latest = copy;
            dialog.FileName = latest.FullName;
        }
        dialog.ShowAsync(this, accepted => App.InvokeIdle(() =>
        {
            using (dialog)
            {
                if (!accepted || dialog.FileName is not { Length: > 0 } path) return;
                Run(() => LoadExam(path, remember: initialDirectory == null));
            }
        }));
    }

    private void NavigateExam(int index)
    {
        if (exam == null || index < 0 || index >= exam.Count || index == exam.Index) return;
        CaptureExamQuestion(exam);
        ShowExamQuestion(exam, index);
    }

    private void ShowExamQuestion(BetaExam current, int index, bool newExam = false, bool refreshWorkspace = false,
        (string Id, string Title)? addedPracticeSet = null, string? selectedCaseStudy = null, bool created = false)
    {
        int previous = current.Index;
        current.Index = index;
        try
        {
            var content = index >= 0 ? current.GetContent() : (Question: "", Explanation: "");
            string data = JsonSerializer.Serialize(new
            {
                title = current.Title,
                number = index + 1,
                count = current.Count,
                newExam,
                created,
                workspace = newExam || refreshWorkspace ? current.Workspace() : null,
                choices = current.Choices(),
                hotspot = current.Hotspot(),
                selectPlace = current.SelectPlace(),
                canPaste = current.HasCopiedQuestion,
                addedSetId = addedPracticeSet?.Id,
                addedSetTitle = addedPracticeSet?.Title,
                caseStudy = current.IsCaseStudy,
                caseStudyId = current.CaseStudyId,
                selectedCaseStudy,
                answerType = current.CurrentAnswerType(),
                html = BuildDocument(content.Question, content.Explanation)
            });
            browser.RunScriptAsync($"window.showExamQuestion({data});", null);
        }
        catch
        {
            current.Index = previous;
            throw;
        }
    }

    private string? CaptureExamQuestion(BetaExam current)
    {
        var page = new HtmlDocument();
        page.LoadHtml(browser.PageSource ?? "");
        if (page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-question-number", 0) != current.Index + 1)
            throw new IOException("Wait for the question to finish loading, then try again.");
        string? ReadChanged(string id)
        {
            var field = page.GetElementbyId(id);
            return field?.GetAttributeValue("data-exam-changed", "") == "true" ? field.InnerHtml : null;
        }
        string? question = ReadChanged("document");
        string? explanation = ReadChanged("explanation");
        if (System.Text.Encoding.UTF8.GetByteCount(question ?? "") +
            System.Text.Encoding.UTF8.GetByteCount(explanation ?? "") > MaxDocumentBytes)
            throw new IOException("This question exceeds the 4 MB edit limit. Reduce the size of its images before saving.");
        if (current.Index >= 0) current.Remember(question, explanation);
        var answers = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-exam-answers", "");
        if (!string.IsNullOrEmpty(answers) &&
            JsonSerializer.Deserialize<ChoiceDraft>(HtmlEntity.DeEntitize(answers)) is { Choices: { } choices, Correct: { } correct } draft)
            current.UpdateChoices(choices, correct, draft.Multiple, draft.Shuffle, draft.Complexity, draft.Objectives ?? [], draft.PreserveRich ?? []);
        var hotspot = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-hotspot-draft", "");
        if (!string.IsNullOrEmpty(hotspot) &&
            System.Text.Json.Nodes.JsonNode.Parse(HtmlEntity.DeEntitize(hotspot)) is System.Text.Json.Nodes.JsonObject hotspotDraft)
            current.UpdateHotspot(hotspotDraft);
        var placement = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-placement-draft", "");
        if (!string.IsNullOrEmpty(placement) &&
            System.Text.Json.Nodes.JsonNode.Parse(HtmlEntity.DeEntitize(placement)) is System.Text.Json.Nodes.JsonObject placementDraft)
            current.UpdateSelectPlace(placementDraft);
        var properties = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-exam-properties", "");
        if (!string.IsNullOrEmpty(properties) &&
            System.Text.Json.Nodes.JsonNode.Parse(HtmlEntity.DeEntitize(properties)) is System.Text.Json.Nodes.JsonObject values)
            current.UpdateProperties(values);
        var catalog = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-exam-catalog", "");
        if (!string.IsNullOrEmpty(catalog) &&
            System.Text.Json.Nodes.JsonNode.Parse(HtmlEntity.DeEntitize(catalog)) is System.Text.Json.Nodes.JsonObject entries)
            current.UpdateCatalog(entries);
        var caseDraft = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-case-draft", "");
        if (!string.IsNullOrEmpty(caseDraft) &&
            JsonSerializer.Deserialize<CaseDraft>(HtmlEntity.DeEntitize(caseDraft)) is { } draftCase)
            current.UpdateCaseStudy(draftCase.Id, draftCase.Title, draftCase.Scenario);
        return page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-practice-set", null);
    }

    private sealed record CaseDraft(string Id, string Title, string Scenario);

    private sealed record ChoiceDraft(string[] Choices, int[] Correct, bool Multiple, bool Shuffle, int Complexity, string[] Objectives, bool[] PreserveRich);

    private void PrintExam()
    {
        if (exam is not { Count: > 0 } current) return;
        CaptureExamQuestion(current);
        var page = new HtmlDocument();
        page.LoadHtml(browser.PageSource ?? "");
        var value = page.GetElementbyId("exam-navigation")?.GetAttributeValue("data-print-options", "");
        if (string.IsNullOrEmpty(value) ||
            JsonSerializer.Deserialize<ExamPrintOptions>(HtmlEntity.DeEntitize(value)) is not { } options)
            throw new IOException("Choose the exam print options and try again.");

        string jobName = current.PrintJobName(options);
        string safeName = string.Join("_", jobName.Split(Path.GetInvalidFileNameChars()));
        if (safeName.Length > 120) safeName = safeName[..120];
        string html = current.BuildPrintDocument(options);
        var directory = Directory.CreateTempSubdirectory("CertExam-Print-");
        string path = Path.Combine(directory.FullName, safeName + ".html");
        File.WriteAllText(path, html);
        var documentUri = new Uri(path);
        var dialog = new Window { Title = "Print / Export PDF — " + jobName, Width = 900, Height = 700, Layout = LayoutStyle.Dock };
        var viewer = new WebBrowser("about:blank") { Dock = DockStyle.Fill, HasBorder = false, ContextMenuEnabled = false };
        bool started = false;
        bool IsPrintDocument(string? url) => Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri == documentUri;
        viewer.Navigating += (_, args) =>
        {
            if (args.Url == "https://certexam.invalid/native-print")
            {
                args.Cancel = true;
                App.InvokeIdle(() => Run(viewer.Print));
                return;
            }
            if (args.Url != "about:blank" && !IsPrintDocument(args.Url))
                args.Cancel = true;
        };
        viewer.Loaded += (_, args) =>
        {
            if (!started)
            {
                started = true;
                App.InvokeIdle(() => viewer.Navigate(documentUri));
            }
        };
        dialog.Children.Add(viewer);
        dialog.ShowDialogAsync(this, _ => App.InvokeIdle(() =>
        {
            dialog.Dispose();
            try { File.Delete(path); directory.Delete(); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }));
    }

    private static string RecentExamsPath => Path.Combine(Path.GetDirectoryName(PaneLayoutPath)!, "recent-exams.json");
    private static StringComparer RecentPathComparer => OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    private static string[] ReadRecentExams()
    {
        try
        {
            if (File.Exists(RecentExamsPath))
                return JsonSerializer.Deserialize<string[]>(File.ReadAllText(RecentExamsPath))?
                    .Where(path => !string.IsNullOrWhiteSpace(path) && Path.IsPathFullyQualified(path) &&
                        string.Equals(Path.GetExtension(path), ".cesx", StringComparison.OrdinalIgnoreCase))
                    .Distinct(RecentPathComparer).Take(8).ToArray() ?? [];
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { }
        return [];
    }

    private static void RememberExam(string path)
    {
        if (!string.Equals(Path.GetExtension(path), ".cesx", StringComparison.OrdinalIgnoreCase)) return;
        string[] paths = ReadRecentExams().Prepend(Path.GetFullPath(path)).Distinct(RecentPathComparer).Take(8).ToArray();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RecentExamsPath)!);
            File.WriteAllText(RecentExamsPath, JsonSerializer.Serialize(paths));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        string script = $"window.showRecentExams({JsonSerializer.Serialize(paths)});";
        foreach (var window in designerWindows)
            window.browser.RunScriptAsync(script, null);
    }

    private void OpenRecentExam(string path)
    {
        if (ReadRecentExams().Contains(path, RecentPathComparer)) LoadExam(path, remember: true);
    }

    private void LoadExam(string path, bool remember)
    {
        var opened = BetaExam.Open(path);
        ShowExamQuestion(opened, opened.Count > 0 ? 0 : -1, newExam: true);
        exam = opened;
        saveRecoveryAs = !remember;
        if (remember) RememberExam(path);
    }

    private void SaveExam(bool saveAs = false, Action<bool>? completed = null)
    {
        if (exam is not { } current)
        {
            completed?.Invoke(false);
            return;
        }
        CaptureExamQuestion(current);

        void Write(string path)
        {
            current.Save(path);
            saveRecoveryAs = false;
            RememberExam(path);
            browser.RunScriptAsync($"window.examSaved({(completed != null ? "true" : "false")});", null);
        }

        if (!saveAs && !saveRecoveryAs && current.SourcePath is { } source)
        {
            Write(source);
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "CertExam Studio Exam (*.cesx)|*.cesx",
            FileName = current.SourcePath == null ? "New Exam.cesx" : Path.GetFileName(current.SourcePath)
        };
        dialog.ShowAsync(this, accepted => App.InvokeIdle(() =>
        {
            using (dialog)
            {
                bool saved = false;
                try
                {
                    if (!accepted || dialog.FileName is not { Length: > 0 } path) return;
                    Run(() =>
                    {
                        Write(path);
                        saved = true;
                    });
                }
                finally
                {
                    if (!saved) completed?.Invoke(false);
                }
            }
        }));
    }

    private void OpenDocument()
    {
        var dialog = new OpenFileDialog { Filter = "HTML (*.html;*.htm)|*.html;*.htm" };
        dialog.ShowAsync(this, accepted => App.InvokeIdle(() =>
        {
            using (dialog)
            {
                if (!accepted || dialog.FileName is not { Length: > 0 } path) return;
                Run(() =>
                {
                    if (new FileInfo(path).Length > MaxDocumentBytes)
                        throw new IOException("Choose an HTML file no larger than 4 MB.");
                    browser.RunScriptAsync($"window.openStandaloneDocument({JsonSerializer.Serialize(File.ReadAllText(path))});", null);
                    exam = null;
                });
            }
        }));
    }

    private void SaveDocument(Action<bool>? completed = null)
    {
        var page = new HtmlDocument();
        page.LoadHtml(browser.PageSource ?? "");
        var question = page.GetElementbyId("document");
        var explanation = page.GetElementbyId("explanation");
        if (question == null || explanation == null) throw new IOException("The editor is still loading.");
        string html = BuildDocument(question.InnerHtml, explanation.InnerHtml);
        if (System.Text.Encoding.UTF8.GetByteCount(html) > MaxDocumentBytes)
            throw new IOException("This draft exceeds the 4 MB limit. Reduce the size of its images before saving.");
        var dialog = new SaveFileDialog { Filter = "HTML (*.html)|*.html", FileName = "exam-question.html" };
        dialog.ShowAsync(this, accepted => App.InvokeIdle(() =>
        {
            using (dialog)
            {
                bool saved = false;
                try
                {
                    if (!accepted || dialog.FileName is not { Length: > 0 } path) return;
                    Run(() =>
                    {
                        File.WriteAllText(path, html);
                        browser.RunScriptAsync("window.documentSaved();", null);
                        saved = true;
                    });
                }
                finally
                {
                    completed?.Invoke(saved);
                }
            }
        }));
    }

    private static string BuildDocument(string question, string explanation) =>
        "<!doctype html><html lang='en'><head><meta charset='utf-8'>" +
        "<meta http-equiv='Content-Security-Policy' content=\"default-src 'none'; style-src 'unsafe-inline'; img-src data:\">" +
        "<title>CertExam Studio Question Draft</title><style>body{font:16px 'Segoe UI',sans-serif;margin:24px}" +
        "table{border-collapse:collapse;max-width:100%}td,th{padding:4px 8px}img{max-width:100%;height:auto}</style>" +
        "</head><body><h1>Question</h1><section id='certexam-question'>" + question +
        "</section><h2>Explanation</h2><section id='certexam-explanation'>" + explanation + "</section></body></html>";

    private static void Run(Action action)
    {
        try { action(); }
        catch (Exception error) { MessageBox.Show(error.Message, "CertExam Studio Designer"); }
    }
}
