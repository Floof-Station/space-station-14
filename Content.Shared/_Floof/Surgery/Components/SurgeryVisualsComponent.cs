using Robust.Shared.Utility;

namespace Content.Shared._Floof.Surgery.Components;

[RegisterComponent]
public sealed partial class SurgeryVisualsComponent : Component
{
    [DataField(required: true)]
    public ResPath Sprite;

    [DataField]
    public List<SurgeryVisualLayer> Layers = new();
}

[DataDefinition]
public sealed partial class SurgeryVisualLayer
{
    [DataField]
    public string? State;

    [DataField]
    public ResPath? Sprite;

    [DataField]
    public string? Map;

    [DataField]
    public bool Visible;

    [DataField]
    public Dictionary<Content.Shared.Humanoid.Sex, string>? SexStateOverrides;
}
