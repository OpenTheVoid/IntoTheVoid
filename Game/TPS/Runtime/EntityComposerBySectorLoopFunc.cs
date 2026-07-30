// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerBySectorLoopFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerBySectorLoopFunc : EntityComposerFuncBase
{
  public DynSharedPVector3 startRotSpaceDynamic;
  public SharedPInt LoopCount;
  public SharedPBool Loop;
  public EntityComposerBySectorLoopFunc.BindEventType mBindEventType;
  private GameEventMachineGun _bindEvent;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.startRotSpaceDynamic?.SafeSetReferenceID(uid);
    this.LoopCount?.SafeSetReferenceID(uid);
    this.Loop?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    base.Clear();
    DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    if (startRotSpaceDynamic != null)
      ((IReference) startRotSpaceDynamic).Release();
    SharedPInt loopCount = this.LoopCount;
    if (loopCount != null)
      ((IReference) loopCount).Release();
    SharedPBool loop = this.Loop;
    if (loop == null)
      return;
    ((IReference) loop).Release();
  }

  public override IEntityComposerFunc Copy()
  {
    EntityComposerBySectorLoopFunc bySectorLoopFunc = ReferencePool.Acquire<EntityComposerBySectorLoopFunc>();
    bySectorLoopFunc.StartPosFunc = this.StartPosFunc?.Copy();
    bySectorLoopFunc.Offset = this.Offset?.Copy();
    bySectorLoopFunc.StartRotFunc = this.StartRotFunc?.Copy();
    bySectorLoopFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    bySectorLoopFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    bySectorLoopFunc.CountFunc = this.CountFunc?.Copy();
    bySectorLoopFunc.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
    bySectorLoopFunc.LoopCount = this.LoopCount?.Copy();
    bySectorLoopFunc.mBindEventType = this.mBindEventType;
    bySectorLoopFunc.Loop = this.Loop?.Copy();
    return (IEntityComposerFunc) bySectorLoopFunc;
  }

  public override int GetRealCount()
  {
    IEntityGetCount countFunc = this.CountFunc;
    this.finalCount = countFunc != null ? countFunc.GetCount() : 0;
    return this.finalCount;
  }

  public override EntityComposition ComposeOne()
  {
    if (this.mBindEventType == EntityComposerBySectorLoopFunc.BindEventType.计数器绑定创造者)
    {
      if (!GameEventManager.HasGameEvents<GameEventMachineGun>((BaseUnit) this._caster))
        GameEventManager.AddGameEvent<GameEventMachineGun>((BaseUnit) this._caster);
      this._bindEvent = (GameEventMachineGun) Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this._caster, "GameEventMachineGun");
    }
    else if (this.mBindEventType == EntityComposerBySectorLoopFunc.BindEventType.计数器绑定实体)
    {
      if (!GameEventManager.HasGameEvents<GameEventMachineGun>((BaseUnit) this._owner))
        GameEventManager.AddGameEvent<GameEventMachineGun>((BaseUnit) this._owner);
      this._bindEvent = (GameEventMachineGun) Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this._owner, "GameEventMachineGun");
    }
    GameEventMachineGun bindEvent = this._bindEvent;
    SharedPInt loopCount = this.LoopCount;
    int maxCount = loopCount != null ? loopCount.Value : 0;
    SharedPBool loop = this.Loop;
    int num = loop != null ? (loop.Value ? 1 : 0) : 0;
    bindEvent.Invoke(maxCount, num != 0);
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    EntityComposition entityComposition = EntityComposition.New();
    DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    Quaternion quaternion = Quaternion.Euler((startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero) * (float) (this._bindEvent.CurIndex - this._bindEvent.Center));
    entityComposition.Position = vector3_1 + vector3_2;
    entityComposition.Rotation = quaternion * rotation;
    entityComposition.Scale = new Vector3(vector3_3.x, vector3_3.y, vector3_3.z);
    return entityComposition;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    if (this.mBindEventType == EntityComposerBySectorLoopFunc.BindEventType.计数器绑定创造者)
    {
      if (!GameEventManager.HasGameEvents<GameEventMachineGun>((BaseUnit) this._caster))
        GameEventManager.AddGameEvent<GameEventMachineGun>((BaseUnit) this._caster);
      this._bindEvent = (GameEventMachineGun) Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this._caster, "GameEventMachineGun");
    }
    else if (this.mBindEventType == EntityComposerBySectorLoopFunc.BindEventType.计数器绑定实体)
    {
      if (!GameEventManager.HasGameEvents<GameEventMachineGun>((BaseUnit) this._owner))
        GameEventManager.AddGameEvent<GameEventMachineGun>((BaseUnit) this._owner);
      this._bindEvent = (GameEventMachineGun) Singleton<GameEventManager>.instance.GetSpecifyGameEvents((BaseUnit) this._owner, "GameEventMachineGun");
    }
    GameEventMachineGun bindEvent = this._bindEvent;
    SharedPInt loopCount = this.LoopCount;
    int maxCount = loopCount != null ? loopCount.Value : 0;
    SharedPBool loop = this.Loop;
    int num = loop != null ? (loop.Value ? 1 : 0) : 0;
    bindEvent.Invoke(maxCount, num != 0);
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    for (int index = 0; index < this.finalCount; ++index)
    {
      DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
      Quaternion quaternion = Quaternion.Euler((startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero) * (float) (this._bindEvent.CurIndex - this._bindEvent.Center));
      this.m_PosArray[index] = vector3_1 + vector3_2;
      this.m_RotationArray[index] = quaternion * rotation;
      this.m_ScaleArray[index] = new Vector3(vector3_3.x, vector3_3.y, vector3_3.z);
    }
  }

  public enum BindEventType : byte
  {
    计数器绑定实体,
    计数器绑定创造者,
  }
}
