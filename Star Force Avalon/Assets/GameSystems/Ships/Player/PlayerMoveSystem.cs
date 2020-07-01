using System.Collections.Generic;
using KAR.ECS.Physics;
using KAR.Systems;
using StarForce.Movement;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Player
{
	// TODO: This might be more efficient with better (combined) queries
	// TODO: Jobify this?

	[UpdateInGroup(typeof(MovementUpdateGroup))]
	[UpdateBefore(typeof(MoveSystem))]
	public class PlayerMoveSystem : ComponentSystem
	{
		static Dictionary<int, InputSetting> inputSettings;
		protected override void OnCreate()
		{
			inputSettings = Config.GetIndexSettings<InputSetting>();

			inputDataQuery = GetEntityQuery(typeof(InputData));
			velocityQuery = GetEntityQuery(
				typeof(InputData),
				typeof(RectColliderData),
				typeof(VelocityData),
				typeof(ShipData),
				typeof(Translation),
				typeof(PlayerData)
			);
		}

		protected override void OnUpdate()
		{
			UpdateInput();
			UpdateVelocity();
		}

		#region Update Input
		public EntityQuery inputDataQuery;

		private void UpdateInput()
		{
			UpdateInputMode();
			NativeArray<Entity> entities = inputDataQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<InputData> inputDataArray = inputDataQuery.ToComponentDataArray<InputData>(Allocator.TempJob);

			for (int i = 0; i < entities.Length; ++i)
			{

				Entity entity = entities[i];
				InputData inputData = inputDataArray[i];

				if (InputSystem.inputMode != InputMode.Touch)
				{
					UpdateWithKeyInput(entity, inputData, i);
				}
				else
				{
					UpdateWithTouch(entity, inputData, i);
				}
			}
			inputDataArray.Dispose();
			entities.Dispose();
		}

		private void UpdateWithKeyInput(Entity entity, InputData inputData, int i)
		{
			InputSetting setting;
			if (inputSettings.TryGetValue((int)InputSystem.inputMode, out setting))
			{
				inputData.horizontalAxis = Input.GetAxis(setting.horizontalAxisName) + Input.GetAxis(setting.horizontalAxisNameAlt);
				inputData.verticalAxis = Input.GetAxis(setting.verticalAxisName) + Input.GetAxis(setting.verticalAxisNameAlt);

				inputData.horizontalAxis += Input.GetKey(setting.rightKey) ? 1 : 0;
				inputData.horizontalAxis -= Input.GetKey(setting.leftKey) ? 1 : 0;
				inputData.verticalAxis += Input.GetKey(setting.upKey) ? 1 : 0;
				inputData.verticalAxis -= Input.GetKey(setting.downKey) ? 1 : 0;

				inputData.horizontalAxis = Mathf.Clamp(inputData.horizontalAxis, -1, 1);
				inputData.verticalAxis = Mathf.Clamp(inputData.verticalAxis, -1, 1);

				inputData.shootButton = Input.GetAxis(setting.shootButton) > 0 || Input.GetKey(setting.shootKey);

				inputData.tractorButton = Input.GetAxis(setting.tractorButton) > 0 || Input.GetKey(setting.tractorKey);

				#region Switch Axis
				float switchWeapon = Input.GetAxis(setting.switchWeaponAxis);
				switchWeapon += Input.GetKeyDown(setting.nextWeaponKey) ? 1 : 0;
				switchWeapon -= Input.GetKeyDown(setting.prevWeaponKey) ? 1 : 0;

				if (switchWeapon != 0)
				{
					if (inputData.switchedWeapon)
					{
						inputData.switchWeaponAxis = 0;
					}
					else
					{
						inputData.switchWeaponAxis = Mathf.RoundToInt(switchWeapon);
						inputData.switchWeaponAxis = Mathf.Clamp(inputData.switchWeaponAxis, -1, 1);
						inputData.switchedWeapon = true;
					}
				}
				else
				{
					inputData.switchedWeapon = false;
					inputData.switchWeaponAxis = 0;
				}

				float switchFormation = Input.GetAxis(setting.switchFormationAxis);
				switchFormation += Input.GetKeyDown(setting.nextFormationKey) ? 1 : 0;
				switchFormation -= Input.GetKeyDown(setting.prevFormationKey) ? 1 : 0;

				if (switchFormation != 0)
				{
					if (inputData.switchedFormation)
					{
						inputData.switchFormationAxis = 0;
					}
					else
					{
						inputData.switchFormationAxis = Mathf.RoundToInt(switchFormation);
						inputData.switchFormationAxis = Mathf.Clamp(inputData.switchFormationAxis, -1, 1);
						inputData.switchedFormation = true;
					}
				}
				else
				{
					inputData.switchedFormation = false;
					inputData.switchFormationAxis = 0;
				}
				#endregion
			}
			EntityManager.SetComponentData(entity, inputData);
		}

		private void UpdateWithTouch(Entity entity, InputData inputData, int i)
		{
			if (TouchInput.singleton.positionIsTouched)
			{
				Translation translation = EntityManager.GetComponentData<Translation>(entity);
				Vector2 difference = TouchInput.singleton.playerTargetPosition - (Vector2)(Vector3)translation.Value;
				difference *= 0.1f;
				difference = Vector2.ClampMagnitude(difference, 1);


				inputData.horizontalAxis = difference.x;
				inputData.verticalAxis = difference.y;

			}
			else
			{
				inputData.horizontalAxis = 0;
				inputData.verticalAxis = 0;
			}

			inputData.shootButton = TouchInput.singleton.shooting;
			inputData.tractorButton = TouchInput.singleton.tractorBeam;

			inputData.switchWeaponAxis = TouchInput.singleton.switchWeapon ? 1 : 0;
			inputData.switchedWeapon = inputData.switchFormationAxis != 0;

			EntityManager.SetComponentData(entity, inputData);
		}


		// TODO: Update this for multiplayer
		public void UpdateInputMode()
		{
			if (Input.GetKeyDown(KeyCode.B))
			{
				InputSystem.inputMode = InputMode.Arcade;
			}
			else if (Input.GetKeyDown(KeyCode.Space))
			{
				InputSystem.inputMode = InputMode.KeyboardOrNintendoPro;
			}
		}
		#endregion

		#region UpdateVelocity
		EntityQuery velocityQuery;
		public void UpdateVelocity()
		{
			NativeArray<Entity> entityArray = velocityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<InputData> inputDataArray = velocityQuery.ToComponentDataArray<InputData>(Allocator.TempJob);
			NativeArray<RectColliderData> rectColliderDataArray = velocityQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<VelocityData> velocityDataArray = velocityQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<ShipData> shipDataArray = velocityQuery.ToComponentDataArray<ShipData>(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = velocityQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<PlayerData> playerDataArray = velocityQuery.ToComponentDataArray<PlayerData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; ++i)
			{
				Entity entity = entityArray[i];
				InputData inputData = inputDataArray[i];
				ShipData shipData = shipDataArray[i];
				Vector3 position = translationDataArray[i].Value;
				Vector3 currentVelocity = velocityDataArray[i].Value;
				Vector3 inputVector = new Vector3(inputData.horizontalAxis, inputData.verticalAxis, 0);
				PlayerData playerData = playerDataArray[i];

				float maxSpeed = shipData.maxSpeed;
				if (playerData.tractor != Entity.Null)
				{
					TractorData tractorData = EntityManager.GetComponentData<TractorData>(playerData.tractor);
					if (tractorData.active)
					{
						maxSpeed = shipData.maxSpeed * 0.5f;
					}
				}

				inputVector = Vector3.ClampMagnitude(inputVector, 1);
				currentVelocity = Vector3.Lerp(currentVelocity, inputVector * maxSpeed, shipData.acceleration * Time.deltaTime);

				#region Collision
				List<CollisionDetectionSystem.Collision> collisions = CollisionDetectionSystem.GetCollisions(entity);
				if (collisions.Count > 0)
				{
					foreach (var collision in collisions)
					{
						if (EntityManager.HasComponent<FactionData>(collision.collidee))
						{
							if (EntityManager.GetComponentData<FactionData>(collision.collidee).faction == Faction.Player) continue;
						}

						Vector3 diff = (Vector3)translationDataArray[i].Value - collision.point;
						float dot = Vector3.Dot(diff, inputVector);
						dot = Mathf.Clamp01(dot + 1);
						currentVelocity *= dot;
						position += diff;
						EntityManager.SetComponentData(entity, new Translation() { Value = position });
					}
				}
				#endregion

				currentVelocity = Vector3.ClampMagnitude(currentVelocity, shipData.maxSpeed);
				EntityManager.SetComponentData(entityArray[i], new VelocityData() { Value = currentVelocity });
			}

			entityArray.Dispose();
			velocityDataArray.Dispose();
			inputDataArray.Dispose();
			rectColliderDataArray.Dispose();
			shipDataArray.Dispose();
			translationDataArray.Dispose();
			playerDataArray.Dispose();
		}
		#endregion

	}
}