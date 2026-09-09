using UnityEngine;

public static class UtilitiesMathRandom
{
	/// <summary>
	/// 
	/// 	Returns random sign as a float  >>  +1f or -1f
	/// 
	/// </summary>
    public static float Sign_float()
    {
        return UnityEngine.Random.value < 0.5f ? -1f : 1f;
    }


	public static int Sign_int()
	{
		//
		// Returns random sign as an int
		//
		return UnityEngine.Random.Range(0, 2) == 0 ? -1 : 1;
	}


	public static Vector3 Tangent(Vector3 normal)
	{
		Vector3 v = UnityEngine.Random.onUnitSphere;
		Vector3 tangent = Vector3.ProjectOnPlane(v, normal);

		if (tangent.sqrMagnitude < 0.0001f)
			tangent = Vector3.Cross(normal, Vector3.right);

		return tangent.normalized;
	}


	public static float RandomRange_float(System.Random scopedSystemRandom, float min, float max)
	{
		return (float)(min + scopedSystemRandom.NextDouble() * (max - min));
	}


	public static Vector3 RandomDirectionOnSphere(System.Random scopedRandom)
	{
		float z = (float)(scopedRandom.NextDouble() * 2.0 - 1.0);

		float angle = (float)(scopedRandom.NextDouble() * Mathf.PI * 2.0);

		float radius = Mathf.Sqrt(1f - z * z);

		Vector3 dir = new Vector3( radius * Mathf.Cos(angle), radius * Mathf.Sin(angle), z);
		return dir;
	}


}