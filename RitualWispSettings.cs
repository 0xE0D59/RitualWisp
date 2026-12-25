using System.Drawing;
using ExileCore2.Shared.Attributes;
using ExileCore2.Shared.Interfaces;
using ExileCore2.Shared.Nodes;

namespace RitualWisp;

public class RitualWispSettings : ISettings
{
    public ToggleNode Enable { get; set; } = new ToggleNode(false);

    [Menu("Circle radius", "Adjust until the colour turns green right at the circle's edge.")]
    public RangeNode<float> Radius { get; set; } = new RangeNode<float>(30f, 5f, 100f);

    [Menu("Line thickness")]
    public RangeNode<float> Thickness { get; set; } = new RangeNode<float>(3f, 1f, 10f);

    [Menu("Color when outside")]
    public ColorNode OutsideColor { get; set; } = new ColorNode(Color.Red);

    [Menu("Color when inside")]
    public ColorNode InsideColor { get; set; } = new ColorNode(Color.Lime);

    [Menu("Fill circle")]
    public ToggleNode FillCircle { get; set; } = new ToggleNode(true);

    [Menu("Fill opacity")]
    public RangeNode<int> FillOpacity { get; set; } = new RangeNode<int>(40, 5, 200);

    [Menu("Warn when buff is lost", "Shows text if you leave the wisp while monsters near it are alive.")]
    public ToggleNode ShowBuffWarning { get; set; } = new ToggleNode(true);
}
