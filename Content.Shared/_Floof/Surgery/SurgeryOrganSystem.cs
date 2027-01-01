using System.Linq;
using Content.Shared._Floof.Surgery.Components;
using Content.Shared.Body;
using Content.Shared.DoAfter;
using Content.Shared.Hands.EntitySystems;
using Robust.Shared.Containers;

namespace Content.Shared._Floof.Surgery;

public sealed partial class SurgeryOrganSystem : EntitySystem
{
    [Dependency] private BodySystem _body = default!;
    [Dependency] private OrganRelationSystem _organRelation = default!;
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedDoAfterSystem _doAfter = default!;
    [Dependency] private SharedHandsSystem _hands = default!;

    public bool IsExposed(EntityUid organ)
    {
        if (!TryComp<SurgeryOrganComponent>(organ, out var surgeryOrgan))
            return true;

        return CompOrNull<ChildOrganComponent>(organ)?.Parent is { } parent
            && IsOpenTo(parent, surgeryOrgan.Index);
    }

    private bool IsOpenTo(EntityUid part, int index)
    {
        var ev = new CollectOrganLayersEvent();
        RaiseLocalEvent(part, ref ev);
        return ev.Layers.All(l => l.Comp.Index <= index || l.Comp.Open);
    }

    public bool TryStartRemoval(EntityUid user, EntityUid patient, Entity<SurgeryOrganComponent?> organ, Entity<SurgeryToolComponent> tool)
    {
        if (!Resolve(organ, ref organ.Comp, false)
            || !CanRemove((organ, organ.Comp), tool.Comp))
            return false;

        var delay = organ.Comp.RemoveDelay / tool.Comp.Speed;
        return _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, user, delay, new SurgeryRemoveOrganDoAfterEvent(), organ, patient, tool)
        {
            BreakOnMove = true,
            BreakOnHandChange = true,
            NeedHand = true,
        });
    }

    [SubscribeLocalEvent]
    private void OnRemoveDoAfter(Entity<SurgeryOrganComponent> ent, ref SurgeryRemoveOrganDoAfterEvent args)
    {
        if (args.Cancelled
            || args.Handled
            || !TryComp<SurgeryToolComponent>(args.Used, out var tool)
            || !CanRemove(ent, tool))
            return;

        args.Handled = true;
        _organRelation.Orphan(ent.Owner);
        _container.TryRemoveFromContainer(ent.Owner, true);
        _hands.PickupOrDrop(args.User, ent);
    }

    public bool TryStartInsertion(EntityUid user, Entity<BodyComponent> patient, EntityUid part, Entity<SurgeryOrganComponent?> organ)
    {
        if (!Resolve(organ, ref organ.Comp, false)
            || !CanInsert(patient, part, (organ, organ.Comp)))
            return false;

        return _doAfter.TryStartDoAfter(new DoAfterArgs(EntityManager, user, organ.Comp.InsertDelay, new SurgeryInsertOrganDoAfterEvent(), part, patient, organ)
        {
            BreakOnMove = true,
            BreakOnHandChange = true,
            NeedHand = true,
        });
    }

    [SubscribeLocalEvent]
    private void OnInsertDoAfter(Entity<OrganComponent> ent, ref SurgeryInsertOrganDoAfterEvent args)
    {
        if (args.Cancelled
            || args.Handled
            || ent.Comp.Body is not { } body
            || !TryComp<BodyComponent>(body, out var bodyComp)
            || bodyComp.Organs is not { } container
            || !TryComp<SurgeryOrganComponent>(args.Used, out var surgeryOrgan)
            || !CanInsert((body, bodyComp), ent, (args.Used.Value, surgeryOrgan)))
            return;

        args.Handled = true;
        var organ = args.Used.Value;
        if (!_container.Insert(organ, container))
            return;

        _organRelation.Relate(ent.Owner, organ);

        var ev = new CollectOrganLayersEvent();
        RaiseLocalEvent(organ, ref ev);
        foreach (var layer in ev.Layers)
        {
            layer.Comp.Open = true;
            Dirty(layer, layer.Comp);
        }

        var changed = new OrganLayerChangedEvent();
        RaiseLocalEvent(organ, ref changed);
    }

    private bool CanInsert(Entity<BodyComponent> patient, EntityUid part, Entity<SurgeryOrganComponent> organ)
    {
        if (CompOrNull<OrganComponent>(organ)?.Category is not { } category
            || CompOrNull<OrganComponent>(organ)?.Body != null
            || CompOrNull<OrganComponent>(part)?.Category is not { } partCategory
            || CompOrNull<InitialBodyComponent>(patient)?.Relationships is not { } relationships
            || !relationships.TryGetValue(partCategory, out var children)
            || !children.Contains(category)
            || !IsOpenTo(part, organ.Comp.Index))
            return false;

        return _body.EnumerateOrgans<OrganComponent>(patient.AsNullable())
            .All(o => o.Comp1.Category != category);
    }

    private bool CanRemove(Entity<SurgeryOrganComponent> organ, SurgeryToolComponent tool)
    {
        if (!tool.Kinds.Contains(organ.Comp.RemoveTool) || !IsExposed(organ))
            return false;

        var ev = new CollectOrganLayersEvent();
        RaiseLocalEvent(organ, ref ev);
        return ev.Layers.All(l => l.Comp.Open);
    }
}
