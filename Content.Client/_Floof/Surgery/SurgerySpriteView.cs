using System.Numerics;
using System.Linq;
using Content.Client.Clickable;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Graphics.RSI;
using Robust.Shared.Input;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._Floof.Surgery;

public sealed partial class SurgerySpriteView : SpriteView
{
    [Dependency] private IClickMapManager _clickMap = default!;
    [Dependency] private IClyde _clyde = default!;
    [Dependency] private IPrototypeManager _proto = default!;

    private static readonly ProtoId<ShaderPrototype> OutlineShader = "SurgeryOutline";
    private const float OutlineWidth = 0.5f;

    private Vector2? _mouse;
    private (EntityUid Organ, List<int> Layers)? _hovered;
    private ShaderInstance? _outline;
    private IRenderTexture? _outlineTarget;

    public EntityUid? HoveredOrgan => _hovered?.Organ;

    public event Action<EntityUid>? OnPartClicked;

    public SurgerySpriteView()
    {
        IoCManager.InjectDependencies(this);
        MouseFilter = MouseFilterMode.Stop;
    }

    protected override void FrameUpdate(FrameEventArgs args)
    {
        base.FrameUpdate(args);

        var scale = new Vector2(PixelScale() / UIScale);
        if (Scale != scale)
            Scale = scale;

        _hovered = _mouse is { } mouse ? TargetAt(mouse) : null;
    }

    protected override void MouseMove(GUIMouseMoveEventArgs args)
    {
        base.MouseMove(args);
        _mouse = args.RelativePixelPosition;
    }

    protected override void KeyBindDown(GUIBoundKeyEventArgs args)
    {
        base.KeyBindDown(args);
        if (args.Function != EngineKeyFunctions.UIClick || HoveredOrgan is not { } part)
            return;

        OnPartClicked?.Invoke(part);
        args.Handle();
    }

    protected override void MouseExited()
    {
        base.MouseExited();
        _mouse = null;
        _hovered = null;
    }

    private (EntityUid Organ, List<int> Layers)? TargetAt(Vector2 point)
    {
        if (Entity is not { } ent)
            return null;

        var targets = EntMan.System<SurgeryVisualsSystem>().GetHoverTargets(ent);
        var layers = new List<(int Index, int Target)>();
        for (var t = 0; t < targets.Count; t++)
        {
            foreach (var index in targets[t].Layers)
            {
                layers.Add((index, t));
            }
        }

        layers.Sort((a, b) => b.Index.CompareTo(a.Index));

        foreach (var (index, target) in layers)
        {
            if (!ent.Comp1.TryGetLayer(index, out var layer)
                || !layer.Visible
                || layer.ActualRsi is not { } rsi
                || layer.ActualState is not { } state)
                continue;

            var texPos = ((point - PixelSize / 2) / PixelScale() + state.Size / 2f).Floored();
            if (_clickMap.IsOccluding(rsi, layer.State, LayerDirection(state), layer.AnimationFrame, texPos, 0))
                return targets[target];
        }

        return null;
    }

    protected override void Draw(IRenderHandle renderHandle)
    {
        if (Entity is not { } ent || ent.Comp1.Rotation == Angle.Zero)
        {
            base.Draw(renderHandle);
        }
        else
        {
            SpriteSystem ??= EntMan.System<SpriteSystem>();
            var rotation = ent.Comp1.Rotation;
            SpriteSystem.SetRotation((ent, ent.Comp1), Angle.Zero);
            base.Draw(renderHandle);
            SpriteSystem.SetRotation((ent, ent.Comp1), rotation);
        }

        if (_hovered is { } hovered && Entity is { } patient)
            DrawOutline(renderHandle.DrawingHandleScreen, patient.Comp1, hovered.Layers);
    }

    private void DrawOutline(DrawingHandleScreen handle, SpriteComponent sprite, List<int> layers)
    {
        if (PixelWidth <= 0 || PixelHeight <= 0)
            return;

        if (_outlineTarget?.Size != PixelSize)
        {
            _outlineTarget?.Dispose();
            _outlineTarget = _clyde.CreateRenderTarget(PixelSize,
                new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba8Srgb),
                name: "surgery-outline");
        }

        handle.RenderInRenderTarget(_outlineTarget, () =>
        {
            handle.SetTransform(Matrix3x2.Identity);
            foreach (var index in layers.Order())
            {
                if (!sprite.TryGetLayer(index, out var layer)
                    || !layer.Visible
                    || layer.ActualState is not { } state)
                    continue;

                var texture = state.GetFrame(LayerDirection(state), layer.AnimationFrame);
                var size = state.Size * PixelScale();
                handle.DrawTextureRect(texture, UIBox2.FromDimensions((PixelSize - size) / 2, size), layer.Color);
            }
        }, Color.Transparent);

        _outline ??= _proto.Index(OutlineShader).InstanceUnique();
        _outline.SetParameter("outline_width", OutlineWidth * PixelScale());
        handle.UseShader(_outline);
        handle.DrawTextureRect(_outlineTarget.Texture, UIBox2.FromDimensions(Vector2.Zero, PixelSize));
        handle.UseShader(null);
    }

    private RsiDirection LayerDirection(RSI.State state)
    {
        if (state.RsiDirections == RsiDirectionType.Dir1)
            return RsiDirection.South;

        return OverrideDirection == Direction.North ? RsiDirection.North : RsiDirection.South;
    }

    private int PixelScale()
    {
        return Math.Max(1, (int) MathF.Min(PixelWidth, PixelHeight) / EyeManager.PixelsPerMeter);
    }

    protected override Vector2 MeasureOverride(Vector2 availableSize)
    {
        base.MeasureOverride(availableSize);
        return Vector2.Zero;
    }

    protected override void ExitedTree()
    {
        base.ExitedTree();
        _outline?.Dispose();
        _outline = null;
        _outlineTarget?.Dispose();
        _outlineTarget = null;
    }
}
