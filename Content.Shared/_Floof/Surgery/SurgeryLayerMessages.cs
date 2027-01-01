using Content.Shared.DoAfter;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Surgery;

[Serializable, NetSerializable]
public sealed class SurgeryClickMessage(NetEntity part) : BoundUserInterfaceMessage
{
    public readonly NetEntity Part = part;
}

[Serializable, NetSerializable]
public sealed partial class SurgeryLayerDoAfterEvent : DoAfterEvent
{
    [DataField]
    public bool Open;

    private SurgeryLayerDoAfterEvent()
    {
    }

    public SurgeryLayerDoAfterEvent(bool open)
    {
        Open = open;
    }

    public override DoAfterEvent Clone() => this;
}

[Serializable, NetSerializable]
public sealed partial class SurgeryRemoveOrganDoAfterEvent : SimpleDoAfterEvent;

[Serializable, NetSerializable]
public sealed partial class SurgeryInsertOrganDoAfterEvent : SimpleDoAfterEvent;
