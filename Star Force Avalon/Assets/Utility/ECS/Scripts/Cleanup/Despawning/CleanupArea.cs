
using UnityEngine;

namespace KAR.ECS.Cleanup
{
	[CreateAssetMenu(fileName = "New CleanupArea", menuName = "Assets/Level/CleanupArea")]
	public class CleanupArea : ScriptableObject
	{
		public Bounds bounds;
		public bool Contains(Vector3 position)
		{
			return bounds.Contains(position);
		}
	}
}