using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Ocean.Terrain;

[Prototype]
public sealed partial class SeafloorStencilPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField]
    public float CellSize = 8f;

    [DataField(required: true)]
    public int Width;

    [DataField(required: true)]
    public string Data = string.Empty;
}
