// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.OverallScaleUseCreator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class OverallScaleUseCreator : EntityGetScaleFunc
{
  public SharedPFloat scale;
  public SharedPBool useCreatorScale;
  public SharedPBeUnit scaleUnit;

  public override void SafeSetReferenceID(int uid)
  {
    this.scale?.SafeSetReferenceID(uid);
    this.useCreatorScale?.SafeSetReferenceID(uid);
    this.scaleUnit?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartScale Copy()
  {
    OverallScaleUseCreator overallScaleUseCreator = ReferencePool.Acquire<OverallScaleUseCreator>();
    overallScaleUseCreator.scale = this.scale?.Copy();
    overallScaleUseCreator.useCreatorScale = this.useCreatorScale?.Copy();
    overallScaleUseCreator.scaleUnit = this.scaleUnit?.Copy();
    return (IEntityGetStartScale) overallScaleUseCreator;
  }

  public override void Clear()
  {
    SharedPFloat scale = this.scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPBool useCreatorScale = this.useCreatorScale;
    if (useCreatorScale != null)
      ((IReference) useCreatorScale).Release();
    SharedPBeUnit scaleUnit = this.scaleUnit;
    if (scaleUnit == null)
      return;
    ((IReference) scaleUnit).Release();
  }

  public override Vector3 GetScale()
  {
    Vector3 scale = Vector3.one;
    if (this.scale != null)
      scale = new Vector3(this.scale.Value, this.scale.Value, this.scale.Value);
    if (this.scaleUnit?.Value != null && !this.scaleUnit.Value.Invalid())
    {
      BeObject beObject = this.scaleUnit.Value.beObject;
      float num = beObject != null ? beObject.transform.localScale.x : 1f;
      scale *= num;
    }
    else
    {
      SharedPBool useCreatorScale = this.useCreatorScale;
      if ((useCreatorScale != null ? (useCreatorScale.Value ? 1 : 0) : 0) != 0 && this._caster != null && (Object) this._caster.beObject != (Object) null)
      {
        float x = this._caster.beObject.transform.localScale.x;
        scale *= x;
      }
    }
    return scale;
  }
}
