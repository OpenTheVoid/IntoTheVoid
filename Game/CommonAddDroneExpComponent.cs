// Decompiled with JetBrains decompiler
// Type: CommonAddDroneExpComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class CommonAddDroneExpComponent : CommonComponentBase
{
  public SharedPInt ExpValue;

  public override void OnAwake(int uid) => this.ExpValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonAddDroneExpComponent droneExpComponent = ReferencePool.Acquire<CommonAddDroneExpComponent>();
    droneExpComponent.ExpValue = this.ExpValue?.Copy();
    return (IComponent) droneExpComponent;
  }

  public override void Clear()
  {
    SharedPInt expValue = this.ExpValue;
    if (expValue == null)
      return;
    ((IReference) expValue).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt expValue = this.ExpValue;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("GameEventDroneUpgrade", expValue != null ? expValue.Value : 0);
    return true;
  }

  public override bool OnExit() => true;
}
