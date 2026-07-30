// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.MultiplayerDamageReporter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using Protos;
using System;
using TPS.RunTime;
using TPSData;
using UniRx.Async;



#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class MultiplayerDamageReporter
{
  public static void RegisterPlayer(int networkedId)
  {
  }

  public static void Open()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(MultiplayerDamageReporter.OnDamageInfo));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", new Action<BeAttachPointUnit, float>(MultiplayerDamageReporter.OnBeAttachPointHpChange));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(MultiplayerDamageReporter.OnDamageInfo));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", new Action<BeAttachPointUnit, float>(MultiplayerDamageReporter.OnBeAttachPointHpChange));
  }

  public static void Close()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DamageProcessInfo>("OnHitAfter", new Action<DamageProcessInfo>(MultiplayerDamageReporter.OnDamageInfo));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit, float>("OnBeAttachPointHpChange", new Action<BeAttachPointUnit, float>(MultiplayerDamageReporter.OnBeAttachPointHpChange));
  }

  public static async UniTaskVoid ReportDmg()
  {
  }

  public static void OnAttrValueChange(CharacterUnit characterUnit, AttributeType attributeType)
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) characterUnit) == 0 || attributeType != AttributeType.CurEnergy && attributeType != AttributeType.MaxHp)
      return;
    Timing.CallDelayed(0.1f, (Action) (() => characterUnit.TrySendReportAttr(attributeType)));
  }

  private static void OnBeAttachPointHpChange(BeAttachPointUnit beAttachPointUnit, float changedHp)
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(beAttachPointUnit._beUnit);
    if (networkedId == 0)
      return;
    RoomManagerDemo.SendActionSubMsg<CS_BeAttachPointDamage>(new CS_BeAttachPointDamage()
    {
      NetworkedId = networkedId,
      PointId = beAttachPointUnit.ExcelID,
      ChangeHp = (int) changedHp
    });
  }

  public static void EnemyFalterEvent(BeUnit beUnit, int type)
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(beUnit);
    if (networkedId == 0)
      return;
    RoomManagerDemo.SendActionSubMsg<CS_FalterEvent>(new CS_FalterEvent()
    {
      NetworkedId = networkedId,
      EventType = type
    });
  }

  private static void OnDamageInfo(DamageProcessInfo info)
  {
    if (info.Receiver == null)
      return;
    int networkedId = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(info.Receiver);
    if (networkedId == 0)
      return;
    int attackerNetworkedId = MultiplayerDamageReporter.GetDamageAttackerNetworkedId(info);
    if (info.attackerSnapShot == null)
    {
      if (!info.HasFlag(DamageFlag.NoSource) || !RoomManagerDemo.IsAiOnThisMachine(networkedId))
        return;
      RoomManagerDemo.DelaySendDamage(networkedId, (int) info.damage, attackerNetworkedId);
    }
    else if (info.Attacker.IsLocalPlayer() || info.Receiver.IsLocalPlayer())
    {
      RoomManagerDemo.DelaySendDamage(networkedId, (int) info.hpDamage, attackerNetworkedId);
    }
    else
    {
      if (info.Receiver is InteractiveUnit && RoomManagerDemo.IsAiOnThisMachine(info.Attacker) && (info.lossType & LossType.LossTheShield) == LossType.Null)
        RoomManagerDemo.DelaySendDamage(networkedId, (int) info.damage, attackerNetworkedId);
      if (info.Attacker is EnemyUnit && info.Receiver is EnemyUnit)
        RoomManagerDemo.DelaySendDamage(networkedId, (int) info.damage, attackerNetworkedId);
      BeUnit attacker = info.Attacker;
      if ((attacker != null ? (attacker.OriginalCreator.IsLocalPlayer() ? 1 : 0) : 0) == 0)
        return;
      RoomManagerDemo.DelaySendDamage(networkedId, (int) info.hpDamage, attackerNetworkedId);
    }
  }

  private static int GetDamageAttackerNetworkedId(DamageProcessInfo info)
  {
    if (info?.Attacker != null)
    {
      int networkedId = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(info.Attacker);
      if (networkedId != 0)
        return networkedId;
    }
    if (info?.Attacker?.OriginalCreator != null)
    {
      int networkedId = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedId(info.Attacker.OriginalCreator);
      if (networkedId != 0)
        return networkedId;
    }
    return 0;
  }

  public struct DmgInfo
  {
    public int attackerNetworkedId;
    public int damage;
    public int targetNetworkedId;
  }
}
