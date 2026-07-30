// Decompiled with JetBrains decompiler
// Type: PortalToBossRoomComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class PortalToBossRoomComponent : EntityComponentBase
{
  public SharedPString areaName;

  public override void OnAwake(int uid) => this.areaName?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PortalToBossRoomComponent bossRoomComponent = ReferencePool.Acquire<PortalToBossRoomComponent>();
    bossRoomComponent.areaName = this.areaName?.Copy();
    return (IComponent) bossRoomComponent;
  }

  public override void Clear()
  {
    SharedPString areaName = this.areaName;
    if (areaName == null)
      return;
    ((IReference) areaName).Release();
  }

  public override bool OnEnter() => base.OnEnter();
}
