// Decompiled with JetBrains decompiler
// Type: CommonWarningComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class CommonWarningComponent : CommonComponentBase
{
  public SharedPVector3 m_Pos;
  public SharedPVector3 m_Dir;
  public SharedPVector3 m_Scale;
  public DynSharedPVector3 m_ScaleV2 = (DynSharedPVector3) new DynSharedPFixedVector3();
  public SharedPInt m_LifeTime;
  public SharedPInt m_Prefab;
  public SharedPBool m_ShowProcess;
  public SharedPInt m_ProcessTime;
  public CommonWarningComponent.PrefabType prefabType;
  public SharedPInt angle;
  private int _handleIdGenerator;
  private Dictionary<int, CommonWarningComponent.RuntimeInfo> _runtimeHandle;
  private Vector3 _realScale;
  private Tweener _tweener;

  public override void OnAwake(int uid)
  {
    this.m_Pos?.SafeSetReferenceID(uid);
    this.m_Dir?.SafeSetReferenceID(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
    this.m_ScaleV2?.SafeSetReferenceID(uid);
    this.m_LifeTime?.SafeSetReferenceID(uid);
    this.m_Prefab?.SafeSetReferenceID(uid);
    this.m_ShowProcess?.SafeSetReferenceID(uid);
    this.m_ProcessTime?.SafeSetReferenceID(uid);
    this.angle?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonWarningComponent warningComponent = ReferencePool.Acquire<CommonWarningComponent>();
    warningComponent.m_Pos = this.m_Pos?.Copy();
    warningComponent.m_Dir = this.m_Dir?.Copy();
    warningComponent.m_Scale = this.m_Scale?.Copy();
    warningComponent.m_ScaleV2 = this.m_ScaleV2?.Copy();
    warningComponent.m_LifeTime = this.m_LifeTime?.Copy();
    warningComponent.m_Prefab = this.m_Prefab?.Copy();
    warningComponent.m_ShowProcess = this.m_ShowProcess?.Copy();
    warningComponent.m_ProcessTime = this.m_ProcessTime?.Copy();
    warningComponent.prefabType = this.prefabType;
    warningComponent.angle = this.angle?.Copy();
    return (IComponent) warningComponent;
  }

  public override void Clear()
  {
    SharedPVector3 pos = this.m_Pos;
    if (pos != null)
      ((IReference) pos).Release();
    SharedPVector3 dir = this.m_Dir;
    if (dir != null)
      ((IReference) dir).Release();
    SharedPVector3 scale = this.m_Scale;
    if (scale != null)
      ((IReference) scale).Release();
    DynSharedPVector3 scaleV2 = this.m_ScaleV2;
    if (scaleV2 != null)
      ((IReference) scaleV2).Release();
    SharedPInt lifeTime = this.m_LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPInt prefab = this.m_Prefab;
    if (prefab != null)
      ((IReference) prefab).Release();
    SharedPBool showProcess = this.m_ShowProcess;
    if (showProcess != null)
      ((IReference) showProcess).Release();
    SharedPInt processTime = this.m_ProcessTime;
    if (processTime != null)
      ((IReference) processTime).Release();
    SharedPInt angle = this.angle;
    if (angle == null)
      return;
    ((IReference) angle).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.SKill:
        this.Invoke(this.Self.OriginalCreator, this.Self, (BeUnit) null);
        break;
      case ComponentType.Buff:
        this.Invoke(this.Self.OriginalCreator, this.Self, ((BuffUnit) this.Self).Target?.GetBeUnit());
        break;
    }
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    if (this._runtimeHandle != null)
    {
      foreach (KeyValuePair<int, CommonWarningComponent.RuntimeInfo> keyValuePair in this._runtimeHandle)
        this.DisposeOne(keyValuePair.Key);
    }
    this._runtimeHandle?.Clear();
    this._runtimeHandle = (Dictionary<int, CommonWarningComponent.RuntimeInfo>) null;
    return base.OnExit();
  }

  public bool Invoke(BeUnit caster, BaseUnit self, BeUnit target)
  {
    if (this.m_Prefab == null)
    {
      LogManager.LogError("预警框没有配置预制体");
      return false;
    }
    ++this._handleIdGenerator;
    DynSharedPVector3 scaleV2 = this.m_ScaleV2;
    this._realScale = scaleV2 != null ? scaleV2.Value : this.m_Scale.Value;
    EntityExtension.ShowCommonEntity(this.m_Prefab.Value, (TPSFramework.CreateBeObjectSuccessCallback) (go1 =>
    {
      if ((UnityEngine.Object) go1 == (UnityEngine.Object) null)
      {
        LogManager.LogError($"@策划 [RES_LOAD_ERROR] ---> ID: {self.ExcelID} ---> path:{this.m_Prefab.Value}");
      }
      else
      {
        go1.transform.position = this.m_Pos.Value;
        if (this.m_Dir != null && this.m_Dir.Value != Vector3.zero)
          go1.transform.forward = this.m_Dir.Value;
        go1.gameObject.CustomActive(true);
        IndicatorEffectTool indicatorEffectTool1 = go1.gameObject.SafeAddComponent<IndicatorEffectTool>();
        indicatorEffectTool1.OriginCreate = caster;
        indicatorEffectTool1.OnObjectCreate();
        if (this.prefabType == CommonWarningComponent.PrefabType.Box)
        {
          go1.transform.localScale = this._realScale;
          indicatorEffectTool1.DoScale();
        }
        else if (this.prefabType == CommonWarningComponent.PrefabType.Circle)
        {
          go1.transform.localScale = Vector3.zero;
          indicatorEffectTool1.DoTransformScale(this._realScale, 0.2f);
          indicatorEffectTool1.DoSectorAngela(360);
        }
        else if (this.prefabType == CommonWarningComponent.PrefabType.Sector)
        {
          go1.transform.localScale = Vector3.zero;
          indicatorEffectTool1.DoTransformScale(this._realScale, 0.2f);
          IndicatorEffectTool indicatorEffectTool2 = indicatorEffectTool1;
          SharedPInt angle1 = this.angle;
          int angle2 = angle1 != null ? angle1.Value : 0;
          indicatorEffectTool2.DoSectorAngela(angle2);
        }
        if (this.m_ShowProcess.Value)
          indicatorEffectTool1.DoProcess((float) this.m_ProcessTime.Value / 1000f);
        int handleIdInClosure = this._handleIdGenerator;
        CoroutineHandle coroutineHandle = Timing.CallDelayed((float) this.m_LifeTime.Value / 1000f, (Action) (() => this.DisposeOne(handleIdInClosure)));
        if (this._runtimeHandle == null)
          this._runtimeHandle = new Dictionary<int, CommonWarningComponent.RuntimeInfo>();
        this._runtimeHandle[this._handleIdGenerator] = new CommonWarningComponent.RuntimeInfo()
        {
          Timer = coroutineHandle,
          GO1 = (BaseObject) go1
        };
      }
    }));
    return true;
  }

  private void DisposeOne(int handleId)
  {
    if (!this._runtimeHandle.ContainsKey(handleId))
      return;
    CommonWarningComponent.RuntimeInfo runtimeInfo = this._runtimeHandle[handleId];
    if ((UnityEngine.Object) runtimeInfo.GO1 == (UnityEngine.Object) null)
      return;
    Timing.KillCoroutines(runtimeInfo.Timer);
    EntityExtension.HideCommonEntity(runtimeInfo.GO1);
    runtimeInfo.GO1 = (BaseObject) null;
  }

  public enum PrefabType : byte
  {
    Sector,
    Box,
    Circle,
    Other,
  }

  private class RuntimeInfo
  {
    public CoroutineHandle Timer;
    public BaseObject GO1;
  }

  public enum PrefabScaleType : byte
  {
    缩放xyz轴,
    只缩放z轴,
  }
}
