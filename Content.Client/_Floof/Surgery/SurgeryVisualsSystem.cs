using System.Linq;
using Content.Client._Floof.Body;
using Content.Shared._Floof.Surgery;
using Content.Shared._Floof.Surgery.Components;
using Content.Shared.Body;
using Content.Shared.Humanoid;
using Robust.Client.GameObjects;
using Robust.Shared.Utility;

namespace Content.Client._Floof.Surgery;

public sealed partial class SurgeryVisualsSystem : EntitySystem
{
    [Dependency] private BodySystem _body = default!;
    [Dependency] private SpriteSystem _sprite = default!;

    [SubscribeLocalEvent]
    private void OnInserted(Entity<SurgeryVisualsComponent> ent, ref OrganGotInsertedEvent args)
    {
        if (!_sprite.LayerMapTryGet(args.Target, HumanoidVisualLayers.Surgery, out var surgeryIndex, true))
            return;

        for (var i = 0; i < ent.Comp.Layers.Count; i++)
        {
            var layer = ent.Comp.Layers[i];
            var index = _sprite.AddLayer(args.Target, new PrototypeLayerData(), NextHumanoidLayer(args.Target, surgeryIndex));
            if (LayerState(ent, layer) is { } state)
                _sprite.LayerSetSprite(args.Target, index, new SpriteSpecifier.Rsi(layer.Sprite ?? ent.Comp.Sprite, state));

            _sprite.LayerMapSet(args.Target, LayerKey(ent, i), index);
        }

        UpdateVisibility(ent, args.Target);
    }

    [SubscribeLocalEvent]
    private void OnRemoved(Entity<SurgeryVisualsComponent> ent, ref OrganGotRemovedEvent args)
    {
        for (var i = 0; i < ent.Comp.Layers.Count; i++)
        {
            _sprite.RemoveLayer(args.Target, LayerKey(ent, i), false);
        }
    }

    [SubscribeLocalEvent]
    private void OnVisualOrganState(Entity<SurgeryVisualsComponent> ent, ref VisualOrganStateEvent args)
    {
        for (var i = 0; i < ent.Comp.Layers.Count; i++)
        {
            if (_sprite.LayerMapTryGet(args.Body, LayerKey(ent, i), out var index, false)
                && LayerState(ent, ent.Comp.Layers[i]) is { } state)
                _sprite.LayerSetRsiState(args.Body, index, state);
        }
    }

    [SubscribeLocalEvent]
    private void OnLayerChanged(Entity<SurgeryVisualsComponent> ent, ref OrganLayerChangedEvent args)
    {
        if (CompOrNull<OrganComponent>(ent)?.Body is { } body)
            UpdateVisibility(ent, body);
    }

    [SubscribeLocalEvent]
    private void OnOrganInserted(Entity<SurgeryOrganComponent> ent, ref OrganGotInsertedEvent args)
    {
        foreach (var torso in _body.EnumerateOrgans<SurgeryVisualsComponent>(args.Target))
        {
            UpdateVisibility((torso, torso.Comp2), args.Target);
        }
    }

    [SubscribeLocalEvent]
    private void OnOrganRemoved(Entity<SurgeryOrganComponent> ent, ref OrganGotRemovedEvent args)
    {
        foreach (var torso in _body.EnumerateOrgans<SurgeryVisualsComponent>(args.Target))
        {
            if (SlotIndex(torso.Comp2, ent.Comp.Map) is { } slot
                && _sprite.LayerMapTryGet(args.Target, LayerKey(torso, slot), out var index, false))
                _sprite.LayerSetVisible(args.Target, index, false);
        }
    }

