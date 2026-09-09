using UnityEngine;

public static class UtilitiesVector3
{

	public static bool CheckPointsAreWithinRange(Vector3 pos1, Vector3 pos2, float range)
    {
		//Vector3 bc_pos = bc.transform.position;

		//Vector3 cam_pos = _camera.transform.position;
		//Vector3 cam_surface_pos = WorldSurfaceSphereController.Instance.CalcSurfaceNormal(_camera.transform.position);
		float dist = Vector3.Distance(pos1, pos2);

		//float surface_rad = WorldSurfaceSphereController.Instance.Radius;
		//float cull_dist = surface_rad / 1f;

		//bool is_visible = true;
		bool within_range = true;
		//
		if(dist > range)
		{
			within_range = false;
		}

		return within_range;
	}


}
