using ExileCore2;
using ExileCore2.PoEMemory.Components;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;

namespace RitualWisp;

public class RitualWisp : BaseSettingsPlugin<RitualWispSettings>
{
    private const string WispPath = "Metadata/Monsters/LeagueRitual/RitualWispDaemon";
    private const string WispBuff = "ritual_wisp_buff";
    private const string WarningText = "WISP BUFF LOST - get back in the circle!";
    private const float GridToWorld = 250f / 23f;
    private const float MonsterRange = 100f * GridToWorld;
    private const int Segments = 48;

    private static readonly Vector3[] UnitCircle = Enumerable.Range(0, Segments)
        .Select(i => new Vector3(MathF.Cos(i * MathF.Tau / Segments), MathF.Sin(i * MathF.Tau / Segments), 0))
        .ToArray();

    private readonly List<Vector3> _wisps = new();
    private readonly Vector2[] _points = new Vector2[Segments];
    private bool _hadBuff;

    public override void Render()
    {
        var ui = GameController.Game.IngameState.IngameUi;
        if (ui.FullscreenPanels.Any(x => x.IsVisible) || ui.LargePanels.Any(x => x.IsVisible)) return;

        var player = GameController.Game.IngameState.Data.LocalPlayer;
        var playerRender = player?.GetComponent<Render>();
        if (playerRender == null) return;

        var playerPos = playerRender.Pos with { Z = playerRender.UnclampedHeight };
        var nearest = FindWisps(playerPos);
        if (nearest < 0)
        {
            _hadBuff = false;
            return;
        }

        var camera = GameController.IngameState.Camera;
        var playerScreen = camera.WorldToScreen(playerPos);
        var hasBuff = player.GetComponent<Buffs>()?.HasBuff(WispBuff) == true;
        var radius = Settings.Radius.Value * GridToWorld;
        var thickness = Settings.Thickness.Value;

        for (var w = 0; w < _wisps.Count; w++)
        {
            var center = _wisps[w];
            var inside = hasBuff && w == nearest;
            var color = inside ? Settings.InsideColor.Value : Settings.OutsideColor.Value;

            for (var i = 0; i < Segments; i++)
                _points[i] = camera.WorldToScreen(center + UnitCircle[i] * radius);

            if (Settings.FillCircle)
                Graphics.DrawConvexPolyFilled(_points, Color.FromArgb(Settings.FillOpacity.Value, color));

            for (var i = 0; i < Segments; i++)
                Graphics.DrawLine(_points[i], _points[(i + 1) % Segments], thickness, color);

            var target = center;
            var offset = new Vector3(playerPos.X - center.X, playerPos.Y - center.Y, 0);
            var distance = offset.Length();
            if (!inside && distance > radius)
                target += offset * (radius / distance);

            Graphics.DrawLine(playerScreen, camera.WorldToScreen(target), thickness, color);
        }

        _hadBuff |= hasBuff;
        if (Settings.ShowBuffWarning && _hadBuff && !hasBuff && MonstersAliveNear(_wisps[nearest]))
        {
            var size = Graphics.MeasureText(WarningText);
            Graphics.DrawTextWithBackground(WarningText, playerScreen - new Vector2(size.X / 2, 180),
                Settings.OutsideColor.Value, Color.Black);
        }
    }

    // Fills _wisps and returns the index of the one closest to the player, or -1 if there are none.
    private int FindWisps(Vector3 playerPos)
    {
        _wisps.Clear();
        var nearest = -1;
        var best = float.MaxValue;

        foreach (var entity in GameController.Entities)
        {
            if (!entity.IsValid || entity.Path?.StartsWith(WispPath, StringComparison.Ordinal) != true) continue;
            if (entity.GetComponent<Render>() is not { } render) continue;

            var position = render.Pos with { Z = render.UnclampedHeight };
            var distance = Vector3.DistanceSquared(position, playerPos);
            if (distance < best)
            {
                best = distance;
                nearest = _wisps.Count;
            }

            _wisps.Add(position);
        }

        return nearest;
    }

    private bool MonstersAliveNear(Vector3 wisp) =>
        GameController.Entities.Any(e =>
            e.IsValid && e.IsAlive && e.IsHostile && !e.IsHidden
            && e.GetComponent<Monster>() != null
            && e.Path?.Contains("Daemon", StringComparison.Ordinal) != true
            && e.GetComponent<Render>() is { } render
            && Vector2.Distance(new Vector2(render.Pos.X, render.Pos.Y), new Vector2(wisp.X, wisp.Y)) <= MonsterRange);
}
