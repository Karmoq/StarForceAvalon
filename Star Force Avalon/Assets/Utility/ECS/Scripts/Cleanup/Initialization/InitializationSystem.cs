using KAR.ECS.Rendering;
using Unity.Entities;

namespace KAR.ECS
{
	[UpdateInGroup(typeof(InitializationSystemGroup))]
	public class InitializationSystem : ComponentSystem
	{
		public EntityQuery rendererQuery;


		protected override void OnCreate()
		{

			rendererQuery = GetEntityQuery(typeof(SpriteRendererData));
		}
		protected override void OnUpdate()
		{
			InitSpriteRenderers();

		}
		private void InitSpriteRenderers()
		{
		}
	}
}