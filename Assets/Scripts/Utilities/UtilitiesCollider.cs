using UnityEngine;

public static class UtilitiesCollider
{

    public static float LargestBoundsExtent(Collider col)
    {
        Bounds bounds = col.bounds;
        Vector3 extents = bounds.extents;
		float largest_extent = UtilitiesMath.Largest(extents.x, extents.y, extents.z);
        return largest_extent;
    }

    public static float AverageBoundsExtent(Collider col)
    {
        Bounds b = col.bounds;
        Vector3 e = b.extents;
        return (e.x + e.y + e.z) / 3f;
    }


}
