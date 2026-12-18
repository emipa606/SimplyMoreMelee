using UnityEngine;
using Verse;

namespace SimplyMoreMelee;

public class CompProperties_OversizedWeapon : CompProperties
{
    private readonly Vector3 eastOffset = Vector3.zero;
    private readonly Vector3 northOffset = Vector3.zero;
    private readonly Vector3 southOffset = Vector3.zero;
    private readonly Vector3 westOffset = Vector3.zero;

    public CompProperties_OversizedWeapon()
    {
        compClass = typeof(CompOversizedWeapon);
    }

    public Vector3 OffsetFromRotation(Rot4 rotation)
    {
        if (rotation == Rot4.North)
        {
            return northOffset;
        }

        if (rotation == Rot4.East)
        {
            return eastOffset;
        }

        return rotation == Rot4.West ? westOffset : southOffset;
    }
}