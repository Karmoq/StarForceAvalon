using Unity.Entities;


namespace KAR.ECS.Rendering
{
	[UpdateInGroup(typeof(PresentationSystemGroup))]
	public class SpriteRenderingSystemGroup : ComponentSystemGroup { }
}