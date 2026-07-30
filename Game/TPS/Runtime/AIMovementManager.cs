// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AIMovementManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Movement;

#nullable disable
namespace TPS.RunTime;

public class AIMovementManager : BattleSingletonBase<AIMovementManager>
{
  private MovementStateManager _stateManager;
  private CollisionDetector _collisionDetector;
  private CollisionResolver _collisionResolver;
  private Dictionary<MoveType, IMovementStrategy> _strategies;
  private UltimateCharacterLocomotion _characterLocomotion;

  public override void Init()
  {
    base.Init();
    this.InitializeComponents();
    this.RegisterEventHandlers();
  }

  public override void OnEnter()
  {
    base.OnEnter();
    foreach (KeyValuePair<MoveType, IMovementStrategy> strategy in this._strategies)
      strategy.Value.OnEnter();
  }

  public override void UnInit()
  {
    base.UnInit();
    this.UnregisterEventHandlers();
    this._stateManager?.ClearAllStates();
  }

  private void InitializeComponents()
  {
    this._stateManager = new MovementStateManager();
    this._collisionDetector = new CollisionDetector();
    this._collisionResolver = new CollisionResolver();
    this._strategies = new Dictionary<MoveType, IMovementStrategy>()
    {
      {
        MoveType.Teleport,
        (IMovementStrategy) new TeleportStrategy(this._collisionDetector, this._collisionResolver)
      },
      {
        MoveType.BeatBack,
        (IMovementStrategy) new BeatBackStrategy(this._collisionDetector, this._collisionResolver)
      },
      {
        MoveType.Adsorbed,
        (IMovementStrategy) new AdsorbedStrategy(this._collisionDetector, this._collisionResolver)
      },
      {
        MoveType.HitFly,
        (IMovementStrategy) new HitFlyStrategy(this._collisionDetector, this._collisionResolver)
      },
      {
        MoveType.HitFlyAdsorbed,
        (IMovementStrategy) new HitFlyAdsorbedStrategy(this._collisionDetector, this._collisionResolver)
      },
      {
        MoveType.PhysicsKnockback,
        (IMovementStrategy) new PhysicsKnockbackStrategy(this._collisionDetector, this._collisionResolver)
      }
    };
  }

  private void RegisterEventHandlers()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeAIUnit, MoveData>("GameEventEnemyMove", new Action<BeAIUnit, MoveData>(this.OnEnemyMoveRequest));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeAIUnit, MoveData>("GameEventEnemyTeleport", new Action<BeAIUnit, MoveData>(this.OnEnemyTeleportRequest));
  }

  private void UnregisterEventHandlers()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAIUnit, MoveData>("GameEventEnemyMove", new Action<BeAIUnit, MoveData>(this.OnEnemyMoveRequest));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAIUnit, MoveData>("GameEventEnemyTeleport", new Action<BeAIUnit, MoveData>(this.OnEnemyTeleportRequest));
  }

  public void RequestMovement(BeAIUnit enemyUnit, MoveData request)
  {
    if (enemyUnit == null || enemyUnit.isDestroyed)
      return;
    AIMovementState state = this._stateManager.GetOrCreateState(enemyUnit);
    if (state.inMove && MovementPriorityManager.CanStack(state.currentRequest.MoveType, request.MoveType))
    {
      this.HandleCompositeMovement(state, request);
    }
    else
    {
      IMovementStrategy movementStrategy;
      if (!MovementPriorityManager.CanOverride(state, request) || !this._strategies.TryGetValue(request.MoveType, out movementStrategy) || !movementStrategy.CanExecute(state, request))
        return;
      movementStrategy.Execute(state, request);
    }
  }

  public IMovementStrategy GetStrategy(MoveType moveType)
  {
    IMovementStrategy movementStrategy;
    return !this._strategies.TryGetValue(moveType, out movementStrategy) ? (IMovementStrategy) null : movementStrategy;
  }

  private void HandleCompositeMovement(AIMovementState state, MoveData newRequest)
  {
    state.isCompositeMovement = true;
    state.secondaryRequest = newRequest;
    if (state.currentRequest.MoveType == MoveType.HitFly && newRequest.MoveType == MoveType.Adsorbed)
    {
      if (!this._strategies.TryGetValue(MoveType.Adsorbed, out IMovementStrategy _))
        return;
      new AdsorbedStrategy(this._collisionDetector, this._collisionResolver).ExecuteAsSecondary(state, newRequest);
    }
    else
    {
      IMovementStrategy movementStrategy;
      if (state.currentRequest.MoveType != MoveType.Adsorbed || newRequest.MoveType != MoveType.HitFly || !this._strategies.TryGetValue(MoveType.HitFly, out movementStrategy))
        return;
      movementStrategy.Execute(state, newRequest);
    }
  }

  private void OnEnemyMoveRequest(BeAIUnit enemyUnit, MoveData data)
  {
    this.RequestMovement(enemyUnit, data);
  }

  private void OnEnemyTeleportRequest(BeAIUnit enemyUnit, MoveData data)
  {
    this.RequestMovement(enemyUnit, data);
  }

  public UltimateCharacterLocomotion TryGetCharacterLocomotion()
  {
    if ((UnityEngine.Object) this._characterLocomotion == (UnityEngine.Object) null)
      this._characterLocomotion = Singleton<CharacterManager>.GetInstance().CharacterObj.CharacterLocomotion;
    return this._characterLocomotion;
  }

  public void CleanupEnemyState(BeAIUnit enemyUnit) => this._stateManager.RemoveState(enemyUnit);

  public int GetActiveMovementCount() => this._stateManager.GetActiveStateCount();
}
