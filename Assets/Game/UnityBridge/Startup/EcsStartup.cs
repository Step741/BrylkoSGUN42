using UnityEngine;
using UnityEngine.InputSystem;

using Leopotam.EcsProto;
using Leopotam.EcsProto.Unity;

using Game.ECS.Aspects;
using Game.ECS.Systems.Units;
using Game.ECS.Systems.UI;
using Game.ECS.Systems.Combat;
using Game.ECS.Systems.Resources;
using Game.ECS.Systems.Patrol;

using Game.Views.Units;
using Game.Views.Resources;
using Game.Shared;
using Game.Views.UI;

using Game.UnityBridge.Pooling;
using Game.Shared.Services;
using Game.UnityBridge.Registry;
using Game.UnityBridge.Input;
using Game.UnityBridge.Presenters;

namespace Game.UnityBridge.Startup
{
    public sealed class EcsStartup : MonoBehaviour
    {
        [Header("Unit Pool")]
        [SerializeField] private UnitViewCatalog unitViewCatalog;

        [Header("Spawn Settings")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float spawnRadius = 1.5f;
        [SerializeField] private float sampleDistance = 2f;
        [SerializeField] private float unitSpeed = 3.5f;

        [Min(1)]
        [SerializeField] private int reinforcementCount = 1;

        [Header("Selection")]
        [SerializeField] private UnitSelectionInputBridge selectionInputBridge;

        [Header("Movement")]
        [SerializeField] private UnitOrderInputBridge orderInputBridge;
        [SerializeField] private float formationSpacing = 1.5f;
        [SerializeField] private float formationSampleDistance = 2f;

        [Header("Navigation")]
        [SerializeField] private float pathRefreshInterval = 1f;
        [SerializeField] private float arrivalTolerance = 0.15f;
        [SerializeField] private float stoppedVelocitySqr = 0.01f;

        [Header("Separation")]
        [SerializeField] private float separationRadius = 1.2f;
        [SerializeField] private float separationStrength = 3f;
        [SerializeField] private float separationMaxSpeed = 1.5f;

        [Header("Combat")]
        [Min(0.1f)]
        [SerializeField] private float attackRange = 1.6f;
        [Min(0f)]
        [SerializeField] private float attackDamage = 15f;
        [Min(0.1f)]
        [SerializeField] private float attackCooldown = 1.25f;
        [Min(0.05f)]
        [SerializeField] private float attackAnimationDuration = 0.65f;
        [Min(0.05f)]
        [SerializeField] private float pursuitRefreshInterval = 0.4f;
        [Min(0.1f)]
        [SerializeField] private float combatNavMeshSampleDistance = 2f;
        [Min(0.1f)]
        [SerializeField] private float deathAnimationDuration = 1.5f;
        [Min(0.1f)]
        [SerializeField] private float autoSearchRadius = 8f;
        [Min(0.05f)]
        [SerializeField] private float autoSearchInterval = 0.5f;

        [Header("Resource World")]
        [SerializeField] private ResourceSourceView[] resourceSources = new ResourceSourceView[3];
        [SerializeField] private ResourceBaseView resourceBaseView;

        [Header("Resource Workers")]
        [Min(0.05f)]
        [SerializeField] private float workerGatherInterval = 0.6f;
        [Min(1)]
        [SerializeField] private int workerGatherAmount = 1;
        [Min(1)]
        [SerializeField] private int workerCarryCapacity = 10;
        [Min(0.1f)]
        [SerializeField] private float resourceInteractionDistance = 1.6f;
        [Min(0.1f)]
        [SerializeField] private float resourceNavMeshSampleDistance = 3f;

        [Header("Patrol")]
        [SerializeField] private Transform[] patrolPoints = new Transform[5];
        [Min(0.1f)]
        [SerializeField] private float patrolNavMeshSampleDistance = 2f;

        [Header("HUD")]
        [SerializeField] private UnitHudView unitHudView;
        [SerializeField] private ResourceHudView resourceHudView;

        private ProtoWorld world;
        private IProtoSystems systems;

        private UnitViewPoolService viewPool;
        private UnitCommandService commands;
        private UnitSelectionCommandService selectionCommands;
        private UnitViewRegistry viewRegistry;
        private UnitMoveCommandService moveCommands;
        private UnitAttackCommandService attackCommands;
        private ResourceGatherCommandService resourceGatherCommands;
        private UnitPatrolCommandService patrolCommands;
        private UnitPatrolRoute patrolRoute;
        private ResourceSceneRegistry resourceSceneRegistry;
        private ResourceHudPresenter resourceHudPresenter;
        private UnitHudPresenter unitHudPresenter;

        private UnitPathSettings pathSettings;
        private UnitSeparationSettings separationSettings;
        private UnitCombatSettings combatSettings;
        private ResourceWorkerSettings resourceWorkerSettings;

        private void Start()
        {
            if (unitHudView == null || spawnPoint == null)
            {
                enabled = false;
                return;
            }

            viewPool = new UnitViewPoolService();
            if (!viewPool.Warmup(unitViewCatalog, transform))
            {
                enabled = false;
                return;
            }

            commands = new UnitCommandService();
            selectionCommands = new UnitSelectionCommandService();
            viewRegistry = new UnitViewRegistry();
            moveCommands = new UnitMoveCommandService();
            attackCommands = new UnitAttackCommandService();
            resourceGatherCommands = new ResourceGatherCommandService();
            patrolCommands = new UnitPatrolCommandService();
            patrolRoute = new UnitPatrolRoute(
                patrolPoints,
                patrolNavMeshSampleDistance);
            resourceSceneRegistry = new ResourceSceneRegistry(
                resourceSources,
                resourceBaseView);
            resourceHudPresenter = new ResourceHudPresenter(resourceHudView);
            unitHudPresenter = new UnitHudPresenter(unitHudView);

            UnitSpawnSettings spawnSettings = new UnitSpawnSettings(
                spawnPoint,
                spawnRadius,
                sampleDistance,
                unitSpeed);

            UnitFormationSettings formationSettings = new UnitFormationSettings(
                formationSpacing,
                formationSampleDistance);

            pathSettings = new UnitPathSettings(
                pathRefreshInterval,
                arrivalTolerance,
                stoppedVelocitySqr);

            separationSettings = new UnitSeparationSettings(
                separationRadius,
                separationStrength,
                separationMaxSpeed);

            combatSettings = new UnitCombatSettings(
                attackRange,
                attackDamage,
                attackCooldown,
                attackAnimationDuration,
                pursuitRefreshInterval,
                combatNavMeshSampleDistance,
                deathAnimationDuration,
                autoSearchRadius,
                autoSearchInterval);

            resourceWorkerSettings = new ResourceWorkerSettings(
                workerGatherInterval,
                workerGatherAmount,
                workerCarryCapacity,
                resourceInteractionDistance,
                resourceNavMeshSampleDistance);

            if (selectionInputBridge != null)
                selectionInputBridge.Initialize(selectionCommands, viewRegistry);

            if (orderInputBridge != null)
                orderInputBridge.Initialize(
                    moveCommands,
                    attackCommands,
                    resourceGatherCommands,
                    patrolCommands);

            world = new ProtoWorld(new GameAspect());
            systems = new ProtoSystems(world);

            systems
                .AddService(viewPool)
                .AddService(commands)
                .AddService(spawnSettings)
                .AddService(selectionCommands)
                .AddService(viewRegistry)
                .AddService(moveCommands)
                .AddService(attackCommands)
                .AddService(resourceGatherCommands)
                .AddService(patrolCommands)
                .AddService(patrolRoute)
                .AddService(resourceWorkerSettings)
                .AddService(resourceSceneRegistry)
                .AddService(formationSettings)
                .AddService(pathSettings)
                .AddService(separationSettings)
                .AddService(combatSettings)
                .AddService(unitHudPresenter)
                .AddService(resourceHudPresenter)

                .AddModule(new UnityModule())

                .AddSystem(new ResourceWorldInitializationSystem())
                .AddSystem(new UnitLifecycleSystem())
                .AddSystem(new UnitSelectionSystem())
                .AddSystem(new UnitPatrolOrderSystem())
                .AddSystem(new WorkerResourceOrderSystem())
                .AddSystem(new UnitCombatOrderSystem())
                .AddSystem(new UnitMovementSystem())
                .AddSystem(new UnitPathRefreshSystem())
                .AddSystem(new UnitPatrolMovementSystem())
                .AddSystem(new WorkerResourceArrivalSystem())
                .AddSystem(new WorkerResourceCycleSystem())
                .AddSystem(new WorkerCargoDeliverySystem())
                .AddSystem(new UnitAutoCombatSearchSystem())
                .AddSystem(new UnitCombatPursuitSystem())
                .AddSystem(new UnitCombatAttackSystem())
                .AddSystem(new UnitDamageApplySystem())
                .AddSystem(new UnitCombatTargetCleanupSystem())
                .AddSystem(new UnitSeparationSystem())
                .AddSystem(new UnitAnimationSystem())
                .AddSystem(new UnitDeathReturnSystem())
                .AddSystem(new ResourceHudSystem())
                .AddSystem(new UnitHudSystem())

                .Init();
        }

        private void Update()
        {
            if (systems == null)
                return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && commands != null)
            {
                int count = Mathf.Max(1, reinforcementCount);

                if (keyboard.gKey.wasPressedThisFrame)
                    commands.RequestSpawn(UnitViewIds.Worker, count);
                if (keyboard.hKey.wasPressedThisFrame)
                    commands.RequestSpawn(UnitViewIds.Soldier, count);
                if (keyboard.jKey.wasPressedThisFrame)
                    commands.RequestSpawn(UnitViewIds.Enemy, count);
                if (keyboard.rKey.wasPressedThisFrame)
                    commands.RequestReleaseAll();
                if (keyboard.tKey.wasPressedThisFrame)
                    commands.RequestReleaseSelected();
                if (keyboard.pKey.wasPressedThisFrame)
                    patrolCommands.RequestPatrol();
            }

            systems.Run();
        }

        private void OnDestroy()
        {
            systems?.Destroy();
            systems = null;

            world?.Destroy();
            world = null;
        }
    }
}
