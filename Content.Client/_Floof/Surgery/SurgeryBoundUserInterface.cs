using Content.Shared._Floof.Surgery;
using Content.Shared.IdentityManagement;
using Robust.Client.UserInterface;

namespace Content.Client._Floof.Surgery;

public sealed partial class SurgeryBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    private SurgeryWindow? _window;

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<SurgeryWindow>();
        _window.Title = Loc.GetString("surgery-window-title", ("patient", Identity.Name(Owner, EntMan)));
        _window.SetPatient(Owner);
        _window.OnPartClicked += part => SendPredictedMessage(new SurgeryClickMessage(EntMan.GetNetEntity(part)));
    }
}
