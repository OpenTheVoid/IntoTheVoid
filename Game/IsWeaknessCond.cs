// Decompiled with JetBrains decompiler
// Type: IsWeaknessCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class IsWeaknessCond : ConditionBase
{
  public SharedPGameObject InputObj;
  public SharedPBool isWeakness;

  public override void OnAwake(int uid)
  {
    this.InputObj?.SafeSetReferenceID(uid);
    this.isWeakness?.SafeSetReferenceID(uid);
  }

  public override bool OnCondition()
  {
    if (this.InputObj == null || (Object) this.InputObj.Value == (Object) null || this.isWeakness == null)
      return false;
    HurtBox component = this.InputObj.Value.GetComponent<HurtBox>();
    if ((Object) component == (Object) null)
      return false;
    bool? isWeakness = component.AttachPointUnit?.IsWeakness;
    bool flag = this.isWeakness.GetValue();
    return isWeakness ?? default == flag & isWeakness.HasValue;
  }

  public override IConditionComponent Copy()
  {
    IsWeaknessCond isWeaknessCond = ReferencePool.Acquire<IsWeaknessCond>();
    isWeaknessCond.InputObj = this.InputObj?.Copy();
    isWeaknessCond.isWeakness = this.isWeakness?.Copy();
    return (IConditionComponent) isWeaknessCond;
  }

  public override void Clear()
  {
    SharedPGameObject inputObj = this.InputObj;
    if (inputObj != null)
      ((IReference) inputObj).Release();
    SharedPBool isWeakness = this.isWeakness;
    if (isWeakness == null)
      return;
    ((IReference) isWeakness).Release();
  }
}
