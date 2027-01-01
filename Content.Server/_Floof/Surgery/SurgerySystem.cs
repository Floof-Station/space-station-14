using Content.Shared._Floof.Surgery;
using Content.Shared.Body;
using Content.Shared.Verbs;
using Robust.Server.GameObjects;

namespace Content.Server._Floof.Surgery;

public sealed partial class SurgerySystem : EntitySystem
{
    [Dependency] private UserInterfaceSystem _ui = default!;

    private const string UiName = "SurgeryBoundUserInterface";

    [SubscribeLocalEvent]
    private void OnGetVerbs(Entity<BodyComponent> ent, ref GetVerbsEvent<Verb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        var user = args.User;
        args.Verbs.Add(new Verb
        {
            Text = Loc.GetString("surgery-verb-open"),
            Act = () => OpenSurgery(ent, user),
        });
    }

    private void OpenSurgery(EntityUid patient, EntityUid user)
    {
        if (!_ui.HasUi(patient, SurgeryUiKey.Key))
            _ui.SetUi((patient, null), SurgeryUiKey.Key, new InterfaceData(UiName));

        _ui.OpenUi(patient, SurgeryUiKey.Key, user);
    }
}
