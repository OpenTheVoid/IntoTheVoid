// Decompiled with JetBrains decompiler
// Type: BuffGetTargetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BuffGetTargetComponent : BuffComponentBase
{
  public SharedPBeUnit R_Target;

  public override void OnAwake(int uid) => this.R_Target?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    BuffGetTargetComponent getTargetComponent = ReferencePool.Acquire<BuffGetTargetComponent>();
    getTargetComponent.R_Target = this.R_Target?.Copy();
    return (IComponent) getTargetComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit rTarget = this.R_Target;
    if (rTarget == null)
      return;
    ((IReference) rTarget).Release();
  }

  public override bool OnEnter()
  {
    this.R_Target.Value = this.m_Buff.Target.GetBeUnit();
    return true;
  }
}
