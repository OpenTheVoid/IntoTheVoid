// Decompiled with JetBrains decompiler
// Type: CommonCreateDecalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;

#nullable disable
public class CommonCreateDecalComponent : CommonComponentBase
{
  public SharedPInt EffectID;
  public SharedPBool IsRandomEffect;
  public SharedPVector3 Position;
  public SharedPVector3 Offset;
  public SharedPVector3 Normal;
  public SharedPVector3 Forward;
  public SharedPFloat Time;
  public DynSharedPFixedVector3 Scale;
  public SharedPBool IsEntityScale;
  public SharedPBool IndependentLife;
  private List<SurfaceEntityData> _decalList;
  private CoroutineHandle killHandle;

  public override void EditorInit()
  {
    this.EffectID = SharedPInt.Acquire();
    this.IsRandomEffect = SharedPBool.Acquire();
    this.Position = SharedPVector3.Acquire();
    this.Offset = SharedPVector3.Acquire();
    this.Normal = SharedPVector3.Acquire();
    this.Time = SharedPFloat.Acquire();
    this.Scale = DynSharedPFixedVector3.EditorAcquireOne();
    this.IsEntityScale = SharedPBool.EditorAcquire();
    this.IndependentLife = SharedPBool.EditorAcquire(true);
  }

  public override void OnAwake(int uid)
  {
    this.EffectID?.SafeSetReferenceID(uid);
    this.IsRandomEffect?.SafeSetReferenceID(uid);
    this.Position?.SafeSetReferenceID(uid);
    this.Offset?.SafeSetReferenceID(uid);
    this.Normal?.SafeSetReferenceID(uid);
    this.Forward?.SafeSetReferenceID(uid);
    this.Time?.SafeSetReferenceID(uid);
    this.Scale?.SafeSetReferenceID(uid);
    this.IsEntityScale?.SafeSetReferenceID(uid);
    this.IndependentLife?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCreateDecalComponent createDecalComponent = ReferencePool.Acquire<CommonCreateDecalComponent>();
    createDecalComponent.EffectID = this.EffectID?.Copy();
    createDecalComponent.IsRandomEffect = this.IsRandomEffect?.Copy();
    createDecalComponent.Position = this.Position?.Copy();
    createDecalComponent.Offset = this.Offset?.Copy();
    createDecalComponent.Normal = this.Normal?.Copy();
    createDecalComponent.Forward = this.Forward?.Copy();
    createDecalComponent.Time = this.Time?.Copy();
    createDecalComponent.Scale = (DynSharedPFixedVector3) this.Scale?.Copy();
    createDecalComponent.IsEntityScale = this.IsEntityScale?.Copy();
    createDecalComponent.IndependentLife = this.IndependentLife?.Copy();
    return (IComponent) createDecalComponent;
  }

  public override void Clear()
  {
    SharedPInt effectId = this.EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPBool isRandomEffect = this.IsRandomEffect;
    if (isRandomEffect != null)
      ((IReference) isRandomEffect).Release();
    SharedPVector3 position = this.Position;
    if (position != null)
      ((IReference) position).Release();
    SharedPVector3 offset = this.Offset;
    if (offset != null)
      ((IReference) offset).Release();
    SharedPVector3 normal = this.Normal;
    if (normal != null)
      ((IReference) normal).Release();
    SharedPVector3 forward = this.Forward;
    if (forward != null)
      ((IReference) forward).Release();
    SharedPFloat time = this.Time;
    if (time != null)
      ((IReference) time).Release();
    DynSharedPFixedVector3 scale = this.Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPBool isEntityScale = this.IsEntityScale;
    if (isEntityScale != null)
      ((IReference) isEntityScale).Release();
    SharedPBool independentLife = this.IndependentLife;
    if (independentLife == null)
      return;
    ((IReference) independentLife).Release();
  }

