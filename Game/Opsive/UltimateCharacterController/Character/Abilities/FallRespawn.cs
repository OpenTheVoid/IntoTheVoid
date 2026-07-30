// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.FallRespawn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using ControlFreak2;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

public class FallRespawn : Ability
{
  private Ability mJump;
  private Ability mFall;
  private float counter;
  private float fallStartPosY;
  private float fallEndPosY;
  private bool isRespawning;
  private CoroutineHandle delayRespawnHandle;

  public override void Awake()
  {
    this.mJump = (Ability) this.m_CharacterLocomotion.GetAbility<Jump>();
    this.mFall = (Ability) this.m_CharacterLocomotion.GetAbility<Fall>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_GameObject, "OnCharacterLand", new Action<float>(this.OnCharacterLand));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.m_GameObject, "OnTriggerFallRespawn", new Action<int>(this.SnapToLastGoodPosition));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3>((object) this.m_GameObject, "OnCharacterFallRespawnForce", new Action<Vector3>(this.SnapToLastGoodPositionForce));
    base.Awake();
  }

  public override void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_GameObject, "OnCharacterLand", new Action<float>(this.OnCharacterLand));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.m_GameObject, "OnTriggerFallRespawn", new Action<int>(this.SnapToLastGoodPosition));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3>((object) this.m_GameObject, "OnCharacterFallRespawnForce", new Action<Vector3>(this.SnapToLastGoodPositionForce));
    Timing.KillCoroutines(this.delayRespawnHandle);
    if (!(bool) (UnityEngine.Object) this.m_characterObject)
      return;
    CharacterUnit beUnit = this.m_characterObject.beUnit;
    if (beUnit == null)
      return;
    beUnit.RemoveState(StateFlag.BlockSkill);
  }

  private void OnCharacterLand(float fallHeight)
  {
    if ((double) fallHeight > 300.0)
      this.m_characterObject.OnFallDmg();
    if (!(this.m_characterObject is SelfObject characterObject))
      return;
    characterObject.UpdateCameraRunOrWalk();
  }

  public override void Update()
  {
    if (this.mJump.IsActive || this.mFall.IsActive)
      return;
    Singleton<TeamManager>.GetInstance().UpdateLastPos();
  }

  private void SnapToLastGoodPositionForce(Vector3 position)
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || this.m_characterObject.beUnit == null || (UnityEngine.Object) this.m_CharacterLocomotion == (UnityEngine.Object) null)
      return;
    this.m_characterObject.OnFallDmg();
    this.m_CharacterLocomotion.SetPosition(position, false);
    this.m_characterObject.beUnit.VFX_OnHoming();
    CF2Input.activeRig.MuteUntilRelease();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("StopRunningEvent");
    AnimatorMonitor animatorMonitor = this.m_characterObject.AnimatorMonitor;
    if ((bool) (UnityEngine.Object) animatorMonitor)
    {
      animatorMonitor.RemoveAnimatorState(AnimatorMonitor.AnimatorState.InRunning);
      animatorMonitor.SetForwardMovementParameter(0.0f, 1f, 0.0f);
      animatorMonitor.SetHorizontalMovementParameter(0.0f, 1f, 0.0f);
    }
    this.StopAbility(false);
  }

  private void SnapToLastGoodPosition(int type)
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || (FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.CutPlayEnd) == TPS.RunTime.Battle.GameState.Null || this.isRespawning)
      return;
    Vector3 lastPos = Singleton<TeamManager>.GetInstance().GetLastPosition();
    this.m_characterObject.beUnit.VFX_OnDead();
    this.isRespawning = true;
    if (this.m_characterObject.beUnit.IsLocalPlayer())
      ((CinemachineVirtualCameraBase) Singleton<CameraManager>.instance.GetCopyVirtualCamera()).LookAt = this.m_characterObject.transform;
    this.m_characterObject.beUnit.AddState(StateFlag.BlockSkill);
    Timing.KillCoroutines(this.delayRespawnHandle);
    this.delayRespawnHandle = Timing.CallDelayed(0.35f, (Action) (() =>
    {
      if (!((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null))
        return;
      this.SnapToLastGoodPositionForce(lastPos);
      this.m_characterObject.beUnit.RemoveState(StateFlag.BlockSkill);
      Singleton<CameraManager>.instance.HideCopyAsVirtualCamera();
      this.isRespawning = false;
    }));
  }
}
