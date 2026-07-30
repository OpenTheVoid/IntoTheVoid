// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerFuncBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class EntityComposerFuncBase : 
  IEntityComposerFunc,
  IDynamicParams<IEntityComposerFunc>,
  IDynamicReference,
  IDynamicCopy<IEntityComposerFunc>,
  IReference,
  IDynamicEditorInit
{
  public IEntityGetStartPos StartPosFunc;
  public IEntityStartPosOffset Offset;
  public IEntityGetStartRotation StartRotFunc;
  public IEntityGetAfterRotation AfterRotFunc;
  public IEntityGetStartScale StartScaleFunc;
  public IEntityGetCount CountFunc;
  protected int finalCount;
  protected int _excelID;
  protected BeUnit _owner;
  protected BeUnit _caster;
  protected Vector3[] m_PosArray;
  protected Quaternion[] m_RotationArray;
  protected BeUnit[] m_TargetArray;
  protected Vector3[] m_ScaleArray;
  protected float[] m_TimerArray;
  protected float[][] ValArray;

  public virtual void SafeSetReferenceID(int uid)
  {
    this.StartPosFunc?.SafeSetReferenceID(uid);
    this.Offset?.SafeSetReferenceID(uid);
    this.StartRotFunc?.SafeSetReferenceID(uid);
    this.AfterRotFunc?.SafeSetReferenceID(uid);
    this.StartScaleFunc?.SafeSetReferenceID(uid);
    this.CountFunc?.SafeSetReferenceID(uid);
  }

  public virtual void Clear()
  {
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    if (startPosFunc != null)
      ((IReference) startPosFunc).Release();
    IEntityStartPosOffset offset = this.Offset;
    if (offset != null)
      ((IReference) offset).Release();
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    if (startRotFunc != null)
      ((IReference) startRotFunc).Release();
    IEntityGetAfterRotation afterRotFunc = this.AfterRotFunc;
    if (afterRotFunc != null)
      ((IReference) afterRotFunc).Release();
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    if (startScaleFunc != null)
      ((IReference) startScaleFunc).Release();
    IEntityGetCount countFunc = this.CountFunc;
    if (countFunc == null)
      return;
    ((IReference) countFunc).Release();
  }

  public abstract IEntityComposerFunc Copy();

  public virtual void Init(int excelID, BeUnit owner, BeUnit caster)
  {
    this._excelID = excelID;
    this._owner = owner;
    this._caster = caster;
    this.StartPosFunc?.Init(excelID, owner, caster);
    this.StartRotFunc?.Init(excelID, owner, caster);
    this.StartScaleFunc?.Init(excelID, owner, caster);
  }

  public virtual int GetRealCount() => this.finalCount;

  public virtual EntityComposition ComposeOne()
  {
    LogManager.LogError($"未实现单个实体创建方式,请联系程序!!! {this._excelID} {this.GetType().ToString()}");
    IEntityComposer[] entityComposerArray = this.Compose();
    return !(entityComposerArray[0] is EntityComposition) ? new EntityComposition() : (EntityComposition) entityComposerArray[0];
  }

  public virtual IEntityComposer[] Compose()
  {
    this.InternalCompose(this.finalCount);
    IEntityComposer[] entityComposerArray = GameFramework.Pool.ArrayPool<IEntityComposer>.Shared.Rent(this.finalCount);
    for (int index = 0; index < this.finalCount; ++index)
    {
      EntityComposition entityComposition = EntityComposition.New() with
      {
        Position = this.m_PosArray[index],
        Rotation = this.m_RotationArray[index],
        Scale = this.m_ScaleArray[index],
        Target = this.m_TargetArray[index],
        DelayTimer = this.m_TimerArray[index],
        ValArray = this.ValArray[index]
      };
      entityComposerArray[index] = (IEntityComposer) entityComposition;
    }
    GameFramework.Pool.ArrayPool<float>.Shared.Return(this.m_TimerArray, true);
    GameFramework.Pool.ArrayPool<Vector3>.Shared.Return(this.m_PosArray, true);
    GameFramework.Pool.ArrayPool<Quaternion>.Shared.Return(this.m_RotationArray, true);
    GameFramework.Pool.ArrayPool<BeUnit>.Shared.Return(this.m_TargetArray, true);
    GameFramework.Pool.ArrayPool<Vector3>.Shared.Return(this.m_ScaleArray, true);
    GameFramework.Pool.ArrayPool<float[]>.Shared.Return(this.ValArray, true);
    return entityComposerArray;
  }

  protected virtual void InternalCompose(int count)
  {
    this.finalCount = count;
    this.m_TimerArray = GameFramework.Pool.ArrayPool<float>.Shared.Rent(count);
    this.m_PosArray = GameFramework.Pool.ArrayPool<Vector3>.Shared.Rent(count);
    this.m_RotationArray = GameFramework.Pool.ArrayPool<Quaternion>.Shared.Rent(count);
    this.m_TargetArray = GameFramework.Pool.ArrayPool<BeUnit>.Shared.Rent(count);
    this.m_ScaleArray = GameFramework.Pool.ArrayPool<Vector3>.Shared.Rent(count);
    this.ValArray = GameFramework.Pool.ArrayPool<float[]>.Shared.Rent(count);
  }

  protected virtual void InternalComposeOne() => this.finalCount = 1;
  public void EditorInit()
  {
  }
}