  public override bool OnEnter()
  {
    if (this.Self == null || QualityManager.EffectLevel <= EffectLevel.Low)
      return false;
    if (this._decalList == null)
    {
      this._decalList = new List<SurfaceEntityData>();
      if (this.Type == ComponentType.SKill)
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.Caster, "OnDestroySkillEffect", new Action<int, int>(this.DelSkillDecal));
      else
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.Self, "OnDestroyEntityEffect", new Action<int, int>(this.DestroyDecal));
    }
    if (this.EffectID == null)
    {
      LogManager.LogError($"@策划 {this.Self.ExcelID} 贴花特效ID为空");
      return false;
    }
    if (this.Position == null)
    {
      LogManager.LogError($"@策划 {this.Self.ExcelID} 创建位置为null");
      return false;
    }
    int resID = this.EffectID.GetValue();
    Vector3 vector3_1 = this.Position.GetValue();
    SharedPVector3 offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.GetValue() : Vector3.zero;
    SharedPVector3 normal = this.Normal;
    Vector3 upwards = normal != null ? normal.GetValue() : Vector3.up;
    SharedPVector3 forward1 = this.Forward;
    Vector3 forward2 = forward1 != null ? forward1.GetValue() : Vector3.forward;
    SharedPFloat time1 = this.Time;
    float time2 = time1 != null ? time1.GetValue() : 0.0f;
    DynSharedPFixedVector3 scale1 = this.Scale;
    Vector3 scale2 = scale1 != null ? scale1.Value : Vector3.one;
    bool? nullable1 = this.IsEntityScale?.GetValue();
    SharedPBool independentLife1 = this.IndependentLife;
    bool independentLife2 = independentLife1 != null && independentLife1.GetValue();
    bool? nullable2 = nullable1;
    bool flag = true;
    if (nullable2 ?? default == flag & nullable2.HasValue)
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          scale2 = ((EntityUnit) this.Self).beObject.transform.localScale;
          break;
        case ComponentType.SKill:
          LogManager.LogError($"@策划 创建贴花组件:创造者是技能{this.Self.ExcelID}，读取不到实体");
          return false;
        case ComponentType.Buff:
          LogManager.LogError($"@策划 创建贴花组件:创造者是buff{this.Self.ExcelID}，读取不到实体");
          return false;
      }
    }
    Quaternion rotation = Quaternion.LookRotation(forward2, upwards);
    this.SpawnDecal(resID, vector3_1 + vector3_2, rotation, scale2, time2, independentLife2);
    return true;
  }

  public override bool OnExit()
  {
    if (this._decalList == null)
    {
      if (this.Type == ComponentType.SKill)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.Caster, "OnDestroySkillEffect", new Action<int, int>(this.DelSkillDecal));
      else
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.Self, "OnDestroyEntityEffect", new Action<int, int>(this.DestroyDecal));
      return true;
    }
    foreach (SurfaceEntityData decal in this._decalList)
      Singleton<SurfaceManager>.instance.UnSpawnDecal(decal);
    this._decalList.Clear();
    this._decalList = (List<SurfaceEntityData>) null;
    Timing.KillCoroutines(this.killHandle);
    return true;
  }

  private void DelSkillDecal(int skillID, int effectID)
  {
    if (!(this.Self is SkillUnitBase self) || skillID != self.ExcelID)
      return;
    this.DestroyDecal(effectID, 1);
  }

  private void DestroyDecal(int effectID, int number)
  {
    if (effectID == 0 || effectID != this.EffectID.GetValue() || this._decalList == null)
      return;
    foreach (SurfaceEntityData decal in this._decalList)
      Singleton<SurfaceManager>.instance.UnSpawnDecal(decal);
    this._decalList.Clear();
    this._decalList = (List<SurfaceEntityData>) null;
  }

  private void SpawnDecal(
    int resID,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float time,
    bool independentLife)
  {
    SharedPBool isRandomEffect = this.IsRandomEffect;
    if ((isRandomEffect != null ? (isRandomEffect.GetValue() ? 1 : 0) : 0) != 0)
    {
      Vector3 axis = rotation * Vector3.up;
      rotation *= Quaternion.AngleAxis(UnityEngine.Random.Range(0.0f, 360f), axis);
    }
    SurfaceEntityData surfaceEntityData = Singleton<SurfaceManager>.instance.SpawnDecal(resID, position, rotation, scale, true, time / 1000f, 1f);
    if (independentLife)
      return;
    this._decalList?.Add(surfaceEntityData);
  }
}