    private void UpdateVisibility(Entity<SurgeryVisualsComponent> torso, EntityUid body)
    {
        var ev = new CollectOrganLayersEvent();
        RaiseLocalEvent(torso, ref ev);

        var deepest = ev.Layers
            .Where(layer => layer.Comp.Open)
            .OrderBy(layer => layer.Comp.Index)
            .FirstOrDefault();
        var shown = deepest.Comp?.Maps ?? new List<string>();

        for (var i = 0; i < torso.Comp.Layers.Count; i++)
        {
            if (!_sprite.LayerMapTryGet(body, LayerKey(torso, i), out var index, false))
                continue;

            var layer = torso.Comp.Layers[i];
            var visible = layer.State != null
                && (layer.Visible || layer.Map != null && shown.Contains(layer.Map));
            _sprite.LayerSetVisible(body, index, visible);
        }

        foreach (var organ in _body.EnumerateOrgans<SurgeryOrganComponent>(body))
        {
            var surgery = organ.Comp2;
            if (SlotIndex(torso.Comp, surgery.Map) is not { } slot
                || !_sprite.LayerMapTryGet(body, LayerKey(torso, slot), out var index, false))
                continue;

            _sprite.LayerSetSprite(body, index, new SpriteSpecifier.Rsi(surgery.Sprite, surgery.State));
            _sprite.LayerSetVisible(body, index, ev.Layers.All(layer => layer.Comp.Index <= surgery.Index
                || layer.Comp.Open
                || layer.Comp is OrganRibCageLayerComponent or OrganSkullLayerComponent));
        }
    }

    private bool Reachable(EntityUid torso, SurgeryOrganComponent organ)
    {
        var ev = new CollectOrganLayersEvent();
        RaiseLocalEvent(torso, ref ev);
        return ev.Layers.All(layer => layer.Comp.Index <= organ.Index || layer.Comp.Open);
    }

    public List<(EntityUid Organ, List<int> Layers)> GetHoverTargets(EntityUid body)
    {
        var targets = new List<(EntityUid Organ, List<int> Layers)>();
        foreach (var torso in _body.EnumerateOrgans<SurgeryVisualsComponent>(body))
        {
            var torsoLayers = new List<int>();
            if (TryComp<VisualOrganComponent>(torso, out var visual)
                && _sprite.LayerMapTryGet(body, visual.Layer, out var torsoIndex, false))
                torsoLayers.Add(torsoIndex);

            for (var i = 0; i < torso.Comp2.Layers.Count; i++)
            {
                if (torso.Comp2.Layers[i].State != null
                    && _sprite.LayerMapTryGet(body, LayerKey(torso, i), out var index, false))
                    torsoLayers.Add(index);
            }

            targets.Add((torso, torsoLayers));

            foreach (var organ in _body.EnumerateOrgans<SurgeryOrganComponent>(body))
            {
                if (SlotIndex(torso.Comp2, organ.Comp2.Map) is { } slot
                    && Reachable(torso, organ.Comp2)
                    && _sprite.LayerMapTryGet(body, LayerKey(torso, slot), out var index, false))
                    targets.Add((organ, new List<int> { index }));
            }
        }

        return targets;
    }

    private static int? SlotIndex(SurgeryVisualsComponent torso, string map)
    {
        for (var i = 0; i < torso.Layers.Count; i++)
        {
            if (torso.Layers[i].State == null && torso.Layers[i].Map == map)
                return i;
        }

        return null;
    }

    private string? LayerState(EntityUid organ, SurgeryVisualLayer layer)
    {
        if (layer.SexStateOverrides is { } overrides
            && TryComp<VisualOrganComponent>(organ, out var visual)
            && overrides.TryGetValue(visual.Profile.Sex, out var state))
            return state;

        return layer.State;
    }

    private int NextHumanoidLayer(Entity<SpriteComponent?> target, int above)
    {
        if (!Resolve(target, ref target.Comp))
            return above + 1;

        var next = target.Comp.AllLayers.Count();
        foreach (var layer in Enum.GetValues<HumanoidVisualLayers>())
        {
            if (_sprite.LayerMapTryGet(target, layer, out var index, false) && index > above && index < next)
                next = index;
        }

        return next;
    }

    private static string LayerKey(EntityUid organ, int layer)
    {
        return $"surgery-{organ}-{layer}";
    }
}
