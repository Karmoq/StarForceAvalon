using System;
using KAR.ECS;
using KAR.ECS.Physics;
using StarForce.Enemies;
using StarForce.Ships.Player;
using StarForce.Sound;
using TriggerActionSystem.Events;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Enemies
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	public class StomperSystem : ComponentSystem, IGameEventListener<StomperEvent>
	{
		public EntityQuery stomperQuery;
		public EntityQuery playerQuery;

		public static Entity activeSingleton = Entity.Null;
		protected override void OnCreate()
		{
			stomperQuery = GetEntityQuery(typeof(StomperData), typeof(Translation), typeof(FactionData), typeof(VelocityData));
			playerQuery = GetEntityQuery(typeof(PlayerData), typeof(Translation), typeof(FactionData), typeof(RectColliderData));
		}

		protected override void OnStartRunning()
		{
			GameEventManager.RegisterListener<StomperEvent>(this);
		}
		protected override void OnStopRunning()
		{
			GameEventManager.UnregisterListener<StomperEvent>(this);
		}

		protected override void OnUpdate()
		{
			UpdateStomper();
			UpdateCollision();
		}

		#region Update
		private void UpdateStomper()
		{
			NativeArray<Entity> stomperArray = stomperQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> stomperTranslationArray = stomperQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<VelocityData> stomperVelocityArray = stomperQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<StomperData> stomperDataArray = stomperQuery.ToComponentDataArray<StomperData>(Allocator.TempJob);
			NativeArray<FactionData> stomperFactionArray = stomperQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);

			NativeArray<PlayerData> playerDataArray = playerQuery.ToComponentDataArray<PlayerData>(Allocator.TempJob);
			NativeArray<FactionData> playerFactionArray = playerQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<Translation> playerTranslationArray = playerQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<RectColliderData> playerColliderArray = playerQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);

			UpdateSingletonStomper();

			for (int i = 0; i < stomperArray.Length; i++)
			{
				Entity stomper = stomperArray[i];
				StomperData stomperData = stomperDataArray[i];
				FactionData stomperFaction = stomperFactionArray[i];
				Translation stomperTranslation = stomperTranslationArray[i];
				VelocityData stomperVelocity = stomperVelocityArray[i];

				if (stomperData.openedPosition == 0)
				{
					stomperData.openedPosition = stomperTranslation.Value.y;
				}

				#region Update Trigger
				if (!stomperData.disabled)
				{
					if (stomperData.state == StomperState.Opened)
					{
						if (stomperData.triggerMode == StomperMode.Player)
						{
							if (activeSingleton == Entity.Null)
							{
								Rect stomperTrigger = CollisionDetectionSystem.GetRect((Vector3)stomperTranslation.Value, stomperData.triggerSize);
								for (int a = 0; a < playerDataArray.Length; a++)
								{
									PlayerData playerData = playerDataArray[a];
									FactionData playerFaction = playerFactionArray[a];
									Translation playerTranslation = playerTranslationArray[a];
									RectColliderData playerCollider = playerColliderArray[a];
									if (playerFaction.faction != stomperFaction.faction)
									{
										Rect playerRect = CollisionDetectionSystem.GetRect(playerCollider, playerTranslation);
										if (stomperTrigger.Overlaps(playerRect))
										{
											stomperData.state = StomperState.Closing;
											activeSingleton = stomper;
										}
									}
								}
							}
							else
							{
								Vector3 singletonPosition = EntityUtility.GetGlobalPosition(activeSingleton);
								Vector3 stomperPosition = EntityUtility.GetGlobalPosition(stomper);
								float diff = Mathf.Abs(stomperPosition.x - singletonPosition.x);
								if (diff < 5)
								{
									stomperData.state = StomperState.Closing;
								}
							}
						}
						else if (stomperData.triggerMode == StomperMode.Screen)
						{
							if (EntityUtility.GetGlobalPosition(stomper).x + stomperData.triggerPosition.x <= 240)
							{
								stomperData.state = StomperState.Closing;
							}
						}
					}
				}
				#endregion

				stomperData = UpdateStomper(stomper, stomperData, stomperTranslation);

				stomperVelocity.Value.y = stomperData.currentSpeed;

				EntityManager.SetComponentData(stomper, stomperData);
				EntityManager.SetComponentData(stomper, stomperTranslation);
				EntityManager.SetComponentData(stomper, stomperVelocity);
			}

			stomperArray.Dispose();
			stomperTranslationArray.Dispose();
			stomperVelocityArray.Dispose();
			stomperDataArray.Dispose();
			stomperFactionArray.Dispose();

			playerDataArray.Dispose();
			playerFactionArray.Dispose();
			playerTranslationArray.Dispose();
			playerColliderArray.Dispose();
		}
		private StomperData UpdateStomper(Entity stomper, StomperData stomperData, Translation translation)
		{
			switch (stomperData.state)
			{
				case StomperState.Closing:
					if (stomperData.closeTimer == stomperData.closeDelay && EntityManager.HasComponent<SoundData>(stomper))
					{
						SoundData soundData = EntityManager.GetComponentData<SoundData>(stomper);
						GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
						AkSoundEngine.PostEvent("Stomper_StartClosing", soundObject);
					}
					if (stomperData.closeTimer < 0)
					{
						stomperData = CloseStomper(stomper, stomperData, translation);
					}
					else
					{
						stomperData.closeTimer -= Time.deltaTime;
					}
					break;
				case StomperState.Closed:
					// Point of Impact
					if (stomperData.openTimer == stomperData.openDelay && EntityManager.HasComponent<SoundData>(stomper))
					{
						SoundData soundData = EntityManager.GetComponentData<SoundData>(stomper);
						GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
						AkSoundEngine.PostEvent("Stomper_Wump", soundObject);
					}
					stomperData.openTimer -= Time.deltaTime;
					if (stomperData.openTimer <= 0)
					{
						stomperData.state = StomperState.Opening;
						if (activeSingleton == stomper) activeSingleton = Entity.Null;
					}
					break;
				case StomperState.Opening:
					if (stomperData.openTimer == stomperData.openDelay && EntityManager.HasComponent<SoundData>(stomper))
					{
						SoundData soundData = EntityManager.GetComponentData<SoundData>(stomper);
						GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
						AkSoundEngine.PostEvent("Stomper_StartOpening", soundObject);
					}
					stomperData = OpenStomper(stomper, stomperData, translation);
					break;
			}
			return stomperData;
		}
		public StomperData CloseStomper(Entity stomper, StomperData stomperData, Translation translation)
		{
			float currentPosition = translation.Value.y;
			float delta = stomperData.closedPosition - currentPosition;
			float distance = Mathf.Abs(delta);

			stomperData.currentSpeed += stomperData.acceleration * Mathf.Sign(delta) * Time.deltaTime;

			float nextPosition = currentPosition + (stomperData.currentSpeed * Time.deltaTime); // Position next frame

			if (stomperData.currentSpeed > 0) // Stomper is going up
			{
				if (nextPosition >= stomperData.closedPosition)
				{
					currentPosition = stomperData.closedPosition;
					stomperData.currentSpeed = 0;
					stomperData.state = StomperState.Closed;
					stomperData.closeTimer = stomperData.closeDelay;

					ScreenshakeController.CreateShake(2, 0.5f);
				}
			}
			else // Stomper is going down
			{
				if (nextPosition <= stomperData.closedPosition)
				{
					currentPosition = stomperData.closedPosition;
					stomperData.currentSpeed = 0;
					stomperData.state = StomperState.Closed;
					stomperData.closeTimer = stomperData.closeDelay;

					ScreenshakeController.CreateShake(2, 0.5f);
				}
			}

			translation.Value.y = currentPosition;
			EntityManager.SetComponentData(stomper, translation);

			return stomperData;
		}
		public StomperData OpenStomper(Entity stomper, StomperData stomperData, Translation translation)
		{
			float currentPosition = translation.Value.y;
			float delta = stomperData.openedPosition - currentPosition;
			float distance = Mathf.Abs(delta);

			stomperData.currentSpeed = stomperData.openSpeed * Mathf.Sign(delta);

			float nextPosition = currentPosition + (stomperData.currentSpeed * Time.deltaTime); // Position next frame

			if (stomperData.currentSpeed > 0) // Stomper is going up
			{
				if (nextPosition >= stomperData.openedPosition)
				{
					currentPosition = stomperData.openedPosition;
					stomperData.currentSpeed = 0;
					stomperData.state = StomperState.Opened;
					stomperData.openTimer = stomperData.openDelay;
				}
			}
			else // Stomper is going down
			{

				if (nextPosition <= stomperData.openedPosition)
				{
					currentPosition = stomperData.openedPosition;
					stomperData.currentSpeed = 0;
					stomperData.state = StomperState.Opened;
					stomperData.openTimer = stomperData.openDelay;
				}
			}

			translation.Value.y = currentPosition;
			EntityManager.SetComponentData(stomper, translation);

			return stomperData;
		}
		#endregion

		public void UpdateSingletonStomper()
		{
			try
			{
				if (activeSingleton != Entity.Null && activeSingleton != null)
				{
					StomperData singletonData = EntityManager.GetComponentData<StomperData>(activeSingleton);
					if (singletonData.state == StomperState.Closed) activeSingleton = Entity.Null;
				}
			}
			catch (Exception e)
			{
				Debug.Log(e.ToString() + " - " + activeSingleton);
			}
		}

		#region Collide
		public void UpdateCollision()
		{
			NativeArray<Entity> entityArray = stomperQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<StomperData> stomperDataArray = stomperQuery.ToComponentDataArray<StomperData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				StomperData stomperData = stomperDataArray[i];

				var collisions = CollisionDetectionSystem.GetCollisions(entity); // Get the collisions for this entity
				foreach (var collision in collisions)
				{
					if (collision.collidee != Entity.Null) // Did it collide with an entity?
					{
						if (EntityManager.HasComponent<PlayerData>(collision.collidee)) // Does the collided entity have a playerdata?
						{
							HealthData healthData = EntityManager.GetComponentData<HealthData>(collision.collidee);
							healthData.damageLastFrame += 1;
							EntityManager.SetComponentData(collision.collidee, healthData);

							PlayerUpdateSystem.PlayHitSound(collision.collidee);
							if (CollisionDetectionSystem.debug) Debug.Log("Took instant death damage from stomper");
						}
					}
				}
			}

			entityArray.Dispose();
			stomperDataArray.Dispose();
		}
		#endregion

		public void OnGameEvent(StomperEvent gameEvent)
		{
			Debug.Log("Triggered");
			if (gameEvent.type == StomperEvent.Type.OpenAll)
			{
				NativeArray<Entity> stomperArray = stomperQuery.ToEntityArray(Allocator.TempJob);
				NativeArray<StomperData> stomperDataArray = stomperQuery.ToComponentDataArray<StomperData>(Allocator.TempJob);
				for (int i = 0; i < stomperArray.Length; i++)
				{
					Entity stomper = stomperArray[i];
					StomperData stomperData = stomperDataArray[i];
					stomperData.openTimer = 0;
					stomperData.state = StomperState.Opening;
					stomperData.disabled = true;
					EntityManager.SetComponentData(stomper, stomperData);
				}
				stomperArray.Dispose();
				stomperDataArray.Dispose();

				activeSingleton = Entity.Null;

				AkSoundEngine.PostEvent("Stomper_OpenAll", SoundManager.musicObject);
			}
		}
	}

	public class StomperEvent : GameEvent
	{
		public Type type;

		public enum Type
		{
			CloseAll,
			OpenAll,
		}
	}
}