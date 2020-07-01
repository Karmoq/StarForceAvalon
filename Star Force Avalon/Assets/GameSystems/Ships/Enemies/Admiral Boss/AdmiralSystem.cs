using KAR.ECS;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using KAR.ECS.Rendering.Animation;
using StarForce.Enemies;
using StarForce.FX;
using StarForce.Projectiles.Lasers;
using StarForce.Sound;
using TriggerActionSystem.Events;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Enemies.Bosses
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	public class AdmiralSystem : ComponentSystem, IGameEventListener<AdmiralEvent>
	{
		public static bool debug = false;

		#region Queries
		public EntityQuery admiralQuery;
		public EntityQuery partQuery;
		#endregion
		protected override void OnCreate()
		{
			admiralQuery = GetEntityQuery(typeof(AdmiralData));
			partQuery = GetEntityQuery(typeof(AdmiralPartData), typeof(PreviousParent));
		}

		protected override void OnStartRunning()
		{
			GameEventManager.RegisterListener<AdmiralEvent>(this);

		}
		protected override void OnStopRunning()
		{
			GameEventManager.UnregisterListener<AdmiralEvent>(this);
		}

		protected override void OnUpdate()
		{
			UpdateAdmiral();
		}

		private void UpdateAdmiral()
		{
			NativeArray<Entity> admiralArray = admiralQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<AdmiralData> admiralDataArray = admiralQuery.ToComponentDataArray<AdmiralData>(Allocator.TempJob);
			for (int i = 0; i < admiralArray.Length; i++)
			{
				Entity admiral = admiralArray[i];
				AdmiralData admiralData = admiralDataArray[i];

				switch (admiralData.phase)
				{
					case -1: // Wait one frame to guarantee all components are spawned
						admiralData.phase++;
						break;
					case 0: // Components get intialized
						admiralData = Initialize(admiral, admiralData);
						break;
					case 1: // Waiting phase - Wait for dialogue
							// Triggered by TAS
						break;
					case 2: // Initial Phase - Destroy core shield hinges
						admiralData = UpdateCoreShieldDeployed(admiral, admiralData);
						break;
					case 3: // Cores shield is unhinged - Pull away core shields
						admiralData = UpdateCoreShieldUnhinged(admiral, admiralData);
						break;
					case 4: // Leg shields are deployed - Destroy leg shield hinges
						admiralData = UpdateLegShields(admiral, admiralData);
						break;
					case 6: // Leg shields are removed - Destroy Legs
						admiralData = UpdateLegs(admiral, admiralData);
						break;
					case 7: // Waiting for dialogue
							// Triggered by TAS
						break;
					case 8:
						admiralData = AdmiralDie(admiral, admiralData);
						break;
				}

				admiralData = UpdateLasers(admiral, admiralData);
				EntityManager.SetComponentData(admiral, admiralData);
			}

			admiralArray.Dispose();
			admiralDataArray.Dispose();
		}

		#region Initialize
		private AdmiralData Initialize(Entity admiral, AdmiralData admiralData)
		{
			NativeArray<Entity> partArray = partQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<AdmiralPartData> partDataArray = partQuery.ToComponentDataArray<AdmiralPartData>(Allocator.TempJob);

			for (int i = 0; i < partArray.Length; i++)
			{
				Entity part = partArray[i];
				AdmiralPartData partData = partDataArray[i];

				switch (partData.part)
				{
					#region Core
					case AdmiralPart.Core:
						admiralData.core = part;
						break;
					case AdmiralPart.CoreShield:
						admiralData.coreShield = part;
						break;
					case AdmiralPart.CoreShieldHinge:
						if (partData.variation == 0)
						{
							admiralData.upperCoreShieldHinge = part;
							SetName(part, "Upper Core Shield Hinge");
						}
						else
						{
							admiralData.lowerCoreShieldHinge = part;
							SetName(part, "Lower Core Shield Hinge");
						}
						break;
					#endregion
					#region Leg Shields
					case AdmiralPart.LegShield:
						if (partData.variation == 0)
						{
							admiralData.upperLegShield = part;
							SetName(part, "Upper Leg Shield");
						}
						else
						{
							admiralData.lowerLegShield = part;
							SetName(part, "Lower Leg Shield");
						}
						break;
					case AdmiralPart.LegShieldHinge:
						if (partData.variation == 0)
						{
							admiralData.upperLegShieldHinge = part;
							SetName(part, "Upper Leg Shield Hinge");
						}
						else
						{
							admiralData.lowerLegShieldHinge = part;
							SetName(part, "Lower Leg Shield Hinge");
						}
						break;
					#endregion
					#region Legs
					case AdmiralPart.Leg:
						if (partData.variation == 0)
						{
							admiralData.upperLeg = part;
							SetName(part, "Upper Leg");
						}
						else
						{
							admiralData.lowerLeg = part;
							SetName(part, "Lower Leg");
						}
						break;
					case AdmiralPart.LegHinge:
						if (partData.variation == 0)
						{
							admiralData.upperLegHinge = part;
							SetName(part, "Upper Leg Hinge");
						}
						else
						{
							admiralData.lowerLegHinge = part;
							SetName(part, "Lower Leg Hinge");
						}
						break;
					#endregion
					#region Laser
					case AdmiralPart.Laser:
						if (partData.variation == 0)
						{
							admiralData.upperLaser = part;
							EnableLaser(admiralData.upperLaser, false);
							SetName(part, "Upper Laser");
						}
						else
						{

							admiralData.lowerLaser = part;
							EnableLaser(admiralData.lowerLaser, false);
							SetName(part, "Lower Laser");
						}
						break;
						#endregion
				}
			}
			partArray.Dispose();
			partDataArray.Dispose();

			SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
			AkSoundEngine.PostEvent("Boss_Breathe", soundObject);
			admiralData.phase++;
			return admiralData;
		}

		#endregion

		#region Phases
		// PHase 1 - Preparation Phase (Triggered by TAS)
		private AdmiralData StartPhase2(Entity admiral, AdmiralData admiralData) // once
		{
			admiralData.phase = 2;
			SetHingeStatus(admiralData.upperCoreShieldHinge, Status.Active);
			SetHingeStatus(admiralData.lowerCoreShieldHinge, Status.Active);
			if (debug) Debug.Log("Started Phase 2");
			return admiralData;
		}

		// Phase 2 - Destroy Core shield hinges
		private AdmiralData UpdateCoreShieldDeployed(Entity admiral, AdmiralData admiralData)
		{
			HingeData upperCoreHingeData = EntityManager.GetComponentData<HingeData>(admiralData.upperCoreShieldHinge);
			HingeData lowerCoreHingeData = EntityManager.GetComponentData<HingeData>(admiralData.lowerCoreShieldHinge);

			EnableLaser(admiralData.upperLaser, true);
			EnableLaser(admiralData.lowerLaser, true);

			// Complete Phase
			if (upperCoreHingeData.status == Status.Destroyed && lowerCoreHingeData.status == Status.Destroyed)
			{
				// Make core shield pullable
				EntityManager.AddComponentData(admiralData.coreShield, new PullableData() { type = UpgradeType.None });

				SpriteAnimationData spriteAnimation = EntityManager.GetComponentData<SpriteAnimationData>(admiralData.coreShield);
				spriteAnimation.currentTime = 1;
				EntityManager.SetComponentData(admiralData.coreShield, spriteAnimation);

				// set original position for comparison in next phase
				admiralData.coreShieldOriginalPosition = (Vector3)EntityManager.GetComponentData<LocalToWorld>(admiralData.coreShield).Position;

				SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				AkSoundEngine.PostEvent("Boss_Shield_Disabled", soundObject);
				admiralData.phase++;
				if (debug) Debug.Log("Core Shield Deployed Phase Completed");

				// -> CoreShieldUnhinged
			}
			return admiralData;
		}

		// Phase 3 - Core shield hinges are destroyed, player has to pull away core shield
		private AdmiralData UpdateCoreShieldUnhinged(Entity admiral, AdmiralData admiralData)
		{
			Vector3 coreShieldPosition = EntityManager.GetComponentData<LocalToWorld>(admiralData.coreShield).Position;

			// Calculate how far the core shield has moved
			Vector2 diff = (Vector2)coreShieldPosition - admiralData.coreShieldOriginalPosition;

			// Complete Phase
			if (diff.magnitude > 100)
			{
				EntityManager.RemoveComponent<PullableData>(admiralData.coreShield); // Make it not pullable
				EntityManager.AddComponentData<Gravity2DData>(admiralData.coreShield, new Gravity2DData() { acceleration = Vector2.down * 100 }); // Add Gravity
																																				  // EntityManager.SetComponentData<VelocityData>(admiralData.coreShield, new VelocityData() { Value = Vector3.zero }); // Set Velocity to zero

				// Prepare for next phase
				EnableLaser(admiralData.upperLaser, false); // Disable lasers
				EnableLaser(admiralData.lowerLaser, false); // Disable lasers

				SetHingeStatus(admiralData.upperLegShieldHinge, Status.Active); // Activate next hinge
				SetHingeStatus(admiralData.lowerLegShieldHinge, Status.Active); // Activate next hinge

				// Play leg shield movement sound
				SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				AkSoundEngine.PostEvent("Boss_MoveDown", soundObject);
				AkSoundEngine.PostEvent("Boss_MoveUp", soundObject);

				AkSoundEngine.PostEvent("Boss_Shield_Destroyed", soundObject);

				if (debug) Debug.Log("Core Shield Removal Completed");
				admiralData.phase++;
			}
			return admiralData;
		}

		// Phase 4 - Leg shields are deployed, player has to destroy hinges
		private AdmiralData UpdateLegShields(Entity admiral, AdmiralData admiralData)
		{

			#region Sprite Animation
			SpriteAnimationData upperLegShieldAnimation = EntityManager.GetComponentData<SpriteAnimationData>(admiralData.upperLegShield);
			SpriteAnimationData lowerLegShieldAnimation = EntityManager.GetComponentData<SpriteAnimationData>(admiralData.lowerLegShield);

			upperLegShieldAnimation.play = true;
			lowerLegShieldAnimation.play = true;

			EntityManager.SetComponentData(admiralData.upperLegShield, upperLegShieldAnimation);
			EntityManager.SetComponentData(admiralData.lowerLegShield, lowerLegShieldAnimation);
			#endregion

			HingeData upperLegShieldHingeData = EntityManager.GetComponentData<HingeData>(admiralData.upperLegShieldHinge);
			HingeData lowerLegShieldHingeData = EntityManager.GetComponentData<HingeData>(admiralData.lowerLegShieldHinge);

			// Play sound
			SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);

			// Update Upper Leg Shield
			bool upperDone = false;
			if (upperLegShieldHingeData.status == Status.Destroyed && !EntityManager.HasComponent<PullableData>(admiralData.upperLegShield))
			{
				AkSoundEngine.PostEvent("Boss_Shield_Disabled", soundObject);

				// Make LegShield pullable
				EntityUtility.SetOrAddComponentData(admiralData.upperLegShield, new PullableData() { type = UpgradeType.None });

				// Set position of upper legshield for later comparison
				admiralData.upperLegShieldOriginalPosition = EntityUtility.GetGlobalPosition(admiralData.upperLegShield);
				if (debug) Debug.Log("Lower Leg pullable");
			}
			else if (upperLegShieldHingeData.status == Status.Destroyed && EntityManager.HasComponent<PullableData>(admiralData.upperLegShield))
			{
				Vector2 upperLegShieldPosition = EntityUtility.GetGlobalPosition(admiralData.upperLegShieldHinge);
				float upperLegShieldDiff = (upperLegShieldPosition - admiralData.upperLegShieldOriginalPosition).magnitude;
				// Update position
				if (upperLegShieldDiff > 30)
				{
					AddPhysics(admiralData.upperLegShield);
					EnableLaser(admiralData.upperLaser, true);
					upperDone = true;
					AkSoundEngine.PostEvent("Boss_Shield_Destroyed", soundObject);
				}
			}

			// Update Lower Leg
			bool lowerDone = false;
			if (lowerLegShieldHingeData.status == Status.Destroyed && !EntityManager.HasComponent<PullableData>(admiralData.lowerLegShield))
			{
				AkSoundEngine.PostEvent("Boss_Shield_Disabled", soundObject);

				// Make LegShield pullable
				EntityUtility.SetOrAddComponentData(admiralData.lowerLegShield, new PullableData() { type = UpgradeType.None });

				// Set position of lower legshield for later comparison
				admiralData.lowerLegShieldOriginalPosition = EntityUtility.GetGlobalPosition(admiralData.lowerLegShield);
				if (debug) Debug.Log("Lower Leg pullable");
			}
			else if (lowerLegShieldHingeData.status == Status.Destroyed && EntityManager.HasComponent<PullableData>(admiralData.lowerLegShield))
			{
				Vector2 lowerLegShieldPosition = EntityUtility.GetGlobalPosition(admiralData.lowerLegShieldHinge);
				float lowerLegShieldDiff = (lowerLegShieldPosition - admiralData.lowerLegShieldOriginalPosition).magnitude;
				// Update position
				if (lowerLegShieldDiff > 30)
				{
					AddPhysics(admiralData.lowerLegShield);
					EnableLaser(admiralData.lowerLaser, true);
					lowerDone = true;

					AkSoundEngine.PostEvent("Boss_Shield_Destroyed", soundObject);
				}
			}

			if (lowerDone && upperDone)
			{
				SetHingeStatus(admiralData.upperLegHinge, Status.Active); // Enable leg hinge for destruction
				SetHingeStatus(admiralData.lowerLegHinge, Status.Active); // Enable leg hinge for destruction

				if (debug) Debug.Log("Leg Shields Removed");
				admiralData.phase = 6;
			}
			return admiralData;
		}

		// Phase 6 - Leg Shields are destroyed, player has to destroy leg hinges
		private AdmiralData UpdateLegs(Entity admiral, AdmiralData admiralData)
		{
			// Check Upper Leg Hinge
			HingeData upperLegHingeData = EntityManager.GetComponentData<HingeData>(admiralData.upperLegHinge);
			if (upperLegHingeData.status == Status.Destroyed && !EntityManager.HasComponent<Gravity2DData>(admiralData.upperLeg))
			{
				AddPhysics(admiralData.upperLeg);
				RectColliderData collider = EntityManager.GetComponentData<RectColliderData>(admiralData.upperLeg);
				collider.deactivated = true;
				EntityManager.SetComponentData(admiralData.upperLeg, collider);

				SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				AkSoundEngine.PostEvent("Boss_Leg_Destroyed", soundObject);
			}

			// Check Lower Leg Hinge
			HingeData lowerLegHingeData = EntityManager.GetComponentData<HingeData>(admiralData.lowerLegHinge);
			if (lowerLegHingeData.status == Status.Destroyed && !EntityManager.HasComponent<Gravity2DData>(admiralData.lowerLeg))
			{
				AddPhysics(admiralData.lowerLeg);

				RectColliderData collider = EntityManager.GetComponentData<RectColliderData>(admiralData.lowerLeg);
				collider.deactivated = true;
				EntityManager.SetComponentData(admiralData.lowerLeg, collider);

				SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				AkSoundEngine.PostEvent("Boss_Leg_Destroyed", soundObject);
			}

			// Complete Phase
			if (upperLegHingeData.status == Status.Destroyed && lowerLegHingeData.status == Status.Destroyed)
			{
				AddPhysics(admiralData.core);

				EnableLaser(admiralData.upperLaser, false);
				EnableLaser(admiralData.lowerLaser, false);

				GameEventManager.TriggerEvent(new TASGameEvent("Admiral Death"));
				if (debug) Debug.Log("Admiral Defeated");

				admiralData.phase++;
			}
			return admiralData;
		}

		// Phase 7 - Dialogue Take 6 - Handled by TAS

		// Phase 8 - Admiral Dies after talking to chiyori (Triggered by TAS)
		private AdmiralData AdmiralDie(Entity admiral, AdmiralData admiralData)
		{
			SoundData soundData = EntityManager.GetComponentData<SoundData>(admiral);
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
			AkSoundEngine.PostEvent("Boss_Breathe_Stop", soundObject);
			AkSoundEngine.PostEvent("Boss_Explode", soundObject);

			AddPhysics(admiral);

			for (int i = 0; i < 100; i++)
			{
				Vector3 randomPoint = new Vector3(
					UnityEngine.Random.Range(-150, 150),
					UnityEngine.Random.Range(-100, 0), 0);
				ExplosionPrefab.CreateFX(randomPoint, Random.Range(20, 30), true, Random.Range(0.0f, 5.0f));
			}
			admiralData.phase++;
			return admiralData;
		}
		#endregion

		#region Lasers
		private AdmiralData UpdateLasers(Entity admiral, AdmiralData admiralData)
		{
			if (admiralData.phase >= 2) // only when admiral started
			{
				admiralData.laserPosition = Mathf.Clamp(Mathf.Sin(Time.time * 2), -0.5f, 0.5f) + 0.5f;

				Translation upperTranslation = EntityManager.GetComponentData<Translation>(admiralData.upperLaser);
				upperTranslation.Value.y = 20 + (20 * admiralData.laserPosition);
				EntityManager.SetComponentData(admiralData.upperLaser, upperTranslation);

				Translation lowerTranslation = EntityManager.GetComponentData<Translation>(admiralData.lowerLaser);
				lowerTranslation.Value.y = -(20 + (20 * admiralData.laserPosition));
				EntityManager.SetComponentData(admiralData.lowerLaser, lowerTranslation);
			}
			return admiralData;
		}
		#endregion

		#region Utility
		private void UpdateAdmiralRect(Entity admiral, float targetPosition)
		{
			RectColliderData pushBackRect = EntityManager.GetComponentData<RectColliderData>(admiral);
			float diff = targetPosition - pushBackRect.position.x;
			pushBackRect.position.x += Mathf.Clamp(diff, -1, 1) * 30 * Time.deltaTime;
			pushBackRect.position.x = Mathf.Max(pushBackRect.position.x, targetPosition);
			EntityManager.SetComponentData(admiral, pushBackRect);
		}

		private void AddPhysics(Entity entity)
		{
			EntityUtility.SetOrAddComponentData(entity, new Gravity2DData() { acceleration = Vector2.down * 100 });
			// EntityUtility.RemoveSafeComponentData<PullableData>(entity);
			EntityUtility.RemoveSafeComponentData<PreviousParent>(entity);
		}

		public void SetName(Entity entity, string name)
		{
#if UNITY_EDITOR
			EntityManager.SetName(entity, name);
#endif
		}

		private void EnableLaser(Entity laser, bool shooting)
		{
			LaserData laserData = EntityManager.GetComponentData<LaserData>(laser);
			laserData.shooting = shooting;
			EntityManager.SetComponentData(laser, laserData);
		}

		private void SetHingeStatus(Entity hinge, Status status)
		{
			HingeData hingeData = EntityManager.GetComponentData<HingeData>(hinge);
			hingeData.status = status;
			EntityManager.SetComponentData(hinge, hingeData);
		}
		#endregion

		public void OnGameEvent(AdmiralEvent gameEvent)
		{
			NativeArray<Entity> admiralArray = admiralQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<AdmiralData> admiralDataArray = admiralQuery.ToComponentDataArray<AdmiralData>(Allocator.TempJob);
			for (int i = 0; i < admiralArray.Length; i++)
			{
				Entity admiral = admiralArray[i];
				AdmiralData admiralData = admiralDataArray[i];

				switch (gameEvent.type)
				{
					case AdmiralEvent.Type.Start:
						admiralData = StartPhase2(admiral, admiralData);
						break;
					case AdmiralEvent.Type.Die:
						admiralData.phase = 8;
						break;
					case AdmiralEvent.Type.Destroy:
						EntityManager.AddComponentData(admiral, new DestroyData());
						break;
				}

				EntityManager.SetComponentData(admiral, admiralData);
			}
			admiralArray.Dispose();
			admiralDataArray.Dispose();
		}
	}

	public class AdmiralEvent : GameEvent
	{
		public Type type;
		public enum Type
		{
			Start,
			Die,
			Destroy
		}
	}
}