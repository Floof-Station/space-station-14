using Robust.Shared.Containers;
using Robust.Shared.GameStates;

namespace Content.Shared._Floof.Clothing.Pins;

[RegisterComponent, NetworkedComponent]
public sealed partial class PinnableClothingComponent : Component
{
    public const string ContainerId = "pinnable_clothing";

    [ViewVariables]
    public ContainerSlot Slot = default!;
}
