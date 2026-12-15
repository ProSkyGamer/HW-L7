namespace Runtime.Gameplay.EntitiesCore
{
	public partial class Entity
	{
		public Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval ToxicSplashTickIntervalC => GetComponent<Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ToxicSplashTickInterval => ToxicSplashTickIntervalC.Value;

		public bool TryGetToxicSplashTickInterval(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddToxicSplashTickInterval()
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval>(new Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddToxicSplashTickInterval(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval>(new Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickInterval() {Value = value});
		}

		public Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime ToxicSplashTickCurrentTimeC => GetComponent<Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ToxicSplashTickCurrentTime => ToxicSplashTickCurrentTimeC.Value;

		public bool TryGetToxicSplashTickCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddToxicSplashTickCurrentTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime>(new Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddToxicSplashTickCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime>(new Runtime.Gameplay.Features.ToxicSplashFeature.ToxicSplashTickCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime WavesLifetimeInitialTimeC => GetComponent<Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> WavesLifetimeInitialTime => WavesLifetimeInitialTimeC.Value;

		public bool TryGetWavesLifetimeInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddWavesLifetimeInitialTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime>(new Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddWavesLifetimeInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime>(new Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime WavesLifetimeCurrentTimeC => GetComponent<Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> WavesLifetimeCurrentTime => WavesLifetimeCurrentTimeC.Value;

		public bool TryGetWavesLifetimeCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddWavesLifetimeCurrentTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime>(new Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddWavesLifetimeCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime>(new Runtime.Gameplay.Features.ToxicSplashFeature.WavesLifetimeCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.Teams.EntityTeam EntityTeamC => GetComponent<Runtime.Gameplay.Features.Teams.EntityTeam>();

		public Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team> EntityTeam => EntityTeamC.Value;

		public bool TryGetEntityTeam(out Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Teams.EntityTeam component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEntityTeam()
		{
			return AddComponent<Runtime.Gameplay.Features.Teams.EntityTeam>(new Runtime.Gameplay.Features.Teams.EntityTeam() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddEntityTeam(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Teams.EntityTeam>(new Runtime.Gameplay.Features.Teams.EntityTeam() {Value = value});
		}

		public Runtime.Gameplay.Features.Targeting.Target TargetC => GetComponent<Runtime.Gameplay.Features.Targeting.Target>();

		public Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity> Target => TargetC.Value;

		public bool TryGetTarget(out Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Targeting.Target component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTarget()
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.Target>(new Runtime.Gameplay.Features.Targeting.Target() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTarget(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.Target>(new Runtime.Gameplay.Features.Targeting.Target() {Value = value});
		}

		public Runtime.Gameplay.Features.Targeting.DistanceToTarget DistanceToTargetC => GetComponent<Runtime.Gameplay.Features.Targeting.DistanceToTarget>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> DistanceToTarget => DistanceToTargetC.Value;

		public bool TryGetDistanceToTarget(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Targeting.DistanceToTarget component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDistanceToTarget()
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.DistanceToTarget>(new Runtime.Gameplay.Features.Targeting.DistanceToTarget() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDistanceToTarget(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.DistanceToTarget>(new Runtime.Gameplay.Features.Targeting.DistanceToTarget() {Value = value});
		}

		public Runtime.Gameplay.Features.Targeting.HasTarget HasTargetC => GetComponent<Runtime.Gameplay.Features.Targeting.HasTarget>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> HasTarget => HasTargetC.Value;

		public bool TryGetHasTarget(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Targeting.HasTarget component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddHasTarget()
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.HasTarget>(new Runtime.Gameplay.Features.Targeting.HasTarget() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddHasTarget(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.HasTarget>(new Runtime.Gameplay.Features.Targeting.HasTarget() {Value = value});
		}

		public Runtime.Gameplay.Features.Targeting.TargetReached TargetReachedC => GetComponent<Runtime.Gameplay.Features.Targeting.TargetReached>();

		public Runtime.Utilities.Reactive.ReactiveEvent TargetReached => TargetReachedC.Value;

		public bool TryGetTargetReached(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Targeting.TargetReached component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetReached()
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.TargetReached>(new Runtime.Gameplay.Features.Targeting.TargetReached() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetReached(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.TargetReached>(new Runtime.Gameplay.Features.Targeting.TargetReached() {Value = value});
		}

		public Runtime.Gameplay.Features.Targeting.TargetReachDistance TargetReachDistanceC => GetComponent<Runtime.Gameplay.Features.Targeting.TargetReachDistance>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> TargetReachDistance => TargetReachDistanceC.Value;

		public bool TryGetTargetReachDistance(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Targeting.TargetReachDistance component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetReachDistance()
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.TargetReachDistance>(new Runtime.Gameplay.Features.Targeting.TargetReachDistance() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTargetReachDistance(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Targeting.TargetReachDistance>(new Runtime.Gameplay.Features.Targeting.TargetReachDistance() {Value = value});
		}

		public Runtime.Gameplay.Features.Sensors.CircleDetectionCollidersBuffer CircleDetectionCollidersBufferC => GetComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionCollidersBuffer>();

		public Runtime.Utility.Buffer<UnityEngine.Collider> CircleDetectionCollidersBuffer => CircleDetectionCollidersBufferC.Value;

		public bool TryGetCircleDetectionCollidersBuffer(out Runtime.Utility.Buffer<UnityEngine.Collider> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Sensors.CircleDetectionCollidersBuffer component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Buffer<UnityEngine.Collider>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCircleDetectionCollidersBuffer(Runtime.Utility.Buffer<UnityEngine.Collider> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionCollidersBuffer>(new Runtime.Gameplay.Features.Sensors.CircleDetectionCollidersBuffer() {Value = value});
		}

		public Runtime.Gameplay.Features.Sensors.CircleDetectionEntitiesBuffer CircleDetectionEntitiesBufferC => GetComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionEntitiesBuffer>();

		public Runtime.Utility.Buffer<Runtime.Gameplay.EntitiesCore.Entity> CircleDetectionEntitiesBuffer => CircleDetectionEntitiesBufferC.Value;

		public bool TryGetCircleDetectionEntitiesBuffer(out Runtime.Utility.Buffer<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Sensors.CircleDetectionEntitiesBuffer component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Buffer<Runtime.Gameplay.EntitiesCore.Entity>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCircleDetectionEntitiesBuffer(Runtime.Utility.Buffer<Runtime.Gameplay.EntitiesCore.Entity> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionEntitiesBuffer>(new Runtime.Gameplay.Features.Sensors.CircleDetectionEntitiesBuffer() {Value = value});
		}

		public Runtime.Gameplay.Features.Sensors.CircleDetectionRadius CircleDetectionRadiusC => GetComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionRadius>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> CircleDetectionRadius => CircleDetectionRadiusC.Value;

		public bool TryGetCircleDetectionRadius(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Sensors.CircleDetectionRadius component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCircleDetectionRadius()
		{
			return AddComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionRadius>(new Runtime.Gameplay.Features.Sensors.CircleDetectionRadius() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCircleDetectionRadius(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionRadius>(new Runtime.Gameplay.Features.Sensors.CircleDetectionRadius() {Value = value});
		}

		public Runtime.Gameplay.Features.Sensors.CircleDetectionPoint CircleDetectionPointC => GetComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionPoint>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform> CircleDetectionPoint => CircleDetectionPointC.Value;

		public bool TryGetCircleDetectionPoint(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.Sensors.CircleDetectionPoint component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCircleDetectionPoint()
		{
			return AddComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionPoint>(new Runtime.Gameplay.Features.Sensors.CircleDetectionPoint() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCircleDetectionPoint(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Transform> value)
		{
			return AddComponent<Runtime.Gameplay.Features.Sensors.CircleDetectionPoint>(new Runtime.Gameplay.Features.Sensors.CircleDetectionPoint() {Value = value});
		}

		public Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed ProjectileSpeedC => GetComponent<Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ProjectileSpeed => ProjectileSpeedC.Value;

		public bool TryGetProjectileSpeed(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddProjectileSpeed()
		{
			return AddComponent<Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed>(new Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddProjectileSpeed(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed>(new Runtime.Gameplay.Features.ProjectileMovement.ProjectileSpeed() {Value = value});
		}

		public Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination ProjectileDestinationC => GetComponent<Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> ProjectileDestination => ProjectileDestinationC.Value;

		public bool TryGetProjectileDestination(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddProjectileDestination()
		{
			return AddComponent<Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination>(new Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddProjectileDestination(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination>(new Runtime.Gameplay.Features.ProjectileMovement.ProjectileDestination() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.MovementSpeed MovementSpeedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.MovementSpeed>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> MovementSpeed => MovementSpeedC.Value;

		public bool TryGetMovementSpeed(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.MovementSpeed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMovementSpeed()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.MovementSpeed>(new Runtime.Gameplay.Features.MovementFeature.MovementSpeed() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMovementSpeed(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.MovementSpeed>(new Runtime.Gameplay.Features.MovementFeature.MovementSpeed() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.MovementDirection MovementDirectionC => GetComponent<Runtime.Gameplay.Features.MovementFeature.MovementDirection>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> MovementDirection => MovementDirectionC.Value;

		public bool TryGetMovementDirection(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.MovementDirection component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMovementDirection()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.MovementDirection>(new Runtime.Gameplay.Features.MovementFeature.MovementDirection() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMovementDirection(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.MovementDirection>(new Runtime.Gameplay.Features.MovementFeature.MovementDirection() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled IsMovementEnabledC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsMovementEnabled => IsMovementEnabledC.Value;

		public bool TryGetIsMovementEnabled(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMovementEnabled()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled>(new Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMovementEnabled(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled>(new Runtime.Gameplay.Features.MovementFeature.IsMovementEnabled() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.IsMoving IsMovingC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsMoving>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsMoving => IsMovingC.Value;

		public bool TryGetIsMoving(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsMoving component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMoving()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.IsMoving>(new Runtime.Gameplay.Features.MovementFeature.IsMoving() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsMoving(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.IsMoving>(new Runtime.Gameplay.Features.MovementFeature.IsMoving() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled IsRotationEnabledC => GetComponent<Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsRotationEnabled => IsRotationEnabledC.Value;

		public bool TryGetIsRotationEnabled(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsRotationEnabled()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled>(new Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsRotationEnabled(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled>(new Runtime.Gameplay.Features.MovementFeature.IsRotationEnabled() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.CanMove CanMoveC => GetComponent<Runtime.Gameplay.Features.MovementFeature.CanMove>();

		public Runtime.Utility.Conditions.ICompositeCondition CanMove => CanMoveC.Value;

		public bool TryGetCanMove(out Runtime.Utility.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.CanMove component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanMove(Runtime.Utility.Conditions.ICompositeCondition value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.CanMove>(new Runtime.Gameplay.Features.MovementFeature.CanMove() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.RotationSpeed RotationSpeedC => GetComponent<Runtime.Gameplay.Features.MovementFeature.RotationSpeed>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> RotationSpeed => RotationSpeedC.Value;

		public bool TryGetRotationSpeed(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.RotationSpeed component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSpeed()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.RotationSpeed>(new Runtime.Gameplay.Features.MovementFeature.RotationSpeed() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationSpeed(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.RotationSpeed>(new Runtime.Gameplay.Features.MovementFeature.RotationSpeed() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.RotationDirection RotationDirectionC => GetComponent<Runtime.Gameplay.Features.MovementFeature.RotationDirection>();

		public Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> RotationDirection => RotationDirectionC.Value;

		public bool TryGetRotationDirection(out Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.RotationDirection component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationDirection()
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.RotationDirection>(new Runtime.Gameplay.Features.MovementFeature.RotationDirection() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRotationDirection(Runtime.Utilities.Reactive.ReactiveVariable<UnityEngine.Vector3> value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.RotationDirection>(new Runtime.Gameplay.Features.MovementFeature.RotationDirection() {Value = value});
		}

		public Runtime.Gameplay.Features.MovementFeature.CanRotate CanRotateC => GetComponent<Runtime.Gameplay.Features.MovementFeature.CanRotate>();

		public Runtime.Utility.Conditions.ICompositeCondition CanRotate => CanRotateC.Value;

		public bool TryGetCanRotate(out Runtime.Utility.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.MovementFeature.CanRotate component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanRotate(Runtime.Utility.Conditions.ICompositeCondition value)
		{
			return AddComponent<Runtime.Gameplay.Features.MovementFeature.CanRotate>(new Runtime.Gameplay.Features.MovementFeature.CanRotate() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.CurrentHealth CurrentHealthC => GetComponent<Runtime.Gameplay.Features.LifeCycle.CurrentHealth>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> CurrentHealth => CurrentHealthC.Value;

		public bool TryGetCurrentHealth(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.CurrentHealth component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentHealth()
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.CurrentHealth>(new Runtime.Gameplay.Features.LifeCycle.CurrentHealth() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCurrentHealth(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.CurrentHealth>(new Runtime.Gameplay.Features.LifeCycle.CurrentHealth() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.MaxHealth MaxHealthC => GetComponent<Runtime.Gameplay.Features.LifeCycle.MaxHealth>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> MaxHealth => MaxHealthC.Value;

		public bool TryGetMaxHealth(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.MaxHealth component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMaxHealth()
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.MaxHealth>(new Runtime.Gameplay.Features.LifeCycle.MaxHealth() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMaxHealth(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.MaxHealth>(new Runtime.Gameplay.Features.LifeCycle.MaxHealth() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.IsDead IsDeadC => GetComponent<Runtime.Gameplay.Features.LifeCycle.IsDead>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsDead => IsDeadC.Value;

		public bool TryGetIsDead(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.IsDead component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsDead()
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.IsDead>(new Runtime.Gameplay.Features.LifeCycle.IsDead() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsDead(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.IsDead>(new Runtime.Gameplay.Features.LifeCycle.IsDead() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.MustDie MustDieC => GetComponent<Runtime.Gameplay.Features.LifeCycle.MustDie>();

		public Runtime.Utility.Conditions.ICompositeCondition MustDie => MustDieC.Value;

		public bool TryGetMustDie(out Runtime.Utility.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.MustDie component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMustDie(Runtime.Utility.Conditions.ICompositeCondition value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.MustDie>(new Runtime.Gameplay.Features.LifeCycle.MustDie() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.InDeathProcess InDeathProcessC => GetComponent<Runtime.Gameplay.Features.LifeCycle.InDeathProcess>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> InDeathProcess => InDeathProcessC.Value;

		public bool TryGetInDeathProcess(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.InDeathProcess component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInDeathProcess()
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.InDeathProcess>(new Runtime.Gameplay.Features.LifeCycle.InDeathProcess() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInDeathProcess(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.InDeathProcess>(new Runtime.Gameplay.Features.LifeCycle.InDeathProcess() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime DeathProcessInitialTimeC => GetComponent<Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> DeathProcessInitialTime => DeathProcessInitialTimeC.Value;

		public bool TryGetDeathProcessInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDeathProcessInitialTime()
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime>(new Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDeathProcessInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime>(new Runtime.Gameplay.Features.LifeCycle.DeathProcessInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime DeathProcessCurrentTimeC => GetComponent<Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> DeathProcessCurrentTime => DeathProcessCurrentTimeC.Value;

		public bool TryGetDeathProcessCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDeathProcessCurrentTime()
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime>(new Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDeathProcessCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime>(new Runtime.Gameplay.Features.LifeCycle.DeathProcessCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.LifeCycle.MustSelfRelease MustSelfReleaseC => GetComponent<Runtime.Gameplay.Features.LifeCycle.MustSelfRelease>();

		public Runtime.Utility.Conditions.ICompositeCondition MustSelfRelease => MustSelfReleaseC.Value;

		public bool TryGetMustSelfRelease(out Runtime.Utility.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.LifeCycle.MustSelfRelease component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMustSelfRelease(Runtime.Utility.Conditions.ICompositeCondition value)
		{
			return AddComponent<Runtime.Gameplay.Features.LifeCycle.MustSelfRelease>(new Runtime.Gameplay.Features.LifeCycle.MustSelfRelease() {Value = value});
		}

		public Runtime.Gameplay.Features.ImmediateExplosionFeature.IsImmediateExplosion IsImmediateExplosionC => GetComponent<Runtime.Gameplay.Features.ImmediateExplosionFeature.IsImmediateExplosion>();

		public Runtime.Gameplay.EntitiesCore.Entity AddIsImmediateExplosion()
		{
			return AddComponent<Runtime.Gameplay.Features.ImmediateExplosionFeature.IsImmediateExplosion>(new Runtime.Gameplay.Features.ImmediateExplosionFeature.IsImmediateExplosion() );
		}

		public Runtime.Gameplay.Features.HealFeature.HealRequested HealRequestedC => GetComponent<Runtime.Gameplay.Features.HealFeature.HealRequested>();

		public Runtime.Utilities.Reactive.ReactiveEvent<System.Single> HealRequested => HealRequestedC.Value;

		public bool TryGetHealRequested(out Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.HealFeature.HealRequested component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddHealRequested()
		{
			return AddComponent<Runtime.Gameplay.Features.HealFeature.HealRequested>(new Runtime.Gameplay.Features.HealFeature.HealRequested() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddHealRequested(Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.HealFeature.HealRequested>(new Runtime.Gameplay.Features.HealFeature.HealRequested() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime ShootCooldownInitialTimeC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ShootCooldownInitialTime => ShootCooldownInitialTimeC.Value;

		public bool TryGetShootCooldownInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootCooldownInitialTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootCooldownInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime ShootCooldownCurrentTimeC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ShootCooldownCurrentTime => ShootCooldownCurrentTimeC.Value;

		public bool TryGetShootCooldownCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootCooldownCurrentTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootCooldownCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootCooldownCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime ShootProcessInitialTimeC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ShootProcessInitialTime => ShootProcessInitialTimeC.Value;

		public bool TryGetShootProcessInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootProcessInitialTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootProcessInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime ShootProcessCurrentTimeC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ShootProcessCurrentTime => ShootProcessCurrentTimeC.Value;

		public bool TryGetShootProcessCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootProcessCurrentTime()
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootProcessCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootProcessCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess InShootProcessC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> InShootProcess => InShootProcessC.Value;

		public bool TryGetInShootProcess(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInShootProcess()
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess>(new Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddInShootProcess(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess>(new Runtime.Gameplay.Features.ExplosiveShooting.InShootProcess() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest ShootRequestC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent ShootRequest => ShootRequestC.Value;

		public bool TryGetShootRequest(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootRequest()
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootRequest(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.ExplosiveShooting.ShootPoint ShootPointC => GetComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootPoint>();

		public UnityEngine.Transform ShootPoint => ShootPointC.Value;

		public bool TryGetShootPoint(out UnityEngine.Transform value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.ExplosiveShooting.ShootPoint component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Transform);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddShootPoint(UnityEngine.Transform value)
		{
			return AddComponent<Runtime.Gameplay.Features.ExplosiveShooting.ShootPoint>(new Runtime.Gameplay.Features.ExplosiveShooting.ShootPoint() {Value = value});
		}

		public Runtime.Gameplay.Features.Enemy.IsEnemy IsEnemyC => GetComponent<Runtime.Gameplay.Features.Enemy.IsEnemy>();

		public Runtime.Gameplay.EntitiesCore.Entity AddIsEnemy()
		{
			return AddComponent<Runtime.Gameplay.Features.Enemy.IsEnemy>(new Runtime.Gameplay.Features.Enemy.IsEnemy() );
		}

		public Runtime.Gameplay.Features.DefensiveBuilding.IsDefensiveBuilding IsDefensiveBuildingC => GetComponent<Runtime.Gameplay.Features.DefensiveBuilding.IsDefensiveBuilding>();

		public Runtime.Gameplay.EntitiesCore.Entity AddIsDefensiveBuilding()
		{
			return AddComponent<Runtime.Gameplay.Features.DefensiveBuilding.IsDefensiveBuilding>(new Runtime.Gameplay.Features.DefensiveBuilding.IsDefensiveBuilding() );
		}

		public Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue AoEDamageValueC => GetComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AoEDamageValue => AoEDamageValueC.Value;

		public bool TryGetAoEDamageValue(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageValue()
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageValue(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamageValue() {Value = value});
		}

		public Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius AoEDamageRadiusC => GetComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> AoEDamageRadius => AoEDamageRadiusC.Value;

		public bool TryGetAoEDamageRadius(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageRadius()
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageRadius(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRadius() {Value = value});
		}

		public Runtime.Gameplay.Features.DealAoEDamage.AoEDamagePoint AoEDamagePointC => GetComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamagePoint>();

		public UnityEngine.Transform AoEDamagePoint => AoEDamagePointC.Value;

		public bool TryGetAoEDamagePoint(out UnityEngine.Transform value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DealAoEDamage.AoEDamagePoint component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Transform);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamagePoint(UnityEngine.Transform value)
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamagePoint>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamagePoint() {Value = value});
		}

		public Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest AoEDamageRequestC => GetComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent AoEDamageRequest => AoEDamageRequestC.Value;

		public bool TryGetAoEDamageRequest(out Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageRequest()
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddAoEDamageRequest(Runtime.Utilities.Reactive.ReactiveEvent value)
		{
			return AddComponent<Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest>(new Runtime.Gameplay.Features.DealAoEDamage.AoEDamageRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.DamageRequesting.DamageRequest DamageRequestC => GetComponent<Runtime.Gameplay.Features.DamageRequesting.DamageRequest>();

		public Runtime.Utilities.Reactive.ReactiveEvent<System.Single> DamageRequest => DamageRequestC.Value;

		public bool TryGetDamageRequest(out Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DamageRequesting.DamageRequest component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDamageRequest()
		{
			return AddComponent<Runtime.Gameplay.Features.DamageRequesting.DamageRequest>(new Runtime.Gameplay.Features.DamageRequesting.DamageRequest() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDamageRequest(Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.DamageRequesting.DamageRequest>(new Runtime.Gameplay.Features.DamageRequesting.DamageRequest() {Value = value});
		}

		public Runtime.Gameplay.Features.DamageRequesting.CanTakeDamage CanTakeDamageC => GetComponent<Runtime.Gameplay.Features.DamageRequesting.CanTakeDamage>();

		public Runtime.Utility.Conditions.ICompositeCondition CanTakeDamage => CanTakeDamageC.Value;

		public bool TryGetCanTakeDamage(out Runtime.Utility.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DamageRequesting.CanTakeDamage component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCanTakeDamage(Runtime.Utility.Conditions.ICompositeCondition value)
		{
			return AddComponent<Runtime.Gameplay.Features.DamageRequesting.CanTakeDamage>(new Runtime.Gameplay.Features.DamageRequesting.CanTakeDamage() {Value = value});
		}

		public Runtime.Gameplay.Features.DamageRequesting.DamagedEvent DamagedEventC => GetComponent<Runtime.Gameplay.Features.DamageRequesting.DamagedEvent>();

		public Runtime.Utilities.Reactive.ReactiveEvent<System.Single> DamagedEvent => DamagedEventC.Value;

		public bool TryGetDamagedEvent(out Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.DamageRequesting.DamagedEvent component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveEvent<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDamagedEvent()
		{
			return AddComponent<Runtime.Gameplay.Features.DamageRequesting.DamagedEvent>(new Runtime.Gameplay.Features.DamageRequesting.DamagedEvent() { Value = new Runtime.Utilities.Reactive.ReactiveEvent<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddDamagedEvent(Runtime.Utilities.Reactive.ReactiveEvent<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.DamageRequesting.DamagedEvent>(new Runtime.Gameplay.Features.DamageRequesting.DamagedEvent() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius ExplosionTriggerRadiusC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ExplosionTriggerRadius => ExplosionTriggerRadiusC.Value;

		public bool TryGetExplosionTriggerRadius(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionTriggerRadius()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionTriggerRadius(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerRadius() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime ExplosionDelayInitialTimeC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ExplosionDelayInitialTime => ExplosionDelayInitialTimeC.Value;

		public bool TryGetExplosionDelayInitialTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionDelayInitialTime()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionDelayInitialTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayInitialTime() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam ExplosionTriggerTeamC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam>();

		public Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team> ExplosionTriggerTeam => ExplosionTriggerTeamC.Value;

		public bool TryGetExplosionTriggerTeam(out Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionTriggerTeam()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionTriggerTeam(Runtime.Utilities.Reactive.ReactiveVariable<Runtime.Gameplay.Features.Teams.Team> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionTriggerTeam() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams ExplosionDamagingTeamsC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Collections.Generic.List<Runtime.Gameplay.Features.Teams.Team>> ExplosionDamagingTeams => ExplosionDamagingTeamsC.Value;

		public bool TryGetExplosionDamagingTeams(out Runtime.Utilities.Reactive.ReactiveVariable<System.Collections.Generic.List<Runtime.Gameplay.Features.Teams.Team>> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Collections.Generic.List<Runtime.Gameplay.Features.Teams.Team>>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionDamagingTeams()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Collections.Generic.List<Runtime.Gameplay.Features.Teams.Team>>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionDamagingTeams(Runtime.Utilities.Reactive.ReactiveVariable<System.Collections.Generic.List<Runtime.Gameplay.Features.Teams.Team>> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDamagingTeams() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime ExplosionDelayCurrentTimeC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Single> ExplosionDelayCurrentTime => ExplosionDelayCurrentTimeC.Value;

		public bool TryGetExplosionDelayCurrentTime(out Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Single>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionDelayCurrentTime()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Single>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddExplosionDelayCurrentTime(Runtime.Utilities.Reactive.ReactiveVariable<System.Single> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime>(new Runtime.Gameplay.Features.AwaitingExplosion.ExplosionDelayCurrentTime() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered IsExplosionDelayTriggeredC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsExplosionDelayTriggered => IsExplosionDelayTriggeredC.Value;

		public bool TryGetIsExplosionDelayTriggered(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsExplosionDelayTriggered()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered>(new Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsExplosionDelayTriggered(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered>(new Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionDelayTriggered() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.MustExplode MustExplodeC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.MustExplode>();

		public Runtime.Utility.Conditions.ICompositeCondition MustExplode => MustExplodeC.Value;

		public bool TryGetMustExplode(out Runtime.Utility.Conditions.ICompositeCondition value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.MustExplode component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utility.Conditions.ICompositeCondition);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddMustExplode(Runtime.Utility.Conditions.ICompositeCondition value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.MustExplode>(new Runtime.Gameplay.Features.AwaitingExplosion.MustExplode() {Value = value});
		}

		public Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered IsExplosionTriggeredC => GetComponent<Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered>();

		public Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> IsExplosionTriggered => IsExplosionTriggeredC.Value;

		public bool TryGetIsExplosionTriggered(out Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered component);
			 if(result)
				value = component.Value;
			else
				value = default(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsExplosionTriggered()
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered>(new Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered() { Value = new Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean>() }); 
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddIsExplosionTriggered(Runtime.Utilities.Reactive.ReactiveVariable<System.Boolean> value)
		{
			return AddComponent<Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered>(new Runtime.Gameplay.Features.AwaitingExplosion.IsExplosionTriggered() {Value = value});
		}

		public Runtime.Gameplay.EntitiesCore.Common.TransformComponent TransformC => GetComponent<Runtime.Gameplay.EntitiesCore.Common.TransformComponent>();

		public UnityEngine.Transform Transform => TransformC.Value;

		public bool TryGetTransform(out UnityEngine.Transform value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.EntitiesCore.Common.TransformComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Transform);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddTransform(UnityEngine.Transform value)
		{
			return AddComponent<Runtime.Gameplay.EntitiesCore.Common.TransformComponent>(new Runtime.Gameplay.EntitiesCore.Common.TransformComponent() {Value = value});
		}

		public Runtime.Gameplay.EntitiesCore.Common.RigidbodyComponent RigidbodyC => GetComponent<Runtime.Gameplay.EntitiesCore.Common.RigidbodyComponent>();

		public UnityEngine.Rigidbody Rigidbody => RigidbodyC.Value;

		public bool TryGetRigidbody(out UnityEngine.Rigidbody value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.EntitiesCore.Common.RigidbodyComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.Rigidbody);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddRigidbody(UnityEngine.Rigidbody value)
		{
			return AddComponent<Runtime.Gameplay.EntitiesCore.Common.RigidbodyComponent>(new Runtime.Gameplay.EntitiesCore.Common.RigidbodyComponent() {Value = value});
		}

		public Runtime.Gameplay.EntitiesCore.Common.CharacterControllerComponent CharacterControllerC => GetComponent<Runtime.Gameplay.EntitiesCore.Common.CharacterControllerComponent>();

		public UnityEngine.CharacterController CharacterController => CharacterControllerC.Value;

		public bool TryGetCharacterController(out UnityEngine.CharacterController value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.EntitiesCore.Common.CharacterControllerComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.CharacterController);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddCharacterController(UnityEngine.CharacterController value)
		{
			return AddComponent<Runtime.Gameplay.EntitiesCore.Common.CharacterControllerComponent>(new Runtime.Gameplay.EntitiesCore.Common.CharacterControllerComponent() {Value = value});
		}

		public Runtime.Gameplay.EntitiesCore.Common.BodyColliderComponent BodyColliderC => GetComponent<Runtime.Gameplay.EntitiesCore.Common.BodyColliderComponent>();

		public UnityEngine.CapsuleCollider BodyCollider => BodyColliderC.Value;

		public bool TryGetBodyCollider(out UnityEngine.CapsuleCollider value)
		{
			bool result = TryGetComponent(out Runtime.Gameplay.EntitiesCore.Common.BodyColliderComponent component);
			 if(result)
				value = component.Value;
			else
				value = default(UnityEngine.CapsuleCollider);
			return result;
		}

		public Runtime.Gameplay.EntitiesCore.Entity AddBodyCollider(UnityEngine.CapsuleCollider value)
		{
			return AddComponent<Runtime.Gameplay.EntitiesCore.Common.BodyColliderComponent>(new Runtime.Gameplay.EntitiesCore.Common.BodyColliderComponent() {Value = value});
		}

	}
}
