namespace Content.Shared._Floof.Surgery.Components;

public abstract partial class BaseOrganLayerComponent : Component
{
    [DataField(required: true), AutoNetworkedField]
    public int Index;

    [DataField, AutoNetworkedField]
    public bool Open;

    [DataField, AutoNetworkedField]
    public List<string> Maps = new();

    [DataField(required: true), AutoNetworkedField]
    public SurgeryToolKind OpenTool;

    [DataField(required: true), AutoNetworkedField]
    public SurgeryToolKind CloseTool;

    [DataField, AutoNetworkedField]
    public TimeSpan OpenDelay = TimeSpan.FromSeconds(2);

    [DataField, AutoNetworkedField]
    public TimeSpan CloseDelay = TimeSpan.FromSeconds(2);
}
