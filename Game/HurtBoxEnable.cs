// Decompiled with JetBrains decompiler
// Type: HurtBoxEnable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class HurtBoxEnable : 
  IUnitModifier,
  IDynamicReference,
  IDynamicCopy<IUnitModifier>,
  IReference
{
  public SharedPBool Enable;

  public void SafeSetReferenceID(int uid) => this.Enable?.SafeSetReferenceID(uid);

  public IUnitModifier Copy()
  {
    HurtBoxEnable hurtBoxEnable = ReferencePool.Acquire<HurtBoxEnable>();
    hurtBoxEnable.Enable = this.Enable?.Copy();
    return (IUnitModifier) hurtBoxEnable;
  }

  public void Clear()
  {
    SharedPBool enable = this.Enable;
    if (enable == null)
      return;
    ((IReference) enable).Release();
  }

  public void Modifier(BeUnit beUnit)
  {
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
      return;
    if (this.Enable == null)
      return;
    bool enable = this.Enable.Value;
    if ((Object) beUnit.beObject == (Object) null || (Object) beUnit.beObject.HurtBox == (Object) null)
      return;
    beUnit.beObject.HurtBox.EnableCollider(enable);
  }
}
