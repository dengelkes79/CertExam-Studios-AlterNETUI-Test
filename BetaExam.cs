using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;

namespace CertExam_Studios_AlterNETUI_Test;

internal sealed class BetaExam
{
    private readonly JsonObject document;
    private readonly JsonArray questions;
    private readonly Dictionary<int, (string? Question, string? Explanation)> pending = new();

    internal string? SourcePath { get; }
    internal string Title => document["Title"]?.GetValue<string>() ?? "Untitled Exam";
    internal int Count => questions.Count;
    internal bool IsCaseStudy => Index >= 0 && !string.IsNullOrEmpty(questions[Index]?["CaseStudyId"]?.GetValue<string>());
    internal int Index { get; set; }
    internal string? PracticeSetId => Index >= 0 ? questions[Index]?["PracticeSetId"]?.GetValue<string>() : null;

    private static readonly string[] PropertyKeys = ["Name", "Title", "Number", "Version", "PassingScore", "TimeLimit", "Description"];

    internal object Workspace() => new
    {
        properties = PropertyKeys.ToDictionary(key => key, key => document[key]?.GetValue<string>() ?? ""),
        showDescription = document["ShowDescription"]?.GetValue<bool>() ?? false,
        template = document["ExamTemplate"]?.GetValue<string>() ?? "automatic",
        sets = document["PracticeSets"],
        sections = document["Sections"],
        objectives = document["Objectives"],
        questions = questions.Select(question => new
        {
            name = question?["Name"]?.GetValue<string>(),
            set = question?["PracticeSetId"]?.GetValue<string>(),
            objectives = question?["ObjectiveIds"]
        }).ToArray()
    };

    internal void UpdateProperties(JsonObject properties)
    {
        foreach (string key in PropertyKeys)
            if (properties[key] is JsonValue value && value.TryGetValue<string>(out string? text))
                document[key] = text;
        if (properties["ExamTemplate"] is JsonValue template && template.TryGetValue<string>(out var style) &&
            style is "automatic" or "general" or "comptia" or "microsoft")
            document["ExamTemplate"] = style;
        if (properties["ShowDescription"] is JsonValue option && option.TryGetValue<bool>(out bool show))
            document["ShowDescription"] = show;
    }

    internal void UpdateCatalog(JsonObject catalog)
    {
        if (catalog["sections"] is not JsonArray sections || catalog["objectives"] is not JsonArray objectives)
            return;
        var retained = objectives.Select(item => item?["Id"]?.GetValue<string>()).ToHashSet();
        var deleted = (document["Objectives"] as JsonArray ?? new JsonArray())
            .Select(item => item?["Id"]?.GetValue<string>()).Where(id => id != null && !retained.Contains(id)).ToHashSet();
        if (deleted.Count > 0)
        {
            foreach (var item in questions)
            {
                if (item?["ObjectiveIds"] is not JsonArray ids) continue;
                for (int i = ids.Count - 1; i >= 0; i--)
                    if (deleted.Contains(ids[i]?.GetValue<string>())) ids.RemoveAt(i);
            }
        }
        document["Sections"] = sections.DeepClone();
        document["Objectives"] = objectives.DeepClone();
    }

    private BetaExam(string? path, JsonObject document, JsonArray questions)
    {
        SourcePath = path;
        this.document = document;
        this.questions = questions;
    }

    private readonly HashSet<int> authored = new();
    private static readonly string[] SpecializedTypes = ["IsSelectPlace", "IsDropdown", "IsNetworkTopology",
        "IsCommandLine", "IsFreeText", "IsMatrix", "IsSequencing", "IsHotArea"];

    internal static BetaExam Create()
    {
        var list = new JsonArray();
        var doc = new JsonObject
        {
            ["SchemaVersion"] = 5, ["Name"] = "Exam1", ["Title"] = "Untitled Exam",
            ["Number"] = "", ["Version"] = "1.0", ["PassingScore"] = "800", ["TimeLimit"] = "120",
            ["ShowDescription"] = false, ["Description"] = "", ["Questions"] = list,
            ["PracticeSets"] = new JsonArray(new JsonObject { ["Id"] = Guid.NewGuid().ToString("N"), ["Title"] = "Practice Set 1" }),
            ["Sections"] = new JsonArray(), ["Objectives"] = new JsonArray(), ["CaseStudies"] = new JsonArray()
        };
        return new BetaExam(null, doc, list);
    }

