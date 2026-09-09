using UnityEngine;

public static class UtilitiesMath
{
    
	public static float Square(float val)
	{
		return Mathf.Pow(val, 2f);  
	}


	public static float Cube(float val)
	{
		return Mathf.Pow(val, 3f);  
	}


	public static float Largest(float a, float b, float c)
	{
		//float result = Mathf.Max(a, Mathf.Max(b, c));
		//return result;
		return Mathf.Max(a, Mathf.Max(b, c));
	}





}
