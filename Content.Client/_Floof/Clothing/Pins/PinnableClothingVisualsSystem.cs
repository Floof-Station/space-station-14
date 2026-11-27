using Content.Client.Clothing;
using Content.Shared._Floof.Clothing.Pins;
using Content.Shared.Clothing;

namespace Content.Client._Floof.Clothing.Pins;

public sealed partial class PinnableClothingVisualsSystem : EntitySystem
{
    private const string PinSlot = "neck";

    [SubscribeLocalEvent(after: new[] { typeof(ClientClothingSystem) })]
    private void OnGetVisuals(Entity<PinnableClothingComponent> ent, ref GetEquipmentVisualsEvent args)
    {
        if (ent.Comp.Slot.ContainedEntity is not { } pin)
            return;

        var ev = new GetEquipmentVisualsEvent(args.Equipee, PinSlot);
        RaiseLocalEvent(pin, ev);

        for (var i = 0; i < ev.Layers.Count; i++)
            args.Layers.Add(($"{args.Slot}-pin-{i}", ev.Layers[i].Item2));
    }
}
