// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EmyAimIK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using RootMotion.FinalIK;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EmyAimIK : AimIKTranslateBase
{
  private readonly AimIK[] aimIKArray;
  private readonly Dictionary<int, (AimIK, GameObject)> aimIKDict;
  private Dictionary<int, (AnimatorMonitor.IKPriority, Vector3)> fixedPosDict;
  private Dictionary<int, (AnimatorMonitor.IKPriority, Transform)> fixedTargetGroup;
  private Dictionary<int, bool> skillLogicIKTrackDict;
  private ILookSource lookSource;
  private readonly EmyAimIK.EmySingleIKStateData[] singleIKStateData;
  private Dictionary<int, (BeUnit unit, Action onDeath)> lookUnitTrack;
  private Dictionary<int, Vector3> initialAxisDict;

  public EmyAimIK(AnimStateController stateCtrl)
    : base(stateCtrl)
  {
    this.aimIKArray = this.animStateCtrl.transform.GetComponentsInChildren<AimIK>();
    this.aimIKDict = new Dictionary<int, (AimIK, GameObject)>();
    this.fixedPosDict = new Dictionary<int, (AnimatorMonitor.IKPriority, Vector3)>();
    this.fixedTargetGroup = new Dictionary<int, (AnimatorMonitor.IKPriority, Transform)>();
    this.skillLogicIKTrackDict = new Dictionary<int, bool>();
    this.singleIKStateData = new EmyAimIK.EmySingleIKStateData[this.aimIKArray.Length];
    this.initialAxisDict = new Dictionary<int, Vector3>();
    for (int key = 0; key < this.aimIKArray.Length; ++key)
    {
      GameObject gameObject = new GameObject();
      this.aimIKArray[key].solver.target = gameObject.transform;
      this.aimIKDict[key] = (this.aimIKArray[key], gameObject);
      this.aimIKArray[key].solver.IKPositionWeight = 0.0f;
      this.singleIKStateData[key] = new EmyAimIK.EmySingleIKStateData(this.aimIKArray[key]);
      if (this.aimIKArray[key].solver != null)
        this.initialAxisDict[key] = this.aimIKArray[key].solver.axis;
    }
  }

  public void ResetAfterInterrupt()
  {
    for (int key = 0; key < this.aimIKArray.Length; ++key)
    {
      AimIK aimIk = this.aimIKArray[key];
      if (!((UnityEngine.Object) aimIk == (UnityEngine.Object) null))
      {
        aimIk.enabled = true;
        aimIk.solver.IKPositionWeight = 0.0f;
        aimIk.solver.FixTransforms();
        Vector3 vector3_1;
        if (this.initialAxisDict != null && this.initialAxisDict.TryGetValue(key, out vector3_1))
        {
          aimIk.solver.axis = vector3_1;
        }
        else
        {
          Vector3 vector3_2 = aimIk.solver.transform.InverseTransformVector(aimIk.transform.rotation * this.animStateCtrl.AnimatedDirection);
          aimIk.solver.axis = vector3_2;
        }
        this.singleIKStateData[key]?.ResetBlendState();
      }
    }
    if (this.fixedTargetGroup != null)
      this.fixedTargetGroup.Clear();
    if (this.fixedPosDict != null)
      this.fixedPosDict.Clear();
    if (this.skillLogicIKTrackDict != null)
      this.skillLogicIKTrackDict.Clear();
    this.CleanupExpiredSkillLogicStates();
  }

  public void PrepareBlendInOnRecover()
  {
    for (int key = 0; key < this.aimIKArray.Length; ++key)
    {
      AimIK aimIk = this.aimIKArray[key];
      if (!((UnityEngine.Object) aimIk == (UnityEngine.Object) null))
      {
        aimIk.enabled = true;
        aimIk.solver.IKPositionWeight = 0.0f;
        Vector3 vector3_1;
        if (this.initialAxisDict != null && this.initialAxisDict.TryGetValue(key, out vector3_1))
        {
          aimIk.solver.axis = vector3_1;
        }
        else
        {
          Vector3 vector3_2 = aimIk.solver.transform.InverseTransformVector(aimIk.transform.rotation * this.animStateCtrl.AnimatedDirection);
          aimIk.solver.axis = vector3_2;
        }
        this.singleIKStateData[key]?.ResetBlendState();
      }
    }
  }

  public override bool RefreshIK(BeObject beObject, AnimatorMonitor monitor)
  {
    if ((bool) (UnityEngine.Object) beObject)
    {
      BeUnit beUnit = beObject.beUnit;
      if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) == 0 && monitor.VfxIKValid && !LinqExtensions.IsNullOrEmpty<AimIK>((IList<AimIK>) this.aimIKArray))
      {
        this.CleanupExpiredSkillLogicStates();
        this.BlendOutTime = monitor.skillLogicIKBlendOutTime;
        this.BlendInTime = monitor.skillLogicIKBlendInTime;
        EnemyIKArray vfxIkData = monitor.vfxIKData as EnemyIKArray;
        foreach (KeyValuePair<int, (AimIK, GameObject)> keyValuePair in this.aimIKDict)
        {
          EnemyIKSettingData ikDataByIndex = vfxIkData?.GetIKDataByIndex(keyValuePair.Key);
          int num = ikDataByIndex != null ? (int) ikDataByIndex.IKTarget : 10;
          bool flag1 = this.skillLogicIKTrackDict.ContainsKey(keyValuePair.Key) && this.skillLogicIKTrackDict[keyValuePair.Key];
          bool flag2 = monitor.inSkillLogicIkTrack | flag1 && ikDataByIndex != null;
          EmyAimIK.EmySingleIKStateData singleIkStateData = this.singleIKStateData[keyValuePair.Key];
          singleIkStateData.blendInDur = this.BlendInTime;
          singleIkStateData.blendOutDur = this.BlendOutTime;
          if (num == 30)
          {
            (AnimatorMonitor.IKPriority, Vector3) tuple;
            if (!this.fixedPosDict.TryGetValue(keyValuePair.Key, out tuple))
            {
              singleIkStateData.blendInDur = 0.0f;
              singleIkStateData.blendOutDur = 0.0f;
              singleIkStateData.SetIKWeightZero();
            }
            else if (tuple.Item1 != AnimatorMonitor.IKPriority.Skill | flag2)
              singleIkStateData.SetAimIKPos(keyValuePair.Value.Item1, keyValuePair.Value.Item2, tuple.Item2, ikDataByIndex);
            else
              singleIkStateData.SetIKWeightZero();
          }
          else
          {
            Transform transform = (Transform) null;
            (AnimatorMonitor.IKPriority, Transform) tuple;
            if (this.fixedTargetGroup.TryGetValue(keyValuePair.Key, out tuple) && tuple.Item1 != AnimatorMonitor.IKPriority.Skill | flag2)
              transform = tuple.Item2;
            if ((bool) (UnityEngine.Object) transform)
              singleIkStateData.SetAimIKPos(keyValuePair.Value.Item1, keyValuePair.Value.Item2, transform.position, ikDataByIndex);
            else
              singleIkStateData.SetIKWeightZero();
          }
        }
        return true;
      }
    }
    return false;
  }

  public override bool OnDeadIK(AnimatorMonitor monitor) => true;

  public void SetFixedTarget(int index, AnimatorMonitor.IKPriority priority, Transform transform)
  {
    if (!(bool) (UnityEngine.Object) transform)
    {
      this.fixedTargetGroup?.Remove(index);
      this.skillLogicIKTrackDict?.Remove(index);
    }
    else if (!this.aimIKDict.ContainsKey(index))
    {
      LogManager.LogError($"怪物IK 索引越界 index={index}");
    }
    else
    {
      this.fixedTargetGroup = this.fixedTargetGroup ?? new Dictionary<int, (AnimatorMonitor.IKPriority, Transform)>();
      this.fixedTargetGroup[index] = (priority, transform);
      if (priority == AnimatorMonitor.IKPriority.Skill)
        return;
      this.skillLogicIKTrackDict[index] = true;
    }
  }

  public void SetLookAtUnit(
    int index,
    AnimatorMonitor.IKPriority priority,
    BeUnit unit,
    TPSData.PointType point)
  {
    (BeUnit unit, Action onDeath) tuple;
    if (this.lookUnitTrack != null && this.lookUnitTrack.TryGetValue(index, out tuple))
    {
      if (tuple.unit != null && tuple.onDeath != null)
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) tuple.unit, "OnDeath", tuple.onDeath);
      this.lookUnitTrack.Remove(index);
    }
    if (unit == null || unit.Invalid() || unit.IsDead || unit.isDestroyed || (UnityEngine.Object) unit.beObject == (UnityEngine.Object) null)
    {
      this.RmvIKDataByPriority(priority, index);
    }
    else
    {
      if ((UnityEngine.Object) unit.beObject.GetPointGameObject(point) != (UnityEngine.Object) null)
        this.SetFixedTarget(index, priority, unit.beObject.GetPointGameObject(point).transform);
      else
        this.SetFixedTarget(index, priority, unit.beObject.transform);
      Action action = (Action) (() =>
      {
        this.RmvIKDataByPriority(priority, index);
        if (this.lookUnitTrack == null)
          return;
        this.lookUnitTrack.Remove(index);
      });
      if (this.lookUnitTrack == null)
        this.lookUnitTrack = new Dictionary<int, (BeUnit, Action)>();
      this.lookUnitTrack[index] = (unit, action);
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) unit, "OnDeath", action);
    }
  }

  public void SetFixedVec(int index, AnimatorMonitor.IKPriority priority, Vector3 pos)
  {
    if (!this.aimIKDict.ContainsKey(index))
    {
      LogManager.LogError($"怪物IK 索引越界 index={index}");
    }
    else
    {
      this.fixedPosDict = this.fixedPosDict ?? new Dictionary<int, (AnimatorMonitor.IKPriority, Vector3)>();
      this.fixedPosDict[index] = (priority, pos);
      if (priority != AnimatorMonitor.IKPriority.Skill)
        return;
      this.skillLogicIKTrackDict[index] = true;
    }
  }

  public void RmvIKDataByPriority(AnimatorMonitor.IKPriority priority, int index)
  {
    (AnimatorMonitor.IKPriority, Transform) tuple1;
    if (this.fixedTargetGroup.TryGetValue(index, out tuple1) && tuple1.Item1 <= priority)
    {
      this.fixedTargetGroup.Remove(index);
      if (priority == AnimatorMonitor.IKPriority.Skill)
        this.skillLogicIKTrackDict.Remove(index);
    }
    (AnimatorMonitor.IKPriority, Vector3) tuple2;
    if (!this.fixedPosDict.TryGetValue(index, out tuple2) || tuple2.Item1 > priority)
      return;
    this.fixedPosDict.Remove(index);
    if (priority != AnimatorMonitor.IKPriority.Skill)
      return;
    this.skillLogicIKTrackDict.Remove(index);
  }

  public void CleanupExpiredSkillLogicStates()
  {
    List<int> intList = new List<int>();
    foreach (int key in this.skillLogicIKTrackDict.Keys)
    {
      (AnimatorMonitor.IKPriority, Vector3) tuple1;
      (AnimatorMonitor.IKPriority, Transform) tuple2;
      if ((!this.fixedPosDict.TryGetValue(key, out tuple1) || tuple1.Item1 != AnimatorMonitor.IKPriority.Skill ? (!this.fixedTargetGroup.TryGetValue(key, out tuple2) ? 0 : (tuple2.Item1 == AnimatorMonitor.IKPriority.Skill ? 1 : 0)) : 1) == 0)
        intList.Add(key);
    }
    foreach (int key in intList)
      this.skillLogicIKTrackDict.Remove(key);
  }

  public override Transform GetIKObj()
  {
    return this.aimIKDict == null || this.aimIKDict.Count <= 0 ? (Transform) null : this.aimIKDict.First<KeyValuePair<int, (AimIK, GameObject)>>().Value.Item2.transform;
  }

  public override void OverrideIKWeight(float overrideIKValue)
  {
    if (LinqExtensions.IsNullOrEmpty<AimIK>((IList<AimIK>) this.aimIKArray))
      return;
    foreach (AimIK aimIk in this.aimIKArray)
    {
      if ((UnityEngine.Object) aimIk != (UnityEngine.Object) null && aimIk.solver != null)
      {
        aimIk.solver.IKPositionWeight = overrideIKValue;
        aimIk.solver.axis = aimIk.solver.transform.InverseTransformVector(aimIk.transform.rotation * this.animStateCtrl.AnimatedDirection);
      }
    }
  }

  public void StopSkill()
  {
    this.fixedPosDict?.Clear();
    this.fixedTargetGroup?.Clear();
    if (this.lookUnitTrack == null)
      return;
    foreach (KeyValuePair<int, (BeUnit unit, Action onDeath)> keyValuePair in this.lookUnitTrack)
    {
      if (keyValuePair.Value.unit != null && keyValuePair.Value.onDeath != null)
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) keyValuePair.Value.unit, "OnDeath", keyValuePair.Value.onDeath);
    }
    this.lookUnitTrack.Clear();
  }

  public override void Dispose()
  {
    Dictionary<int, (AimIK, GameObject)> aimIkDict = this.aimIKDict;
    // ISSUE: explicit non-virtual call
    if ((aimIkDict != null ? ((aimIkDict.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<int, (AimIK, GameObject)> keyValuePair in this.aimIKDict)
      {
        AimIK aimIk = keyValuePair.Value.Item1;
        if ((UnityEngine.Object) aimIk != (UnityEngine.Object) null)
        {
          aimIk.enabled = true;
          if (aimIk.solver != null)
          {
            aimIk.solver.IKPositionWeight = 0.0f;
            aimIk.solver.target = (Transform) null;
            Vector3 vector3;
            if (this.initialAxisDict != null && this.initialAxisDict.TryGetValue(keyValuePair.Key, out vector3))
              aimIk.solver.axis = vector3;
          }
        }
        GameObject gameObject = keyValuePair.Value.Item2;
        if ((bool) (UnityEngine.Object) gameObject)
          UnityEngine.Object.Destroy((UnityEngine.Object) gameObject);
        if (this.singleIKStateData != null && keyValuePair.Key < this.singleIKStateData.Length)
          this.singleIKStateData[keyValuePair.Key]?.ResetBlendState();
      }
      this.aimIKDict?.Clear();
    }
    this.fixedPosDict?.Clear();
    this.fixedTargetGroup?.Clear();
    this.skillLogicIKTrackDict?.Clear();
    this.blendOutTime = 0.0f;
    this.blendInTime = 0.0f;
    if (this.lookUnitTrack == null)
      return;
    foreach (KeyValuePair<int, (BeUnit unit, Action onDeath)> keyValuePair in this.lookUnitTrack)
    {
      if (keyValuePair.Value.unit != null && keyValuePair.Value.onDeath != null)
        Opsive.Shared.Events.EventHandler.UnregisterEvent((object) keyValuePair.Value.unit, "OnDeath", keyValuePair.Value.onDeath);
    }
    this.lookUnitTrack.Clear();
  }

  public enum IKState
  {
    Opened,
    Closed,
    BlendOut,
    BlendIn,
  }

  private class EmySingleIKStateData
  {
    private readonly AimIK aimIK;
    private float fullLerpTime;
    private Vector3 ikDampVel = Vector3.zero;
    public EmyAimIK.IKState ikState = EmyAimIK.IKState.Closed;
    private float zeroLerpTime;

    public EmySingleIKStateData(AimIK aimIK) => this.aimIK = aimIK;

    public float blendOutDur { private get; set; }

    public float blendInDur { private get; set; }

    public void ResetBlendState()
    {
      this.zeroLerpTime = 0.0f;
      this.fullLerpTime = 0.0f;
      this.ikState = EmyAimIK.IKState.Closed;
    }

    public void SetIKWeightZero()
    {
      if (!(bool) (UnityEngine.Object) this.aimIK)
        return;
      if (!this.aimIK.enabled)
        this.aimIK.enabled = true;
      if ((double) this.aimIK.solver.IKPositionWeight != 0.0)
      {
        if ((double) this.zeroLerpTime < (double) this.blendOutDur)
        {
          this.aimIK.solver.IKPositionWeight = math.lerp(this.aimIK.solver.IKPositionWeight, 0.0f, this.zeroLerpTime / this.blendOutDur);
          this.zeroLerpTime += Time.deltaTime;
          this.ikState = EmyAimIK.IKState.BlendOut;
        }
        else
        {
          this.ikState = EmyAimIK.IKState.Closed;
          this.aimIK.solver.IKPositionWeight = 0.0f;
        }
      }
      else
      {
        this.ikState = EmyAimIK.IKState.Closed;
        this.zeroLerpTime = 0.0f;
      }
    }

    public void SetAimIKPos(
      AimIK aim,
      GameObject ikObj,
      Vector3 pos,
      EnemyIKSettingData ikSettingData)
    {
      if (aim.solver == null || (UnityEngine.Object) aim.solver.transform == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) ikObj)
        return;
      if (ikSettingData == null)
      {
        ikObj.transform.position = Vector3.SmoothDamp(ikObj.transform.position, pos, ref this.ikDampVel, 0.0f);
      }
      else
      {
        Transform transform = aim.solver.transform;
        if (ikSettingData.IgnoreY)
          pos.y = aim.solver.transform.position.y;
        else if (ikSettingData.OnlyVertical)
        {
          float y = pos.y;
          Vector3 transformAxis = aim.solver.transformAxis;
          float magnitude = (pos - transform.position).magnitude;
          pos = transform.position + transformAxis.normalized * magnitude;
          pos.y = y;
        }
        float num1 = 1000f;
        Vector3 position = ikObj.transform.position;
        if ((double) ikSettingData.MaxAngleSpd > 0.0)
        {
          Vector3 vector3_1 = position - transform.position;
          Vector3 vector3_2 = pos - transform.position;
          Vector3 normalized = vector3_2.normalized;
          float num2 = Vector3.Angle(vector3_1.normalized, normalized) / ikSettingData.MaxAngleSpd;
          if ((double) num2 > 0.0)
          {
            vector3_2 = position - pos;
            num1 = vector3_2.magnitude / num2;
          }
        }
        if (!ikSettingData.SetPosition)
        {
          Vector3 vector3 = Vector3.MoveTowards(position, pos, num1 * GameGlobalManager.GlobalDeltaTime);
          ikObj.transform.position = vector3;
        }
        else
          ikObj.transform.position = pos;
      }
      if ((double) Math.Abs(aim.solver.IKPositionWeight - 1f) > 1.0 / 1000.0)
      {
        if ((double) this.fullLerpTime < (double) this.blendInDur)
        {
          aim.solver.IKPositionWeight = math.lerp(aim.solver.IKPositionWeight, 1f, this.fullLerpTime / this.blendInDur);
          this.fullLerpTime += Time.deltaTime;
          this.ikState = EmyAimIK.IKState.BlendIn;
        }
        else
        {
          this.ikState = EmyAimIK.IKState.Opened;
          aim.solver.IKPositionWeight = 1f;
        }
      }
      else
      {
        this.ikState = EmyAimIK.IKState.Opened;
        this.fullLerpTime = 0.0f;
      }
    }
  }
}
