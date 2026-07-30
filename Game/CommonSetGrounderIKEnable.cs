// Decompiled with JetBrains decompiler
// Type: CommonSetGrounderIKEnable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSetGrounderIKEnable : CommonComponentBase
{
  public SharedPBool Enabled;

  public override void OnAwake(int uid) => this.Enabled?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSetGrounderIKEnable grounderIkEnable = ReferencePool.Acquire<CommonSetGrounderIKEnable>();
    grounderIkEnable.Enabled = this.Enabled?.Copy();
    return (IComponent) grounderIkEnable;
  }

  public override void Clear()
  {
    SharedPBool enabled = this.Enabled;
    if (enabled == null)
      return;
    ((IReference) enabled).Release();
  }

  public override bool OnEnter()
  {
    if (this.Owner == null || (Object) this.Owner.beObject == (Object) null)
      return false;
    BeObject beObject = this.Owner.beObject;
    SharedPBool enabled = this.Enabled;
    int num = enabled != null ? (enabled.Value ? 1 : 0) : 0;
    beObject.SetGrounderIKEnable(num != 0);
    return true;
  }

  public override bool OnExit() => true;
}
