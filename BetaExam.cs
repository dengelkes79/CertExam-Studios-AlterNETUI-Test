using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using Microsoft.Data.Sqlite;

namespace CertExam_Studios_AlterNETUI_Test;

internal sealed record ExamPrintOptions(string[] Sets, string[] Cases, bool SelectedOnly,
    bool Properties, bool Description, bool Sections, bool Exhibits, bool Answers, bool Explanations, string Footer);

internal sealed class BetaExam
{
    private readonly JsonObject document;
    private readonly JsonArray questions;
    private readonly Dictionary<JsonObject, (string? Question, string? Explanation)> pending = new(ReferenceEqualityComparer.Instance);

    internal string? SourcePath { get; private set; }
    internal string Title => document["Title"]?.GetValue<string>() ?? "Untitled Exam";
    internal int Count => questions.Count;
    internal string? CaseStudyId => Index >= 0 ? questions[Index]?["CaseStudyId"]?.GetValue<string>() : null;

    internal JsonObject? FindCaseStudy(string? id) => id == null ? null :
        Entries("CaseStudies").FirstOrDefault(study => study["Id"]?.GetValue<string>() == id);

    internal string AddCaseStudy()
    {
        if (document["CaseStudies"] is not JsonArray studies)
            document["CaseStudies"] = studies = new JsonArray();
        var names = studies.OfType<JsonObject>().Select(study => study["Title"]?.GetValue<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        int number = studies.Count + 1;
        while (names.Contains($"Case Study {number}")) number++;
        string id = Guid.NewGuid().ToString("N");
        studies.Add(new JsonObject { ["Id"] = id, ["Title"] = $"Case Study {number}", ["Scenario"] = "", ["Exhibits"] = new JsonArray() });
        return id;
    }

    internal int DeleteCaseStudy(string id)
    {
        if (FindCaseStudy(id) is not { } study || document["CaseStudies"] is not JsonArray studies)
            return Index;
        var selected = Index >= 0 ? questions[Index] : null;
        for (int i = Count - 1; i >= 0; i--)
            if (questions[i]?["CaseStudyId"]?.GetValue<string>() == id) RemoveQuestion(i);
        studies.Remove(study);
        return selected == null ? -1 : questions.IndexOf(selected);
    }

    internal void UpdateCaseStudy(string id, string title, string scenario)
    {
        if (FindCaseStudy(id) is not { } study) return;
        study["Title"] = title;
        study["Scenario"] = scenario;
    }

    internal void SetQuestionCaseStudy(string? id, string? practiceSet)
    {
        if (Index < 0 || (id != null && FindCaseStudy(id) == null)) return;
        var question = questions[Index]!.AsObject();
        question["CaseStudyId"] = id;
        question["PracticeSetId"] = id == null
            ? practiceSet ?? PracticeSetId ?? Entries("PracticeSets").FirstOrDefault()?["Id"]?.GetValue<string>()
            : null;
    }

    internal void AttachCaseExhibit(string id, string path)
    {
        if (FindCaseStudy(id) is not { } study) return;
        const int maxBytes = 10 * 1024 * 1024;
        using var stream = File.OpenRead(path);
        if (stream.Length > maxBytes) throw new IOException("An exhibit cannot exceed 10 MB.");
        var bytes = new byte[(int)stream.Length];
        stream.ReadExactly(bytes);
        if (study["Exhibits"] is not JsonArray exhibits) study["Exhibits"] = exhibits = new JsonArray();
        exhibits.Add(new JsonObject
        {
            ["Name"] = Path.GetFileName(path),
            ["MediaType"] = Path.GetExtension(path).ToLowerInvariant(),
            ["Content"] = Convert.ToBase64String(bytes)
        });
    }

    internal void RemoveCaseExhibit(string id, int index)
    {
        if (FindCaseStudy(id)?["Exhibits"] is JsonArray exhibits && index >= 0 && index < exhibits.Count)
            exhibits.RemoveAt(index);
    }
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
        caseStudies = Entries("CaseStudies").Select(study => new
        {
            id = study["Id"]?.GetValue<string>(),
            title = study["Title"]?.GetValue<string>(),
            scenario = study["Scenario"]?.GetValue<string>(),
            exhibits = (study["Exhibits"] as JsonArray ?? new JsonArray()).Select(item => item?["Name"]?.GetValue<string>())
        }).ToArray(),
        sections = document["Sections"],
        objectives = document["Objectives"],
        questions = questions.Select(question => new
        {
            name = question?["Name"]?.GetValue<string>(),
            set = question?["PracticeSetId"]?.GetValue<string>(),
            caseStudy = !string.IsNullOrEmpty(question?["CaseStudyId"]?.GetValue<string>()),
            caseStudyId = question?["CaseStudyId"]?.GetValue<string>(),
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

    private readonly HashSet<JsonObject> authored = new(ReferenceEqualityComparer.Instance);
    private JsonObject? copiedQuestion;
    private bool copiedQuestionNeedsValidation;
    internal bool HasCopiedQuestion => copiedQuestion != null;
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

    internal int AddQuestion(bool multiple, string? setId, string? studyId = null, bool hotspot = false, bool selectPlace = false)
    {
        var sets = document["PracticeSets"] as JsonArray;
        if (sets != null && !sets.Any(set => set?["Id"]?.GetValue<string>() == setId))
            setId = sets.FirstOrDefault()?["Id"]?.GetValue<string>();
        if (FindCaseStudy(studyId) == null) studyId = null;
        if (studyId != null) setId = null;
        questions.Add(new JsonObject
        {
            ["CaseStudyId"] = studyId,
            ["Name"] = $"Question {Count + 1}", ["PracticeSetId"] = setId, ["ObjectiveIds"] = new JsonArray(),
            ["Stem"] = "", ["Explanation"] = "", ["Choices"] = new JsonArray("", "", "", ""),
            ["Correct"] = new JsonArray(), ["MultipleSelect"] = multiple, ["Shuffle"] = true, ["Exhibits"] = new JsonArray()
        });
        var question = questions[^1]!.AsObject();
        if (hotspot)
        {
            question["IsHotArea"] = true;
            question["HotArea"] = new JsonObject { ["Width"] = 900, ["Height"] = 550, ["Regions"] = new JsonArray() };
        }
        if (selectPlace)
        {
            question["IsSelectPlace"] = true;
            question["Pbq"] = System.Text.Json.JsonSerializer.SerializeToNode(new SelectPlaceData());
        }
        authored.Add(question);
        return Count - 1;
    }

    internal bool CopyQuestion()
    {
        if (Index < 0) return false;
        var source = questions[Index]!.AsObject();
        var copy = (JsonObject)source.DeepClone();
        if (pending.TryGetValue(source, out var content))
        {
            UpdateField(copy, "Stem", content.Question);
            UpdateField(copy, "Explanation", content.Explanation);
        }
        copiedQuestion = copy;
        copiedQuestionNeedsValidation = authored.Contains(source);
        return true;
    }

    internal int PasteQuestion(string? setId)
    {
        if (copiedQuestion == null || setId == null || document["PracticeSets"] is not JsonArray sets ||
            !sets.Any(set => set?["Id"]?.GetValue<string>() == setId)) return Index;
        var copy = (JsonObject)copiedQuestion.DeepClone();
        copy["PracticeSetId"] = setId;
        copy["CaseStudyId"] = null;
        int last = questions.Count - 1;
        while (last >= 0 && questions[last]?["PracticeSetId"]?.GetValue<string>() != setId) last--;
        int index = Index >= 0 && !IsCaseStudy && PracticeSetId == setId ? Index + 1 :
            last >= 0 ? last + 1 : Count;
        questions.Insert(index, copy);
        if (copiedQuestionNeedsValidation) authored.Add(copy);
        return index;
    }

    private void RemoveQuestion(int index)
    {
        var item = questions[index]!.AsObject();
        pending.Remove(item);
        authored.Remove(item);
        questions.RemoveAt(index);
    }

    internal int DeleteQuestion()
    {
        if (Index < 0) return Index;
        RemoveQuestion(Index);
        return Math.Min(Index, Count - 1);
    }

    internal int DeletePracticeSet(string? id)
    {
        if (id == null || document["PracticeSets"] is not JsonArray sets || sets.Count <= 1) return Index;
        var set = sets.FirstOrDefault(entry => entry?["Id"]?.GetValue<string>() == id);
        if (set == null) return Index;
        var selected = Index >= 0 ? questions[Index] : null;
        for (int i = Count - 1; i >= 0; i--)
        {
            var question = questions[i]!.AsObject();
            if (question["PracticeSetId"]?.GetValue<string>() != id) continue;
            if (string.IsNullOrEmpty(question["CaseStudyId"]?.GetValue<string>()))
                RemoveQuestion(i);
            else
                question["PracticeSetId"] = null;
        }
        sets.Remove(set);
        return selected == null ? -1 : questions.IndexOf(selected);
    }

    internal int ReorderQuestion(int source, int target, bool after)
    {
        if (source < 0 || source >= Count || target < 0 || target >= Count || source == target)
            return Index;
        var item = questions[source]!.AsObject();
        var anchor = questions[target]!.AsObject();
        var study = item["CaseStudyId"]?.GetValue<string>() ?? "";
        if (study != (anchor["CaseStudyId"]?.GetValue<string>() ?? "") ||
            item["PracticeSetId"]?.GetValue<string>() != anchor["PracticeSetId"]?.GetValue<string>())
            return Index;
        int destination = target + (after ? 1 : 0) - (source < target ? 1 : 0);
        if (destination == source) return Index;
        questions.RemoveAt(source);
        questions.Insert(destination, item);
        return destination;
    }

    internal sealed record PracticeSetClip(JsonObject Set, JsonObject[] Questions,
        bool[] ValidateQuestions, JsonObject[] Sections, JsonObject[] Objectives);

    private IEnumerable<JsonObject> Entries(string key) =>
        (document[key] as JsonArray ?? new JsonArray()).OfType<JsonObject>();

    internal PracticeSetClip? CopyPracticeSet(string? id)
    {
        if (id == null || Entries("PracticeSets").FirstOrDefault(set => set["Id"]?.GetValue<string>() == id) is not { } set)
            return null;
        var source = questions.OfType<JsonObject>().Where(question => question["PracticeSetId"]?.GetValue<string>() == id &&
            string.IsNullOrEmpty(question["CaseStudyId"]?.GetValue<string>())).ToArray();
        return CreatePracticeSetClip(set, source);
    }

    internal (PracticeSetClip? Clip, int CaseStudyQuestions) CopyPerformanceQuestions()
    {
        var performance = questions.OfType<JsonObject>().Where(IsPerformanceQuestion).ToArray();
        var standalone = performance.Where(question =>
            string.IsNullOrEmpty(question["CaseStudyId"]?.GetValue<string>())).ToArray();
        var clip = standalone.Length == 0 ? null :
            CreatePracticeSetClip(new JsonObject { ["Title"] = $"{Title} PBQs" }, standalone);
        return (clip, performance.Length - standalone.Length);
    }

    private PracticeSetClip CreatePracticeSetClip(JsonObject set, JsonObject[] source)
    {
        var copies = source.Select(question =>
        {
            var copy = (JsonObject)question.DeepClone();
            if (pending.TryGetValue(question, out var content))
            {
                UpdateField(copy, "Stem", content.Question);
                UpdateField(copy, "Explanation", content.Explanation);
            }
            return copy;
        }).ToArray();
        var objectiveIds = copies.SelectMany(question => (question["ObjectiveIds"] as JsonArray ?? new JsonArray()))
            .Select(id => id?.GetValue<string>()).ToHashSet();
        var objectives = Entries("Objectives").Where(item => objectiveIds.Contains(item["Id"]?.GetValue<string>())).ToArray();
        var sections = Entries("Sections").Where(section => objectives.Any(objective =>
            objective["SectionId"]?.GetValue<string>() is { Length: > 0 } sectionId
                ? sectionId == section["Id"]?.GetValue<string>()
                : objective["Section"]?.GetValue<string>() == section["Title"]?.GetValue<string>()));
        return new((JsonObject)set.DeepClone(), copies, source.Select(authored.Contains).ToArray(),
            sections.Select(item => (JsonObject)item.DeepClone()).ToArray(),
            objectives.Select(item => (JsonObject)item.DeepClone()).ToArray());
    }

    internal (string Id, string Title) PastePracticeSet(PracticeSetClip clip)
    {
        var set = (JsonObject)clip.Set.DeepClone();
        string id = Guid.NewGuid().ToString("N");
        string name = set["Title"]?.GetValue<string>() ?? "Practice Set";
        var names = Entries("PracticeSets").Select(item => item["Title"]?.GetValue<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        string title = name;
        for (int suffix = 2; names.Contains(title); suffix++) title = $"{name} ({suffix})";
        set["Id"] = id;
        set["Title"] = title;

        var sections = (JsonArray?)document["Sections"]?.DeepClone() ?? new();
        var objectives = (JsonArray?)document["Objectives"]?.DeepClone() ?? new();
        var sectionIds = new Dictionary<string, string>();
        foreach (var section in clip.Sections)
        {
            if (section["Id"]?.GetValue<string>() is { Length: > 0 } oldId)
                sectionIds[oldId] = AddCatalogEntry(sections, (JsonObject)section.DeepClone(), oldId);
        }
        var objectiveIds = new Dictionary<string, string>();
        foreach (var objective in clip.Objectives)
        {
            if (objective["Id"]?.GetValue<string>() is not { Length: > 0 } oldId) continue;
            var copy = (JsonObject)objective.DeepClone();
            string? oldSection = copy["SectionId"]?.GetValue<string>();
            if (string.IsNullOrEmpty(oldSection))
                oldSection = clip.Sections.FirstOrDefault(section =>
                    section["Title"]?.GetValue<string>() == copy["Section"]?.GetValue<string>())?["Id"]?.GetValue<string>();
            if (oldSection != null && sectionIds.TryGetValue(oldSection, out var sectionId))
                copy["SectionId"] = sectionId;
            objectiveIds[oldId] = AddCatalogEntry(objectives, copy, oldId);
        }
        var copies = clip.Questions.Select(question =>
        {
            var copy = (JsonObject)question.DeepClone();
            copy["PracticeSetId"] = id;
            if (copy["ObjectiveIds"] is JsonArray refs)
                copy["ObjectiveIds"] = new JsonArray(refs.OfType<JsonValue>().Select(value => value.GetValue<string>())
                    .Where(objectiveIds.ContainsKey).Select(key => (JsonNode?)JsonValue.Create(objectiveIds[key])).ToArray());
            return copy;
        }).ToArray();

        document["Sections"] = sections;
        document["Objectives"] = objectives;
        if (document["PracticeSets"] is not JsonArray sets)
            document["PracticeSets"] = sets = new JsonArray();
        sets.Add(set);
        for (int i = 0; i < copies.Length; i++)
        {
            questions.Add(copies[i]);
            if (clip.ValidateQuestions[i]) authored.Add(copies[i]);
        }
        return (id, title);
    }

    private static string AddCatalogEntry(JsonArray entries, JsonObject item, string id)
    {
        var existing = entries.FirstOrDefault(entry => entry?["Id"]?.GetValue<string>() == id);
        if (existing != null && JsonNode.DeepEquals(existing, item)) return id;
        if (existing != null) item["Id"] = id = Guid.NewGuid().ToString("N");
        entries.Add(item);
        return id;
    }

    internal int MoveQuestion(int direction)
    {
        if (Index < 0 || direction is not (-1 or 1)) return Index;
        var item = questions[Index]!.AsObject();
        string? study = item["CaseStudyId"]?.GetValue<string>();
        for (int i = Index + direction; i >= 0 && i < Count; i += direction)
        {
            var neighbor = questions[i]!.AsObject();
            if (!string.Equals(study ?? "", neighbor["CaseStudyId"]?.GetValue<string>() ?? "", StringComparison.Ordinal) ||
                (string.IsNullOrEmpty(study) && neighbor["PracticeSetId"]?.GetValue<string>() != PracticeSetId))
                continue;
            questions.RemoveAt(Index);
            questions.Insert(i, item);
            return i;
        }
        return Index;
    }

    private bool IsChoiceQuestion(int index)
    {
        var item = questions[index]!.AsObject();
        return item["Choices"] is JsonArray && !IsPerformanceQuestion(item);
    }

    private static bool IsPerformanceQuestion(JsonObject item) =>
        item["LogAnalysis"] is JsonObject || SpecializedTypes.Any(key => item[key]?.GetValue<bool>() == true);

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

    internal JsonObject? SelectPlace() =>
        Index >= 0 && questions[Index]?["IsSelectPlace"]?.GetValue<bool>() == true
            ? questions[Index]?["Pbq"] as JsonObject ?? new JsonObject() : null;

    internal void UpdateSelectPlace(JsonObject draft)
    {
        if (SelectPlace() is not { } data || draft["Objects"] is not JsonArray objects) return;
        questions[Index]!["Pbq"] ??= data;
        data["Objects"] = objects.DeepClone();
        UpdateAnswerAreaBackground(data, draft);
    }

    internal JsonObject? Hotspot()
    {
        if (Index < 0 || questions[Index]?["IsHotArea"]?.GetValue<bool>() != true) return null;
        return questions[Index]?["HotArea"] as JsonObject ?? new JsonObject();
    }

    internal void UpdateHotspot(JsonObject draft)
    {
        if (Index < 0 || questions[Index]?["IsHotArea"]?.GetValue<bool>() != true ||
            draft["Regions"] is not JsonArray regions) return;
        var question = questions[Index]!.AsObject();
        if (question["HotArea"] is not JsonObject hotspot)
        {
            hotspot = new JsonObject { ["Width"] = 900, ["Height"] = 550 };
            question["HotArea"] = hotspot;
        }
        hotspot["MultipleTargets"] = draft["MultipleTargets"]?.GetValue<bool>() == true;
        hotspot["Regions"] = regions.DeepClone();
        UpdateAnswerAreaBackground(hotspot, draft);
    }

    private static void UpdateAnswerAreaBackground(JsonObject data, JsonObject draft)
    {
        if (draft["Background"] is JsonValue background) data["Background"] = background.GetValue<string>();
        if (draft["Width"] is JsonValue width) data["Width"] = width.DeepClone();
        if (draft["Height"] is JsonValue height) data["Height"] = height.DeepClone();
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
            rich = (item["ChoiceRich"] as JsonArray)?.Select(value => (value?.GetValue<string>()?.Length ?? 0) > 0),
            previewHtml = (item["ChoiceRich"] as JsonArray)?.Select(value =>
            {
                string? encoded = value?.GetValue<string>();
                return string.IsNullOrEmpty(encoded) ? null : ExamRichReader.Fragment(Convert.FromBase64String(encoded), "");
            })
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
        authored.Add(item);
    }

    private void ValidateAuthoredQuestions(JsonArray outputQuestions)
    {
        for (int index = 0; index < Count; index++)
        {
            if (!authored.Contains(questions[index]!.AsObject())) continue;
            var item = outputQuestions[index]!.AsObject();
            if (item["IsSelectPlace"]?.GetValue<bool>() == true)
            {
                var placement = item["Pbq"];
                var objects = (placement?["Objects"] as JsonArray ?? new JsonArray()).OfType<JsonObject>().ToArray();
                var sources = objects.Where(o => o["IsTarget"]?.GetValue<bool>() != true)
                    .Select(o => o["Id"]?.GetValue<string>()).Where(id => !string.IsNullOrEmpty(id)).ToHashSet();
                var targets = objects.Where(o => o["IsTarget"]?.GetValue<bool>() == true).ToArray();
                if ((string.IsNullOrWhiteSpace(item["Stem"]?.GetValue<string>()) &&
                     string.IsNullOrEmpty(item["StemRich"]?.GetValue<string>())) ||
                    string.IsNullOrEmpty(placement?["Background"]?.GetValue<string>()) ||
                    targets.Length == 0 || targets.Any(target => !sources.Contains(target["CorrectSourceId"]?.GetValue<string>())))
                    throw new InvalidDataException($"Select and Place question {index + 1} needs a prompt, background image, and a correct source for each target.");
                continue;
            }
            if (item["IsHotArea"]?.GetValue<bool>() == true)
            {
                var hotspot = item["HotArea"];
                var regions = hotspot?["Regions"] as JsonArray;
                int correctRegions = regions?.Count(region => region?["IsCorrect"]?.GetValue<bool>() == true) ?? 0;
                if ((string.IsNullOrWhiteSpace(item["Stem"]?.GetValue<string>()) &&
                     string.IsNullOrEmpty(item["StemRich"]?.GetValue<string>())) ||
                    string.IsNullOrEmpty(hotspot?["Background"]?.GetValue<string>()) || correctRegions == 0 ||
                    (hotspot?["MultipleTargets"]?.GetValue<bool>() != true && correctRegions != 1))
                    throw new InvalidDataException($"Hotspot question {index + 1} needs a prompt, a background image, and a valid answer key.");
                continue;
            }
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
        var question = questions[Index]!.AsObject();
        pending.TryGetValue(question, out var content);
        return (content.Question ?? ReadRich(question, "Stem"), content.Explanation ?? ReadRich(question, "Explanation"));
    }

    internal void Remember(string? question, string? explanation)
    {
        if (question == null && explanation == null) return;
        var item = questions[Index]!.AsObject();
        pending.TryGetValue(item, out var previous);
        pending[item] = (question ?? previous.Question, explanation ?? previous.Explanation);
    }

    private static string ReadRich(JsonObject question, string key)
    {
        string plain = question[key]?.GetValue<string>() ?? "";
        string? encoded = question[key + "Rich"]?.GetValue<string>();
        return ExamRichReader.Fragment(string.IsNullOrEmpty(encoded) ? null : Convert.FromBase64String(encoded), plain);
    }

    internal string PrintJobName(ExamPrintOptions options)
    {
        var parts = new List<string> { string.IsNullOrWhiteSpace(Title) ? "Untitled Exam" : Title.Trim() };
        if (document["Number"]?.GetValue<string>()?.Trim() is { Length: > 0 } number)
            parts.Add(number);

        var practiceSets = Entries("PracticeSets").ToList();
        bool singleQuestion = options.SelectedOnly && Index >= 0;
        string? setId = null;
        if (singleQuestion)
            setId = IsCaseStudy ? null : PracticeSetId;
        else if (options.Sets is [string selectedSet] && options.Cases.Length == 0 &&
                 (practiceSets.Count > 1 || Entries("CaseStudies").Any() ||
                  questions.Any(item => string.IsNullOrEmpty(item?["PracticeSetId"]?.GetValue<string>()))))
            setId = selectedSet;

        int position = string.IsNullOrEmpty(setId) ? -1 :
            practiceSets.FindIndex(set => set["Id"]?.GetValue<string>() == setId);
        if (position >= 0) parts.Add($"Practice Set {position + 1}");
        if (singleQuestion) parts.Add($"question {Index + 1}");

        string name = string.Join("_", parts);
        return new string(name.Select(character => char.IsControl(character) || "<>:\"/\\|?*".Contains(character)
            ? '_' : character).ToArray()).TrimEnd(' ', '.');
    }

    internal string BuildPrintDocument(ExamPrintOptions options)
    {
        var output = new System.Text.StringBuilder("""
            <!doctype html><html lang="en"><head><meta charset="utf-8">
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <meta http-equiv="Content-Security-Policy" content="default-src 'none'; img-src data:; style-src 'unsafe-inline'">
            <title>@@PRINT_JOB_NAME@@</title>
            <style>
            html{color:#19152a;font:16px "Segoe UI",sans-serif}body{max-width:850px;margin:24px auto;padding:0 20px}
            h1,h2{color:#30206e}h1{margin-bottom:4px}h2{font-size:1.2rem}
            p{margin:0 0 .6em}img{max-width:100%;height:auto;vertical-align:middle}table{border-collapse:collapse;max-width:100%}
            th,td{border:1px solid #aaa;padding:4px 7px;overflow-wrap:anywhere}ol{padding-left:2em}li{margin:.35em 0}
            article{margin:1em 0 1.5em;border-top:1px solid #d9d4e6;break-inside:avoid}
            article h2{break-after:avoid}section{overflow-wrap:anywhere}
            .print-toolbar{position:sticky;top:0;z-index:1;background:#fff;border-bottom:1px solid #e2ddeb;padding:12px 0}
            .print-command{display:inline-block;background:#38268d;color:#fff;border-radius:8px;padding:9px 15px;text-decoration:none;font-weight:600}
            .print-command:hover{background:#2d1d73}
            @page{margin:16mm;@top-center{content:""}@bottom-center{content:""}}
            @media print{.print-toolbar{display:none}body{max-width:none;margin:0;padding:0;font-size:11pt}h1,h2{color:inherit}}
            </style></head><body><div class="print-toolbar"><a class="print-command" href="https://certexam.invalid/native-print">Print / Export PDF…</a></div>
            """);
        static string Encode(string? value) => System.Net.WebUtility.HtmlEncode(value ?? "");
        static string? Value(JsonObject item, string key) => item[key]?.GetValue<string>();
        output.Replace("@@PRINT_JOB_NAME@@", Encode(PrintJobName(options)));
        output.Append("<h1>").Append(Encode(Title)).Append("</h1>");
        if (Value(document, "Number") is { Length: > 0 } number)
            output.Append("<p>").Append(Encode(number)).Append("</p>");
        if (options.Properties)
        {
            output.Append("<p>Version ").Append(Encode(Value(document, "Version")))
                .Append(" · Passing score ").Append(Encode(Value(document, "PassingScore")))
                .Append(" · Time limit ").Append(Encode(Value(document, "TimeLimit"))).Append(" min</p>");
        }
        if (options.Description && Value(document, "Description") is { Length: > 0 } description)
            output.Append(ExamRichReader.Fragment(null, description));

        if (options.Sections)
        {
            foreach (var section in Entries("Sections"))
            {
                string? title = Value(section, "Title");
                output.Append("<section><h2>").Append(Encode(title)).Append("</h2>");
                foreach (var objective in Entries("Objectives").Where(item => Value(item, "Section") == title))
                    output.Append("<p>").Append(Encode(Value(objective, "Code"))).Append(" ")
                        .Append(Encode(Value(objective, "Title"))).Append("</p>");
                output.Append("</section>");
            }
        }

        var sets = options.Sets.ToHashSet();
        var cases = options.Cases.ToHashSet();
        var printedCases = new HashSet<string>();
        int printed = 0;
        for (int index = 0; index < questions.Count; index++)
        {
            var item = questions[index]!.AsObject();
            string? caseId = Value(item, "CaseStudyId");
            if (options.SelectedOnly ? index != Index :
                !string.IsNullOrEmpty(caseId) ? !cases.Contains(caseId) : !sets.Contains(Value(item, "PracticeSetId") ?? ""))
                continue;
            printed++;
            if (!string.IsNullOrEmpty(caseId) && printedCases.Add(caseId) &&
                FindCaseStudy(caseId) is { } study)
            {
                output.Append("<section><h2>").Append(Encode(Value(study, "Title"))).Append("</h2>")
                    .Append(ExamRichReader.Fragment(null, Value(study, "Scenario") ?? ""));
                if (options.Exhibits) AppendPrintExhibits(output, study);
                output.Append("</section>");
            }

            output.Append("<article><h2>Question ").Append(index + 1).Append("</h2>");
            pending.TryGetValue(item, out var edit);
            output.Append("<section>");
            if (edit.Question is { } html)
            {
                var content = ExamRichWriter.ConvertHtml(html);
                output.Append(ExamRichReader.Fragment(content.Package, content.Text));
            }
            else output.Append(ReadRich(item, "Stem"));
            output.Append("</section>");
            if (options.Exhibits) AppendPrintExhibits(output, item);
            if (IsChoiceQuestion(index) && item["Choices"] is JsonArray choices)
            {
                bool multiple = item["MultipleSelect"]?.GetValue<bool>() == true;
                output.Append(multiple ? "<p>Select all that apply.</p>" : "<p>Select one answer.</p>");
                var rich = item["ChoiceRich"] as JsonArray;
                output.Append("<ol type=\"A\">");
                for (int choice = 0; choice < choices.Count; choice++)
                {
                    string value = choices[choice]?.GetValue<string>() ?? "";
                    string? encoded = rich != null && choice < rich.Count ? rich[choice]?.GetValue<string>() : null;
                    if (string.IsNullOrWhiteSpace(value) && string.IsNullOrEmpty(encoded)) continue;
                    output.Append("<li value=\"").Append(choice + 1).Append("\">")
                        .Append(ExamRichReader.Fragment(string.IsNullOrEmpty(encoded) ? null : Convert.FromBase64String(encoded), value))
                        .Append("</li>");
                }
                output.Append("</ol>");
            }
            if (options.Answers && IsChoiceQuestion(index) && item["Correct"] is JsonArray correct)
                output.Append("<p><strong>Answer:</strong> ").Append(string.Join(", ",
                    correct.Select(value => value?.GetValue<int>() ?? -1).Where(value => value is >= 0 and < 26)
                        .Select(value => (char)('A' + value)))).Append("</p>");
            if (options.Explanations)
            {
                output.Append("<p><strong>Explanation</strong></p>");
                if (edit.Explanation is { } explanation)
                {
                    var content = ExamRichWriter.ConvertHtml(explanation);
                    output.Append(ExamRichReader.Fragment(content.Package, content.Text));
                }
                else output.Append(ReadRich(item, "Explanation"));
            }
            output.Append("</article>");
        }
        if (printed == 0) throw new InvalidDataException("Select a practice set or case study containing questions.");
        if (!string.IsNullOrWhiteSpace(options.Footer)) output.Append(ExamRichReader.Fragment(null, options.Footer));
        return output.Append("</body></html>").ToString();
    }

    private static void AppendPrintExhibits(System.Text.StringBuilder output, JsonObject item)
    {
        if (item["Exhibits"] is not JsonArray exhibits) return;
        foreach (var exhibit in exhibits.OfType<JsonObject>())
        {
            string name = System.Net.WebUtility.HtmlEncode(exhibit["Name"]?.GetValue<string>() ?? "Exhibit");
            output.Append("<p><strong>Exhibit:</strong> ").Append(name).Append("</p>");
            string? mime = exhibit["MediaType"]?.GetValue<string>()?.ToLowerInvariant() switch
            {
                ".png" or "image/png" => "image/png",
                ".jpg" or ".jpeg" or "image/jpeg" => "image/jpeg",
                ".gif" or "image/gif" => "image/gif",
                ".bmp" or "image/bmp" => "image/bmp",
                _ => null
            };
            if (mime != null && exhibit["Content"]?.GetValue<string>() is { Length: > 0 } data)
                output.Append("<img alt=\"").Append(name).Append("\" src=\"data:").Append(mime)
                    .Append(";base64,").Append(System.Net.WebUtility.HtmlEncode(data)).Append("\">");
        }
    }

    internal void Save(string destination)
    {
        string target = Path.GetFullPath(destination);
        WriteExam(target, recovery: false);
        SourcePath = target;
    }

    internal void SaveRecoveryCopy(string destination) => WriteExam(Path.GetFullPath(destination), recovery: true);

    private void WriteExam(string target, bool recovery)
    {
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
                for (int index = 0; index < Count; index++)
                {
                    if (!pending.TryGetValue(questions[index]!.AsObject(), out var content)) continue;
                    var item = outputQuestions[index]!.AsObject();
                    UpdateField(item, "Stem", content.Question);
                    UpdateField(item, "Explanation", content.Explanation);
                }

                if (!recovery) ValidateAuthoredQuestions(outputQuestions);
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
