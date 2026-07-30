// Decompiled with JetBrains decompiler
// Type: GuildRepairExpediteComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class GuildRepairExpediteComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<GuildRepairExpediteComponent>();
  }

  public override bool OnEnter()
  {
    InteractiveUnit linkInteractiveUnit = this.m_Entity.linkInteractiveUnit;
    if (linkInteractiveUnit == null)
      return false;
    int linkGuildRoom = linkInteractiveUnit.InteractionLevelSht.LinkGuildRoom;
    int num1 = 2;
    GuildRoomSht guildRepairSht = Singleton<ExcelDataLoader>.instance.Get<GuildRoomSht>(linkGuildRoom);
    int guildRepairLevel = Singleton<GuildSceneManager>.instance.GetGuildRepairLevel(linkGuildRoom, guildRepairSht);
    int num2 = guildRepairSht.RSpeedUpDiamondNum;
    switch (guildRepairLevel)
    {
      case 1:
        num2 = guildRepairSht.U2SpeedUpDiamondNum;
        break;
      case 2:
        num2 = guildRepairSht.U3SpeedUpDiamondNum;
        break;
      case 3:
        num2 = guildRepairSht.U4SpeedUpDiamondNum;
        break;
      case 4:
        num2 = guildRepairSht.U5SpeedUpDiamondNum;
        break;
    }
    GlobalEvent.DispatchEvent("GuildChangeRepair", (object) new List<int>()
    {
      linkGuildRoom,
      num1,
      num2
    });
    return true;
  }

  public override bool OnExit() => true;
}
