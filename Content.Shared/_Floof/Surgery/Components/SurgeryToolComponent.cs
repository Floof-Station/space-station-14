using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Surgery.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SurgeryToolComponent : Component
{
    [DataField(required: true), AutoNetworkedField]
    public List<SurgeryToolKind> Kinds = new();

    [DataField, AutoNetworkedField]
    public float Speed = 1f;

    [DataField]
    public SoundSpecifier? Sound;
}

[Serializable, NetSerializable]
public enum SurgeryToolKind : byte
{
    Scalpel,
    Hemostat,
    Retractor,
    Saw,
    Cautery,
    Suture,
    BoneSetter,
    BoneGel,
}
