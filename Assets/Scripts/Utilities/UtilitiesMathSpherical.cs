using UnityEngine;

public static class UtilitiesMathSpherical
{

	public static float SurfaceArcLength(Vector3 surfacePointA, Vector3 surfacePointB, float radius)
	{
		// Normalize to get direction vectors from sphere center
		Vector3 a = surfacePointA.normalized;
		Vector3 b = surfacePointB.normalized;

		// Clamp to avoid NaNs from floating point drift
		float dot = Mathf.Clamp(Vector3.Dot(a, b), -1f, 1f);

		// Central angle (radians)
		float angle = Mathf.Acos(dot);

		// Arc length = r * θ
		float arc_length = radius * angle;
		return arc_length;
	}
    

}
