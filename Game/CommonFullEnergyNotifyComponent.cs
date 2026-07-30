// Decompiled with JetBrains decompiler
// Type: CommonFullEnergyNotifyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonFullEnergyNotifyComponent : CommonComponentBase
{
  public SharedPBool IsShow;

  public override void OnAwake(int uid) => this.IsShow?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonFullEnergyNotifyComponent energyNotifyComponent = ReferencePool.Acquire<CommonFullEnergyNotifyComponent>();
    energyNotifyComponent.IsShow = this.IsShow?.Copy();
    return (IComponent) energyNotifyComponent;
  }

  public override void Clear()
  {
    SharedPBool isShow = this.IsShow;
    if (isShow == null)
      return;
    ((IReference) isShow).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool isShow = this.IsShow;
    GlobalEvent.DispatchEvent("FullEnergyNotify", (object) (isShow != null && isShow.GetValue()));
    return true;
  }

  public override bool OnExit() => true;
}
