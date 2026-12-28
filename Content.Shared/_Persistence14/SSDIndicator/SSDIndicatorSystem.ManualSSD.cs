using Content.Shared.Movement.Events;
using Content.Shared.Verbs;
using Robust.Shared.Utility;

namespace Content.Shared.SSDIndicator;

public sealed partial class SSDIndicatorSystem
{
    /// <summary>
    /// Persistence: Set the given entity as SSD
    /// </summary>
    /// <param name="uid"></param>
    /// <param name="component"></param>
    public void StartSSD(EntityUid uid, SSDIndicatorComponent component)
    {
        component.IsSSD = true;

        // Sets the time when the entity should fall asleep
        if (_icSsdSleep)
        {
            component.FallAsleepTime = _timing.CurTime + TimeSpan.FromSeconds(_icSsdSleepTime);
        }

        Dirty(uid, component);
    }

    /// <summary>
    /// Persistence: Set the given entity as not SSD
    /// </summary>
    /// <param name="uid"></param>
    /// <param name="component"></param>
    public void StopSSD(EntityUid uid, SSDIndicatorComponent component)
    {
        component.IsSSD = false;

        // Removes force sleep and resets the time to zero
        if (_icSsdSleep)
        {
            component.FallAsleepTime = TimeSpan.Zero;
            _statusEffects.TryRemoveStatusEffect(uid, StatusEffectSSDSleeping);
        }

        Dirty(uid, component);
    }

    /// <summary>
    /// Persistence: Toggle SSD state & use ManualSSD flag.
    /// </summary>
    /// <param name="uid"></param>
    public void ToggleManualSSD(EntityUid uid)
    {
        if (!TryComp<SSDIndicatorComponent>(uid, out var component))
            return;

        if (component.IsSSD)
        {
            component.ManualSSD = false;
            StopSSD(uid, component);
        }
        else
        {
            component.ManualSSD = true;
            StartSSD(uid, component);
        }
    }

    /// <summary>
    /// Persistence: Disables SSD on SSD entities that attempt to move.
    /// </summary>
    /// <param name="uid"></param>
    /// <param name="component"></param>
    /// <param name="args"></param>
    [SubscribeLocalEvent]
    private void OnEntityTryInput(EntityUid uid, SSDIndicatorComponent component, MoveInputEvent args)
    {
        if (!component.IsSSD)
            return;

        ToggleManualSSD(uid);
    }

    /// <summary>
    /// Persistence: Adds the manual SSD verb to uid when args.User == uid
    /// </summary>
    /// <param name="uid"></param>
    /// <param name="component"></param>
    /// <param name="args"></param>
    [SubscribeLocalEvent]
    private void GetVerb(EntityUid uid, SSDIndicatorComponent component, GetVerbsEvent<Verb> args)
    {
        if (args.User != uid)
            return;

        var label = "verb-manual-ssd-label-off";
        var desc = "verb-manual-ssd-desc-off";
        if (component.IsSSD)
        {
            label = "verb-manual-ssd-label-on";
            desc = "verb-manual-ssd-desc-on";
        }

        args.Verbs.Add(new Verb
        {
            Act = () => ToggleManualSSD(uid),
            Text = Loc.GetString(label),
            Message = Loc.GetString(desc),
            Icon = new SpriteSpecifier.Texture(new ResPath("/Textures/Effects/ssd.rsi/default0-blue.png")),
        });
    }
}
