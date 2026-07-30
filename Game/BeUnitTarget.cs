// Decompiled with JetBrains decompiler
// Type: BeUnitTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BeUnitTarget : CinemachineTargetBase
{
  public SharedPBeUnit target;

  public override void Clear()
  {
    base.Clear();
    SharedPBeUnit target = this.target;
    if (target == null)
      return;
    ((IReference) target).Release();
  }

  public override ICinemachineTarget Copy()
  {
    BeUnitTarget beUnitTarget = ReferencePool.Acquire<BeUnitTarget>();
    beUnitTarget.target = this.target?.Copy();
    beUnitTarget.weight = this.weight?.Copy();
    beUnitTarget.radius = this.radius?.Copy();
    return (ICinemachineTarget) beUnitTarget;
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
    BeObject beObject = this.target.Value.beObject;
    float num1 = this.weight != null ? this.weight.Value : 1f;
    float num2 = this.radius != null ? this.radius.Value : 1f;
    targetGroup.AddMember(beObject.transform, num1, num2);
  }
}
