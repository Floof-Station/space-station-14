using Robust.Shared.GameStates;
using Robust.Shared.Utility;

namespace Content.Shared._Floof.Surgery.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class SurgeryOrganComponent : Component
{
    [DataField(required: true)]
    public int Index;

    [DataField(required: true)]
    public string Map = string.Empty;

    [DataField(required: true)]
    public ResPath Sprite;

    [DataField(required: true)]
    public string State = string.Empty;

    [DataField]
    public SurgeryToolKind RemoveTool = SurgeryToolKind.Retractor;

    [DataField]
    public TimeSpan RemoveDelay = TimeSpan.FromSeconds(2);

    [DataField]
    public TimeSpan InsertDelay = TimeSpan.FromSeconds(2);
}
