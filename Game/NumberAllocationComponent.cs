// Decompiled with JetBrains decompiler
// Type: NumberAllocationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class NumberAllocationComponent : EntityComponentBase
{
  public SharedPInt quantity;
  public ChangeRule changerule;
  public SharedPFloat initialvalue;
  public SharedPFloat stored;

  public override void OnAwake(int uid)
  {
    this.quantity?.SafeSetReferenceID(uid);
    this.initialvalue?.SafeSetReferenceID(uid);
    this.stored?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    NumberAllocationComponent allocationComponent = ReferencePool.Acquire<NumberAllocationComponent>();
    allocationComponent.quantity = this.quantity?.Copy();
    allocationComponent.changerule = this.changerule;
    allocationComponent.initialvalue = this.initialvalue?.Copy();
    allocationComponent.stored = this.stored?.Copy();
    return (IComponent) allocationComponent;
  }

  public override void Clear()
  {
    SharedPInt quantity = this.quantity;
    if (quantity != null)
      ((IReference) quantity).Release();
    SharedPFloat initialvalue = this.initialvalue;
    if (initialvalue != null)
      ((IReference) initialvalue).Release();
    SharedPFloat stored = this.stored;
    if (stored == null)
      return;
    ((IReference) stored).Release();
  }

  public override bool OnEnter() => base.OnEnter();

  public override bool OnExit() => base.OnExit();
}
