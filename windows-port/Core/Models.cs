using System.Windows;
using System.Windows.Media;
using Point = System.Windows.Point;
using Color = System.Windows.Media.Color;

namespace GromitMPX.Windows.Core;

[Flags]
public enum ModifierKeysEx { None = 0, Shift = 1, Control = 2, Alt = 4 }

public enum PaintToolType { Pen, Line, Rect, Smooth, Orthogonal, Eraser, Recolor, Circle }

public sealed class ToolDefinition
{
    public string Name { get; set; } = "red Pen";
    public PaintToolType Type { get; set; } = PaintToolType.Pen;
    public Color Color { get; set; } = Colors.Red;
    public Color? FillColor { get; set; }
    public double Size { get; set; } = 7;
    public double MinSize { get; set; } = 1;
    public double MaxSize { get; set; } = 1000;
    public double ArrowSize { get; set; }
    public string ArrowType { get; set; } = "end";
    public double TextSize { get; set; } = 14;
    public bool ShowLength { get; set; }
    public int Simplify { get; set; } = 10;
    public int Snap { get; set; }
    public int Radius { get; set; } = 10;
    public int MinLength { get; set; } = 25;
    public int MaxAngle { get; set; } = 15;

    public ToolDefinition Copy(string? newName = null)
    {
        return new ToolDefinition {
            Name = newName ?? Name, Type = Type, Color = Color, FillColor = FillColor,
            Size = Size, MinSize = MinSize, MaxSize = MaxSize, ArrowSize = ArrowSize,
            ArrowType = ArrowType, TextSize = TextSize, ShowLength = ShowLength,
            Simplify = Simplify, Snap = Snap, Radius = Radius, MinLength = MinLength,
            MaxAngle = MaxAngle
        };
    }
}

public sealed class ToolBinding
{
    public string Scope { get; init; } = "default";
    public int ButtonMask { get; init; }
    public ModifierKeysEx Modifiers { get; init; }
    public string ToolName { get; init; } = "red Pen";
}

public sealed class Stroke
{
    public ToolDefinition Tool { get; set; } = new();
    public List<Point> Points { get; set; } = new();
    public bool IsCommandLine { get; set; }

    public Stroke Copy() => new() { Tool = Tool.Copy(), Points = Points.ToList(), IsCommandLine = IsCommandLine };
}
