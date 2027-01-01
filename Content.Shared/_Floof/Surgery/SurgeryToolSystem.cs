using System.Linq;
using Content.Shared._Floof.Surgery.Components;
using Content.Shared.Body;
using Content.Shared.DoAfter;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Stacks;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Floof.Surgery;

public sealed partial class SurgeryToolSystem : EntitySystem
{
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private SharedStackSystem _stack = default!;
    [Dependency] private SurgeryOrganSystem _surgeryOrgan = default!;

    [SubscribeLocalEvent]
    private void OnClick(Entity<BodyComponent> ent, ref SurgeryClickMessage args)
    {
        var part = GetEntity(args.Part);
        if (CompOrNull<OrganComponent>(part)?.Body != ent.Owner
            || _hands.GetActiveItem(args.Actor) is not { } tool
            || !_surgeryOrgan.IsExposed(part))
            return;

        if (HasComp<SurgeryOrganComponent>(tool))
        {
            _surgeryOrgan.TryStartInsertion(args.Actor, ent, part, tool);
            return;
        }

        if (!TryComp<SurgeryToolComponent>(tool, out var surgeryTool))
            return;

        if (!TryGetStep(part, surgeryTool, out var layer, out var open))
        {
            _surgeryOrgan.TryStartRemoval(args.Actor, ent, part, (tool, surgeryTool));
            return;
        }

        var delay = (open ? layer.Comp.OpenDelay : layer.Comp.CloseDelay) / surgeryTool.Speed;
        _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, args.Actor, delay, new SurgeryLayerDoAfterEvent(open), part, ent, tool)
        {
            BreakOnMove = true,
            BreakOnHandChange = true,
            NeedHand = true,
        });
    }

    [SubscribeLocalEvent]
    private void OnDoAfter(Entity<OrganComponent> ent, ref SurgeryLayerDoAfterEvent args)
    {
        if (args.Cancelled
            || args.Handled
            || !TryComp<SurgeryToolComponent>(args.Used, out var surgeryTool)
            || !_surgeryOrgan.IsExposed(ent)
            || !TryGetStep(ent, surgeryTool, out var layer, out var open)
            || open != args.Open)
            return;

        args.Handled = true;
        layer.Comp.Open = open;
        Dirty(layer, layer.Comp);

        var changed = new OrganLayerChangedEvent();
        RaiseLocalEvent(ent, ref changed);

        _audio.PlayPredicted(surgeryTool.Sound, ent, args.User);

        if (TryComp<StackComponent>(args.Used, out var stack))
            _stack.TryUse((args.Used.Value, stack), 1);
    }

    private bool TryGetStep(EntityUid part, SurgeryToolComponent tool, out Entity<BaseOrganLayerComponent> layer, out bool open)
    {
        var ev = new CollectOrganLayersEvent();
        RaiseLocalEvent(part, ref ev);

        var next = ev.Layers
            .Where(l => !l.Comp.Open)
            .OrderByDescending(l => l.Comp.Index)
            .FirstOrDefault();
        if (next.Comp != null && tool.Kinds.Contains(next.Comp.OpenTool))
        {
            layer = next;
            open = true;
            return true;
        }

        var inner = ev.Layers
            .Where(l => l.Comp.Open)
            .OrderBy(l => l.Comp.Index)
            .FirstOrDefault();
        if (inner.Comp != null && tool.Kinds.Contains(inner.Comp.CloseTool))
        {
            layer = inner;
            open = false;
            return true;
        }

        layer = default;
        open = false;
        return false;
    }
}
