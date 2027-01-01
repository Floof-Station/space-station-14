using Content.Shared._Floof.Surgery.Components;

namespace Content.Shared._Floof.Surgery;

public abstract class OrganLayerSystem<T> : EntitySystem where T : BaseOrganLayerComponent
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<T, CollectOrganLayersEvent>(OnCollect);
    }

    private void OnCollect(Entity<T> ent, ref CollectOrganLayersEvent args)
    {
        args.Layers.Add((ent.Owner, ent.Comp));
    }

    protected void RaiseChanged(EntityUid organ)
    {
        var ev = new OrganLayerChangedEvent();
        RaiseLocalEvent(organ, ref ev);
    }
}

public sealed partial class OrganSkinLayerSystem : OrganLayerSystem<OrganSkinLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganSkinLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}

public sealed partial class OrganBleedersLayerSystem : OrganLayerSystem<OrganBleedersLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganBleedersLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}

public sealed partial class OrganSkinRetractionLayerSystem : OrganLayerSystem<OrganSkinRetractionLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganSkinRetractionLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}

public sealed partial class OrganRibCageLayerSystem : OrganLayerSystem<OrganRibCageLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganRibCageLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}

public sealed partial class OrganSkullLayerSystem : OrganLayerSystem<OrganSkullLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganSkullLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}

public sealed partial class OrganDissectionLayerSystem : OrganLayerSystem<OrganDissectionLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganDissectionLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}

public sealed partial class OrganVesselsLayerSystem : OrganLayerSystem<OrganVesselsLayerComponent>
{
    [SubscribeLocalEvent]
    private void OnState(Entity<OrganVesselsLayerComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        RaiseChanged(ent);
    }
}
