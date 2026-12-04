using System;
using System.Collections.Generic;

namespace CertExam_Studios_AlterNETUI_Test;

// Data model carried over from the Alpha Select and Place designer.
public sealed class SelectPlaceData
{
    public byte[] Background { get; set; } = Array.Empty<byte>();
    public double Width { get; set; } = 900;
    public double Height { get; set; } = 550;
    public List<SelectPlaceObject> Objects { get; set; } = new();
}
public sealed class SelectPlaceObject
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Label { get; set; } = "New object";
    public bool IsTarget { get; set; }
    public double X { get; set; } = 40;
    public double Y { get; set; } = 40;
    public double Width { get; set; } = 160;
    public double Height { get; set; } = 48;
    public string? CorrectSourceId { get; set; }
}
