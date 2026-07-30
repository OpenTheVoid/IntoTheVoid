// Decompiled with JetBrains decompiler
// Type: TransformTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using CommonInterface;
using GameFramework;
using UnityEngine;

#nullable disable
public class TransformTarget : CinemachineTargetBase
{
  public ITransform target;

  public override void Clear()
  {
    base.Clear();
    ((IReference) this.target)?.Clear();
  }

  public override ICinemachineTarget Copy()
  {
    TransformTarget transformTarget = ReferencePool.Acquire<TransformTarget>();
    transformTarget.target = this.target?.Copy();
    transformTarget.weight = this.weight?.Copy();
    transformTarget.radius = this.radius?.Copy();
    return (ICinemachineTarget) transformTarget;
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.target?.SafeSetReferenceID(uid);
  }

  public override void Modifier(CinemachineTargetGroup targetGroup)
  {
    base.Modifier(targetGroup);
    if (this.target == null || !((Object) targetGroup != (Object) null))
      return;
    float num1 = this.weight != null ? this.weight.Value : 1f;
    float num2 = this.radius != null ? this.radius.Value : 1f;
    targetGroup.AddMember(this.target.GetValue(), num1, num2);
  }
}
