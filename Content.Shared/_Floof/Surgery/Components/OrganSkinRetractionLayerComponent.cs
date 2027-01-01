using Robust.Shared.GameStates;

namespace Content.Shared._Floof.Surgery.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class OrganSkinRetractionLayerComponent : BaseOrganLayerComponent;
