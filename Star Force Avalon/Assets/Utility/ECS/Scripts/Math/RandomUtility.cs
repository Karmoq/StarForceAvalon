using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace KAR.ECS
{
	public class RandomUtility : EntityUtility
	{
		private static Random random;
		static RandomUtility()
		{
			random = new Random((uint)3141592653);
		}

		#region Position
		public static void SetPositionInSphere(Entity entity, float range, float3 center)
		{
			Translation translation = new Translation()
			{
				Value = center + (random.NextFloat3Direction() * random.NextFloat(range))
			};
			SetOrAddComponentData(entity, translation);
		}

		public static void SetPositionInSphere(NativeArray<Entity> entities, float range, float3 center)
		{
			for (int i = 0; i < entities.Length; ++i)
			{
				SetPositionInSphere(entities[i], range, center);
			}
		}
		#endregion
	}
}