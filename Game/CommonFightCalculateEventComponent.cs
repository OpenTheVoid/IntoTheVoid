// Decompiled with JetBrains decompiler
// Type: CommonFightCalculateEventComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class CommonFightCalculateEventComponent : CommonComponentBase
{
  public SharedPBool isSucess = new SharedPBool();

  public override void OnAwake(int uid) => this.isSucess?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonFightCalculateEventComponent calculateEventComponent = ReferencePool.Acquire<CommonFightCalculateEventComponent>();
    calculateEventComponent.isSucess = this.isSucess?.Copy();
    return (IComponent) calculateEventComponent;
  }

  public override void Clear()
  {
    SharedPBool isSucess = this.isSucess;
    if (isSucess == null)
      return;
    ((IReference) isSucess).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool isSucess = this.isSucess;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("FightEndAndCalculate", (isSucess != null ? (isSucess.Value ? 1 : 0) : 1) != 0);
    return true;
  }

  public override bool OnExit() => true;
}