    internal (string Id, string Title) AddPracticeSet()
    {
        var sets = document["PracticeSets"] as JsonArray;
        if (sets == null)
        {
            sets = new JsonArray();
            document["PracticeSets"] = sets;
        }
        var titles = sets.Select(set => set?["Title"]?.GetValue<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        int index = 0;
        string title;
        do
        {
            index++;
            title = index <= 26 ? $"Exam {(char)('A' + index - 1)}" : $"Exam {index}";
        } while (titles.Contains(title));

        string id = Guid.NewGuid().ToString("N");
        sets.Add(new JsonObject { ["Id"] = id, ["Title"] = title });
        return (id, title);
    }

    internal int AddQuestion(bool multiple, string? setId)
    {
        var sets = document["PracticeSets"] as JsonArray;
        if (sets != null && !sets.Any(set => set?["Id"]?.GetValue<string>() == setId))
            setId = sets.FirstOrDefault()?["Id"]?.GetValue<string>();
        questions.Add(new JsonObject
        {
            ["Name"] = $"Question {Count + 1}", ["PracticeSetId"] = setId, ["ObjectiveIds"] = new JsonArray(),
            ["Stem"] = "", ["Explanation"] = "", ["Choices"] = new JsonArray("", "", "", ""),
            ["Correct"] = new JsonArray(), ["MultipleSelect"] = multiple, ["Shuffle"] = true, ["Exhibits"] = new JsonArray()
        });
        authored.Add(Count - 1);
        return Count - 1;
    }

    private bool IsChoiceQuestion(int index)
    {
        var item = questions[index]!.AsObject();
        return item["Choices"] is JsonArray && item["LogAnalysis"] is not JsonObject &&
            !SpecializedTypes.Any(key => item[key]?.GetValue<bool>() == true);
    }

    internal string? CurrentAnswerType()
    {
        if (Index < 0) return null;
        var item = questions[Index]!.AsObject();
        if (IsChoiceQuestion(Index))
            return item["MultipleSelect"]?.GetValue<bool>() == true ? "Multiple select" : "Single select";
        if (item["LogAnalysis"] is JsonObject) return "Log analysis";
        foreach (var (key, name) in new (string Flag, string Label)[]
        {
            ("IsSelectPlace", "Select and place"), ("IsDropdown", "Dropdowns"),
            ("IsNetworkTopology", "Network topology"), ("IsCommandLine", "Command-line simulation"),
            ("IsFreeText", "Free text"), ("IsMatrix", "Matrix"), ("IsSequencing", "Sequencing"),
            ("IsHotArea", "Hotspot")
        })
            if (item[key]?.GetValue<bool>() == true) return name;
        return "Question";
    }

    internal object? Choices()
    {
        if (Index < 0 || !IsChoiceQuestion(Index)) return null;
        var item = questions[Index]!.AsObject();
        return new
        {
            multiple = item["MultipleSelect"]?.GetValue<bool>() ?? false,
            shuffle = item["Shuffle"]?.GetValue<bool>() ?? true,
            complexity = item["Complexity"]?.GetValue<int>() ?? 5,
            objectives = item["ObjectiveIds"],
            values = item["Choices"],
            correct = item["Correct"],
            rich = (item["ChoiceRich"] as JsonArray)?.Select(value => (value?.GetValue<string>()?.Length ?? 0) > 0)
        };
    }

    internal void UpdateChoices(string[] choices, int[] correct, bool multiple, bool shuffle, int complexity, string[] objectives, bool[] preserveRich)
    {
        if (Index < 0 || !IsChoiceQuestion(Index)) return;
        var item = questions[Index]!.AsObject();
        if (complexity is < 1 or > 10 || choices.Length is < 1 or > 26)
            throw new InvalidDataException("Question complexity must be 1–10 and choice count must be 1–26.");
        var previous = (JsonArray)item["Choices"]!;
        var oldRich = item["ChoiceRich"] as JsonArray;
        var rich = new JsonArray();
        for (int index = 0; index < choices.Length; index++)
        {
            bool same = index < previous.Count && (previous[index]?.GetValue<string>() ?? "") == choices[index];
            rich.Add(same && index < preserveRich.Length && preserveRich[index] && oldRich != null && index < oldRich.Count ? oldRich[index]?.DeepClone() ?? JsonValue.Create("") : JsonValue.Create(""));
        }
        item["Choices"] = new JsonArray(choices.Select(choice => (JsonNode?)JsonValue.Create(choice)).ToArray());
        item["Correct"] = new JsonArray(correct.Distinct().Select(answer => (JsonNode?)JsonValue.Create(answer)).ToArray());
        item["ChoiceRich"] = rich;
        item["MultipleSelect"] = multiple;
        item["Shuffle"] = shuffle;
        item["Complexity"] = complexity;
        item["ObjectiveIds"] = new JsonArray(objectives.Distinct().Select(id => (JsonNode?)JsonValue.Create(id)).ToArray());
        authored.Add(Index);
    }

    private void ValidateAuthoredQuestions(JsonArray outputQuestions)
    {
        foreach (int index in authored.Order())
        {
            var item = outputQuestions[index]!.AsObject();
            var choices = item["Choices"]!.AsArray();
            var rich = item["ChoiceRich"] as JsonArray;
            bool HasChoice(int i) => !string.IsNullOrWhiteSpace(choices[i]?.GetValue<string>()) ||
                (rich != null && i < rich.Count && !string.IsNullOrEmpty(rich[i]?.GetValue<string>()));
            var correct = item["Correct"]!.AsArray();
            bool multiple = item["MultipleSelect"]?.GetValue<bool>() == true;
            if ((string.IsNullOrWhiteSpace(item["Stem"]?.GetValue<string>()) &&
                 string.IsNullOrEmpty(item["StemRich"]?.GetValue<string>())) ||
                Enumerable.Range(0, choices.Count).Count(HasChoice) < 2 || correct.Count < 1 ||
                (!multiple && correct.Count != 1) ||
                correct.Any(answer => answer == null || answer.GetValue<int>() < 0 ||
                    answer.GetValue<int>() >= choices.Count || !HasChoice(answer.GetValue<int>())))
                throw new InvalidDataException($"Question {index + 1} needs a prompt, at least two choices, and a valid answer key.");
        }
    }

    private static SqliteConnection Connect(string path, SqliteOpenMode mode) =>
        new(new SqliteConnectionStringBuilder { DataSource = path, Mode = mode, Pooling = false }.ToString());

    internal static BetaExam Open(string path)
    {
        using var database = Connect(path, SqliteOpenMode.ReadOnly);
        database.Open();
        using var command = database.CreateCommand();
        command.CommandText = "SELECT schema_version, payload FROM exam_document WHERE id = 1";
        using var result = command.ExecuteReader();
        if (!result.Read() || result.GetInt32(0) is < 1 or > 5 ||
            JsonNode.Parse(result.GetString(1)) is not JsonObject document ||
            document["Questions"] is not JsonArray questions)
            throw new InvalidDataException("This file does not contain a supported exam.");
        return new BetaExam(path, document, questions);
    }

    internal (string Question, string Explanation) GetContent()
    {
        pending.TryGetValue(Index, out var content);
        var question = questions[Index]!.AsObject();
        return (content.Question ?? ReadRich(question, "Stem"), content.Explanation ?? ReadRich(question, "Explanation"));
    }

    internal void Remember(string? question, string? explanation)
    {
        if (question == null && explanation == null) return;
        pending.TryGetValue(Index, out var previous);
        pending[Index] = (question ?? previous.Question, explanation ?? previous.Explanation);
    }

    private static string ReadRich(JsonObject question, string key)
    {
        string plain = question[key]?.GetValue<string>() ?? "";
        string? encoded = question[key + "Rich"]?.GetValue<string>();
        return ExamRichReader.Fragment(string.IsNullOrEmpty(encoded) ? null : Convert.FromBase64String(encoded), plain);
    }

    internal void SaveCopy(string destination)
    {
        string target = Path.GetFullPath(destination);
        if (SourcePath != null && string.Equals(Path.GetFullPath(SourcePath), target, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Choose a different filename for the exam copy.");
        string temporary = Path.Combine(Path.GetDirectoryName(target)!, $".certexam-{Guid.NewGuid():N}.cesx");
        try
        {
            using (var copy = Connect(temporary, SqliteOpenMode.ReadWriteCreate))
            {
                copy.Open();
                if (SourcePath != null)
                {
                    using var source = Connect(SourcePath, SqliteOpenMode.ReadOnly);
                    source.Open();
                    source.BackupDatabase(copy);
                }
                var output = (JsonObject)document.DeepClone();
                var outputQuestions = output["Questions"]!.AsArray();
                foreach (var (index, content) in pending)
                {
                    var item = outputQuestions[index]!.AsObject();
                    UpdateField(item, "Stem", content.Question);
                    UpdateField(item, "Explanation", content.Explanation);
                }

                ValidateAuthoredQuestions(outputQuestions);
                using var command = copy.CreateCommand();
                command.CommandText = SourcePath == null
                    ? "CREATE TABLE exam_document (id INTEGER PRIMARY KEY CHECK(id=1), schema_version INTEGER NOT NULL, payload TEXT NOT NULL); INSERT INTO exam_document VALUES (1,5,$payload);"
                    : "UPDATE exam_document SET payload = $payload WHERE id = 1";
                command.Parameters.AddWithValue("$payload", output.ToJsonString());
                if (command.ExecuteNonQuery() != 1) throw new InvalidDataException("The exam document could not be saved.");
                command.Parameters.Clear();
                command.CommandText = "VACUUM";
                command.ExecuteNonQuery();
            }
            File.Move(temporary, target, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static void UpdateField(JsonObject item, string key, string? html)
    {
        if (html == null) return;
        var converted = ExamRichWriter.ConvertHtml(html);
        item[key] = converted.Text;
        item[key + "Rich"] = string.IsNullOrWhiteSpace(converted.Text) && !html.Contains("<img", StringComparison.OrdinalIgnoreCase)
            ? "" : Convert.ToBase64String(converted.Package);
    }
}
