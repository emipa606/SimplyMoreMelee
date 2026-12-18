using HarmonyLib;
using UnityEngine;
using Verse;

namespace SimplyMoreMelee;

[HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
internal static class PawnRenderUtility_DrawEquipmentAiming
{
    public static bool Prefix(Thing eq, Vector3 drawLoc, float aimAngle)
    {
        var comp = eq.TryGetComp<CompOversizedWeapon>();
        if (comp == null)
        {
            return true;
        }

        var wielder = (eq.ParentHolder as Pawn_EquipmentTracker)?.pawn;
        if (wielder == null)
        {
            return true;
        }

        var flip = false;
        var angle = aimAngle - 90f;
        switch (aimAngle)
        {
            case > 20f and < 160f:
                angle += eq.def.equippedAngleOffset;
                break;
            case > 200f and < 340f:
                flip = true;
                angle -= 180f;
                angle -= eq.def.equippedAngleOffset;
                break;
            default:
                angle += eq.def.equippedAngleOffset;
                break;
        }

        angle %= 360f;
        var matSingle = eq.Graphic is Graphic_StackCount stackCount
            ? stackCount.SubGraphicForStackCount(1, eq.def).MatSingle
            : eq.Graphic.MatSingle;
        var size = new Vector3(eq.def.graphicData.drawSize.x, 1f, eq.def.graphicData.drawSize.y);
        var offset = comp.Props?.OffsetFromRotation(wielder.Rotation) ?? Vector3.zero;
        var matrix = Matrix4x4.TRS(drawLoc + offset, Quaternion.AngleAxis(angle, Vector3.up), size);
        Graphics.DrawMesh(flip ? MeshPool.plane10Flip : MeshPool.plane10, matrix, matSingle, 0);
        return false;
    }
}