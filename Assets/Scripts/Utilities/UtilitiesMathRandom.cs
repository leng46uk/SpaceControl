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
        return Random.value < 0.5f ? -1f : 1f;
    }


	public static int Sign_int()
	{
		//
		// Returns random sign as an int
		//
		return Random.Range(0, 2) == 0 ? -1 : 1;
	}


	public static Vector3 Tangent(Vector3 normal)
	{
		Vector3 v = Random.onUnitSphere;
		Vector3 tangent = Vector3.ProjectOnPlane(v, normal);

		if (tangent.sqrMagnitude < 0.0001f)
			tangent = Vector3.Cross(normal, Vector3.right);

		return tangent.normalized;
	}


}