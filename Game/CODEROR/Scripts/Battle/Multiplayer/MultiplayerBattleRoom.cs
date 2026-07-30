// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.MultiplayerBattleRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer.Input;
using Pathfinding;
using Protos;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class MultiplayerBattleRoom : MultiplayerRoom
{
  private int heartBeatCounter;
  private Dictionary<int, Vector3> preSendMonsterPos = new Dictionary<int, Vector3>();
  private Queue<int> monsterPosSendQueue = new Queue<int>();
  private Dictionary<int, CS_MonsterMove> monsterPosSendDic = new Dictionary<int, CS_MonsterMove>();
  private int monsterPosCount;

  private void SendHeartBeat()
  {
    RoomManagerDemo.SendActionSubMsg<SubPlayerActionFuck>(new SubPlayerActionFuck()
    {
      B = "",
      K = 2
    });
  }

  private void WillSendAllMonsterPos()
  {
    Singleton<RoomManagerDemo>.instance._networkedUnitManager.IterateEnemyUnits((Action<NetworkedEntity, EnemyUnit>) ((n, e) =>
    {
      if (!RoomManagerDemo.IsAiOnThisMachine(n.NetworkedId))
        return;
      Vector3 valueOrDefault = CollectionExtensions.GetValueOrDefault<int, Vector3>((IReadOnlyDictionary<int, Vector3>) this.preSendMonsterPos, n.NetworkedId);
      Vector3 position = e.beObject.transform.position;
      Vector3 b = position;
      if ((double) Vector3.Distance(valueOrDefault, b) < 0.10000000149011612)
        return;
      this.preSendMonsterPos[n.NetworkedId] = position;
      if (!this.monsterPosSendDic.ContainsKey(n.NetworkedId))
        this.monsterPosSendQueue.Enqueue(n.NetworkedId);
      RichAI component = e?.beObject?.transform?.GetComponent<RichAI>();
      float maxSpeed = component.maxSpeed;
      Vector3 destination = component.destination;
      this.monsterPosSendDic[n.NetworkedId] = new CS_MonsterMove()
      {
        NetworkedId = n.NetworkedId,
        X = position.x,
        Y = position.y,
        Z = position.z,
        RichAiSpeed = maxSpeed,
        RichAiDestX = destination.x,
        RichAiDestY = destination.y,
        RichAiDestZ = destination.z
      };
      Transform transform = e?.beObject?.transform;
      if (!((UnityEngine.Object) transform != (UnityEngine.Object) null))
        return;
      this.monsterPosSendDic[n.NetworkedId].Rx = transform.rotation.eulerAngles.x;
      this.monsterPosSendDic[n.NetworkedId].Ry = transform.rotation.eulerAngles.y;
      this.monsterPosSendDic[n.NetworkedId].Rz = transform.rotation.eulerAngles.z;
    }));
    for (int index = 0; index < 10 && this.monsterPosSendQueue.Count != 0; ++index)
    {
      int key = this.monsterPosSendQueue.Dequeue();
      CS_MonsterMove msg;
      if (this.monsterPosSendDic.TryGetValue(key, out msg))
      {
        this.monsterPosSendDic.Remove(key);
        RoomManagerDemo.SendActionSubMsg<CS_MonsterMove>(msg);
      }
    }
  }

  private void SendAllMonsterPos()
  {
    for (int index = 0; index < 10 && this.monsterPosSendQueue.Count != 0; ++index)
    {
      int key = this.monsterPosSendQueue.Dequeue();
      CS_MonsterMove msg;
      if (this.monsterPosSendDic.TryGetValue(key, out msg))
      {
        this.monsterPosSendDic.Remove(key);
        RoomManagerDemo.SendActionSubMsg<CS_MonsterMove>(msg);
      }
    }
  }

  private void TickMonsterPosSend()
  {
    ++this.monsterPosCount;
    if (this.monsterPosCount > 25)
    {
      this.monsterPosCount = 0;
      this.WillSendAllMonsterPos();
    }
    this.SendAllMonsterPos();
  }

  private void TickHeartBeatSend()
  {
    ++this.heartBeatCounter;
    if (this.heartBeatCounter <= 100)
      return;
    this.heartBeatCounter = 0;
    this.SendHeartBeat();
  }

  public override void FixedUpdate()
  {
    this.TickHeartBeatSend();
    this.TickMonsterPosSend();
    foreach (KeyValuePair<int, NetworkedEntity> networkedUnit in this.networkedUnitManager.NetworkedUnits)
    {
      networkedUnit.Deconstruct(out int num, out NetworkedEntity networkedEntity);
      networkedEntity.OnUpdate();
    }
    VirtualInputManager.SendBattleInput();
  }
}
