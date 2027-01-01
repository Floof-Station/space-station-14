using Content.Shared._Floof.Surgery.Components;

namespace Content.Shared._Floof.Surgery;

[ByRefEvent]
public record struct CollectOrganLayersEvent()
{
    public readonly List<Entity<BaseOrganLayerComponent>> Layers = new();
}
