// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.MultiplayerTownRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class MultiplayerTownRoom : MultiplayerRoom
{
  private int townUpdateFrame;
  private static Vector3 lastSendTownPos = new Vector3(9999f, 0.0f, 9999f);

  public MultiplayerTownRoom()
  {
    MultiplayerTownRoom.lastSendTownPos = new Vector3(9999f, 0.0f, 9999f);
  }

  private void FixedUpdateTown()
  {
    if (!Singleton<RoomManagerDemo>.instance.IsInTown)
      return;
    ++this.townUpdateFrame;
    if (this.townUpdateFrame < 5)
      return;
    this.townUpdateFrame = 0;
    this.networkedUnitManager.IteratePlayerUnits((Action<NetworkedEntity, PlayerUnit>) ((n, p) =>
    {
      if (Singleton<RoomManagerDemo>.instance.IsNetIdMine(p.NetworkedId))
        return;
      p.townPathMoveScheduler?.FixedUpdate();
    }));
    MultiplayerTownRoom.SendTownPos();
  }

  private static void SendTownPos()
  {
    if (!Singleton<RoomManagerDemo>.instance.IsInTown || (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj == (UnityEngine.Object) null || (double) Vector3.Distance(Singleton<CharacterManager>.instance.CharacterObj.transform.position, MultiplayerTownRoom.lastSendTownPos) < 0.10000000149011612)
      return;
    MultiplayerTownRoom.lastSendTownPos = Singleton<CharacterManager>.instance.CharacterObj.transform.position;
    RoomManagerDemo.SendSceneMoveReq(MultiplayerTownRoom.lastSendTownPos);
  }

  public override void FixedUpdate() => this.FixedUpdateTown();
}
