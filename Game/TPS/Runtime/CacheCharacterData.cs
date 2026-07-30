// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CacheCharacterData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CacheCharacterData
{
  public Vector3 position;
  public Quaternion rotation;
  public string stateName;
  public bool inAirState;
  public AnimatorMonitor.AnimatorState animatorState;
  public int poseIndex;
  private bool isMoving;
  private bool isFocus;
  public Vector3 force;
  public Dictionary<int, int> cacheRelicBuffs;
  private Transform _platform;

  public CacheCharacterData() => this.cacheRelicBuffs = new Dictionary<int, int>();

  public void Exit() => this.cacheRelicBuffs?.Clear();

  public void Reset()
  {
    this.stateName = "";
    this.animatorState = AnimatorMonitor.AnimatorState.InSpawning;
    this.isMoving = false;
    this.isFocus = false;
    this.inAirState = false;
  }

  public void CacheCharacterRelicBuffs(CharacterUnit chara)
  {
    if (this.cacheRelicBuffs == null)
      return;
    this.cacheRelicBuffs.Clear();
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.GetInstance().GetBuffs((IBuffTarget) chara);
    if (buffs == null)
      return;
    foreach (BuffUnit buffUnit in buffs.Values)
    {
      if (buffUnit.BuffSht.Permanent)
        this.cacheRelicBuffs[buffUnit.ExcelID] = buffUnit.buffLayer;
    }
  }

  public void RemoveBuff(CharacterUnit curBeUnit)
  {
    foreach (KeyValuePair<int, int> cacheRelicBuff in this.cacheRelicBuffs)
    {
      int key = cacheRelicBuff.Key;
      if (Singleton<BuffManager>.GetInstance().CanRemoveBuffByTeamType(key))
        Singleton<BuffManager>.GetInstance().RemoveBuff((IBuffTarget) curBeUnit, key);
    }
  }

  public void AddBuff(CharacterUnit nextBeUnit)
  {
    if (this.cacheRelicBuffs == null || nextBeUnit == null)
      return;
    foreach (KeyValuePair<int, int> cacheRelicBuff in this.cacheRelicBuffs)
    {
      if (Singleton<BuffManager>.GetInstance().CanRemoveBuffByTeamType(cacheRelicBuff.Key))
        Singleton<BuffManager>.GetInstance().AddBuff((IBuffTarget) nextBeUnit, cacheRelicBuff.Key, cacheRelicBuff.Value);
    }
  }

  public void StorePosAndRot(CharacterUnit characterUnit)
  {
    if (characterUnit == null || (UnityEngine.Object) characterUnit.beObject == (UnityEngine.Object) null)
      return;
    Transform transform = characterUnit.beObject.transform;
    this.position = transform.position;
    this.rotation = transform.rotation;
  }

  public void StoreLocomotionState(CharacterUnit characterUnit)
  {
    this.StoreForce(characterUnit);
    this.StoreMoving(characterUnit);
    this.StorePlatform(characterUnit);
  }

  public void StorePlatform(CharacterUnit characterUnit)
  {
    if ((UnityEngine.Object) characterUnit?.beObject == (UnityEngine.Object) null)
      return;
    this._platform = characterUnit.beObject.CharacterLocomotion.Platform;
  }

  public void StoreForce(CharacterUnit characterUnit)
  {
    if (characterUnit == null || (UnityEngine.Object) characterUnit.beObject == (UnityEngine.Object) null)
      return;
    this.force = characterUnit.beObject.CharacterLocomotion.ExternalForce;
  }

  public void SetPosAndRot(CacheCharacterData context, CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null)
      return;
    Vector3 position1 = nextBeUnit.beObject.transform.position;
    Quaternion rotation1 = nextBeUnit.beObject.transform.rotation;
    this.SetPlatform(nextBeUnit);
    if (position1 == Vector3.zero)
    {
      Vector3 position2 = context.position;
      Quaternion rotation2 = context.rotation;
      if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      {
        GameObject gameObject = GameObject.Find("TestScenePlayerLocation");
        if ((bool) (UnityEngine.Object) gameObject)
        {
          position2 = gameObject.transform.position;
          rotation2 = gameObject.transform.rotation;
        }
      }
      nextBeUnit.beObject.CharacterLocomotion.SetPositionAndRotation(position2, rotation2, false, false);
    }
    else
      nextBeUnit.beObject.CharacterLocomotion.SetPositionAndRotation(position1, rotation1, false, false);
    nextBeUnit.beObject.CharacterLocomotion.ResetExternalForce();
    nextBeUnit.beObject.CharacterLocomotion.ForceUpdatePlatformMovement();
  }

  public void TeamSetPosAndRot(CacheCharacterData context, CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null)
      return;
    this.SetPlatform(nextBeUnit);
    nextBeUnit.beObject.CharacterLocomotion.SetPositionAndRotation(context.position, context.rotation, false, false);
    nextBeUnit.beObject.CharacterLocomotion.ResetExternalForce();
    nextBeUnit.beObject.CharacterLocomotion.ForceUpdatePlatformMovement();
  }

  public void SetPosAndRotByCache(CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null)
      return;
    nextBeUnit.beObject.CharacterLocomotion.SetPositionAndRotation(this.position, this.rotation, false, false);
    nextBeUnit.beObject.CharacterLocomotion.ResetExternalForce();
  }

  public void SetPlatform(CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null)
      return;
    nextBeUnit.beObject.CharacterLocomotion.SetPlatform((Transform) null, false);
    nextBeUnit.beObject.CharacterLocomotion.SetPlatform(this._platform, false);
  }

  public void SetExternalForce(CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null)
      return;
    nextBeUnit.beObject.CharacterLocomotion.AddForce(this.force, 0, false, false);
  }

  public void StoreAnimatorState(CharacterUnit characterUnit)
  {
    if (characterUnit == null || !((UnityEngine.Object) characterUnit.beObject != (UnityEngine.Object) null))
      return;
    this.animatorState = characterUnit.beObject.GetAnimatorState();
    this.poseIndex = characterUnit.beObject.AnimatorMonitor.PoseIndex;
  }

  public void StoreState(CharacterUnit characterUnit)
  {
    if (characterUnit == null)
      return;
    this.stateName = characterUnit.GetState();
  }

  public void StoreAirState(CharacterUnit characterUnit)
  {
    if (characterUnit == null)
      return;
    this.inAirState = characterUnit.HasState(StateFlag.InAir);
  }

  public void StoreMoving(CharacterUnit characterUnit)
  {
    if ((UnityEngine.Object) characterUnit?.beObject == (UnityEngine.Object) null)
      return;
    this.isMoving = characterUnit.beObject.CharacterLocomotion.Moving;
  }

  public void StoreFocus(CharacterUnit characterUnit)
  {
    if ((UnityEngine.Object) characterUnit?.beObject == (UnityEngine.Object) null)
      return;
    FocusState focusStateAbility = characterUnit.beObject.FocusStateAbility;
    if (focusStateAbility == null)
      return;
    this.isFocus = focusStateAbility.IsActive;
    if (!this.isFocus)
      return;
    characterUnit.beObject.CharacterLocomotion.TryStopAbility((Ability) focusStateAbility);
  }

  public void StopFire(CharacterUnit characterUnit)
  {
    characterUnit?.TryStopSkillAbility(SkillIndex.Skill_N, true);
  }

  public void SetPoseAnimator(CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null || !this.animatorState.HasFlag((Enum) AnimatorMonitor.AnimatorState.Pose1))
      return;
    nextBeUnit.beObject.AnimatorMonitor.SetPose1(true, this.poseIndex);
  }

  public void SetAnimator(CharacterUnit nextBeUnit)
  {
    if (nextBeUnit == null || (UnityEngine.Object) nextBeUnit.beObject == (UnityEngine.Object) null)
      return;
    if (!this.animatorState.HasFlag((Enum) AnimatorMonitor.AnimatorState.InSpawning) && !this.animatorState.HasFlag((Enum) AnimatorMonitor.AnimatorState.InFly))
      nextBeUnit.beObject.SetAnimatorState(this.animatorState);
    if (this.animatorState.HasFlag((Enum) AnimatorMonitor.AnimatorState.InRunning))
      nextBeUnit.beObject.lockRunning = true;
    if (this.animatorState.HasFlag((Enum) AnimatorMonitor.AnimatorState.Pose1))
      nextBeUnit.beObject.AnimatorMonitor.SetPose1(true, this.poseIndex);
    if (!this.stateName.StringIsNull())
      nextBeUnit.SetStateMachine(this.stateName, true);
    if (this.inAirState && !nextBeUnit.beObject.CharacterLocomotion.Grounded)
      nextBeUnit.AddState(StateFlag.InAir);
    nextBeUnit.beObject.CharacterLocomotion.Moving = this.isMoving;
    FocusState focusStateAbility = nextBeUnit.beObject.FocusStateAbility;
    if (this.isFocus && !nextBeUnit.WeaponIsSniper)
      nextBeUnit.beObject.CharacterLocomotion.TryStartAbility((Ability) focusStateAbility);
    else
      nextBeUnit.beObject.CharacterLocomotion.TryStopAbility((Ability) focusStateAbility);
  }

  public void DealCharacterVisible(CharacterUnit currentChara)
  {
    EntityExtension.HideEntityWithLoading(currentChara.UID);
  }
}
