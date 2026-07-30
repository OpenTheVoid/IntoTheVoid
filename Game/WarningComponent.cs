// Decompiled with JetBrains decompiler
// Type: WarningComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class WarningComponent : SkillComponentBase
{
  public ChooseTarget TargetType;
  public TPSData.PointType PointType;
  public SharedPVector3 TargetOffset;
  public SharedPVector3 Scale;
  public SharedPInt LifeTime;
  public SharedPBool ShowProcess;
  public SharedPInt ProcessTime;
  public SharedPInt Prefab;
  public SharedPVector3 R_Position;
  public WarningComponent.PrefabType m_Type;
  private WarningComponent.SkillWarningRuntimeInfo _info;

  public override void OnAwake(int uid)
  {
    this.TargetOffset?.SafeSetReferenceID(uid);
    this.Scale?.SafeSetReferenceID(uid);
    this.LifeTime?.SafeSetReferenceID(uid);
    this.ShowProcess?.SafeSetReferenceID(uid);
    this.ProcessTime?.SafeSetReferenceID(uid);
    this.Prefab?.SafeSetReferenceID(uid);
    this.R_Position?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    WarningComponent warningComponent = ReferencePool.Acquire<WarningComponent>();
    warningComponent.TargetType = this.TargetType;
    warningComponent.PointType = this.PointType;
    warningComponent.TargetOffset = this.TargetOffset?.Copy();
    warningComponent.Scale = this.Scale?.Copy();
    warningComponent.LifeTime = this.LifeTime?.Copy();
    warningComponent.ShowProcess = this.ShowProcess?.Copy();
    warningComponent.ProcessTime = this.ProcessTime?.Copy();
    warningComponent.Prefab = this.Prefab?.Copy();
    warningComponent.R_Position = this.R_Position?.Copy();
    warningComponent.m_Type = this.m_Type;
    return (IComponent) warningComponent;
  }

  public override void Clear()
  {
    SharedPVector3 targetOffset = this.TargetOffset;
    if (targetOffset != null)
      ((IReference) targetOffset).Release();
    SharedPVector3 scale = this.Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPBool showProcess = this.ShowProcess;
    if (showProcess != null)
      ((IReference) showProcess).Release();
    SharedPInt processTime = this.ProcessTime;
    if (processTime != null)
      ((IReference) processTime).Release();
    SharedPInt prefab = this.Prefab;
    if (prefab != null)
      ((IReference) prefab).Release();
    SharedPVector3 rPosition = this.R_Position;
    if (rPosition == null)
      return;
    ((IReference) rPosition).Release();
  }

  public override bool OnEnter()
  {
    this.WarningComponentOnEnter();
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.WarningComponent_OnExit();
    return base.OnExit();
  }

  private void WarningComponentOnEnter()
  {
    GameObject byChooseTarget = Utility.GetByChooseTarget((SkillComponentBase) this, this.TargetType, this.PointType);
    if ((UnityEngine.Object) byChooseTarget == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "预警框配置错误：找不到目标");
    }
    else
    {
      Vector3 targetPos = byChooseTarget.transform.position + this.TargetOffset.Value;
      this.R_Position = this.R_Position ?? new SharedPVector3();
      this.R_Position.Value = targetPos;
      if (this.Prefab == null)
        Debug.LogError((object) "预警框没有配置预制体");
      else
        EntityExtension.ShowCommonEntity(this.Prefab.Value, (TPSFramework.CreateBeObjectSuccessCallback) (prefabGO =>
        {
          prefabGO.transform.position = targetPos;
          prefabGO.gameObject.CustomActive(true);
          IndicatorEffectTool indicatorEffectTool = prefabGO.gameObject.SafeAddComponent<IndicatorEffectTool>();
          indicatorEffectTool.OnObjectCreate();
          if (this.m_Type == WarningComponent.PrefabType.Box)
          {
            prefabGO.transform.localScale = this.Scale.Value;
            indicatorEffectTool.DoScale();
          }
          else if (this.m_Type == WarningComponent.PrefabType.Circle || this.m_Type == WarningComponent.PrefabType.Sector)
          {
            prefabGO.transform.localScale = Vector3.zero;
            ShortcutExtensions.DOScale(prefabGO.transform, this.Scale.Value, 0.2f);
          }
          if (this.ShowProcess.Value)
            indicatorEffectTool.DoProcess((float) this.ProcessTime.Value / 1000f);
          CoroutineHandle coroutineHandle = Timing.CallDelayed((float) this.LifeTime.Value / 1000f, new Action(__onDone));
          this._info = new WarningComponent.SkillWarningRuntimeInfo();
          this._info.coHandle = coroutineHandle;
          this._info.warningGO1 = (BaseObject) prefabGO;
        }));
    }

    void __onDone()
    {
      if (this._info == null)
        return;
      EntityExtension.HideCommonEntity(this._info.warningGO1);
      this._info = (WarningComponent.SkillWarningRuntimeInfo) null;
    }
  }

  private void WarningComponent_OnExit()
  {
    if (this._info == null)
      return;
    WarningComponent.SkillWarningRuntimeInfo info = this._info;
    Timing.KillCoroutines(info.coHandle);
    EntityExtension.HideCommonEntity(info.warningGO1);
    this._info = (WarningComponent.SkillWarningRuntimeInfo) null;
  }

  public enum PrefabType : byte
  {
    Sector,
    Box,
    Circle,
    Other,
  }

  public class SkillWarningRuntimeInfo
  {
    public CoroutineHandle coHandle;
    public BaseObject warningGO1;
  }
}
