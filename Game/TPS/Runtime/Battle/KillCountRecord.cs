// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.KillCountRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Google.Protobuf;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Net;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class KillCountRecord : EffectFromBase
{
  public SharedPInt EnemyID;
  private int killCountRecord;

  public override void SafeSetReferenceID(int uid) => this.EnemyID?.SafeSetReferenceID(uid);

  public override EffectFromBase Copy()
  {
    KillCountRecord killCountRecord = ReferencePool.Acquire<KillCountRecord>();
    killCountRecord.EnemyID = this.EnemyID?.Copy();
    return (EffectFromBase) killCountRecord;
  }

  public override void Clear()
  {
    SharedPInt enemyId = this.EnemyID;
    if (enemyId == null)
      return;
    ((IReference) enemyId).Release();
  }

  public override void Init(CharacterUnit characterUnit)
  {
    base.Init(characterUnit);
    if (this.EnemyID == null)
      return;
    GlobalEvent.AddEvent((Enum) NetRspType.GetEnemyKillInfoResponse, new EventHandle(this.GetEnemyKillInfoEvent));
    this.SendGetEnemyKillInfoRequest(new int[1]
    {
      this.EnemyID.GetValue()
    });
  }

  public override void UnInit()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.GetEnemyKillInfoResponse, new EventHandle(this.GetEnemyKillInfoEvent));
  }

  public override bool Invoke(out float value)
  {
    value = 0.0f;
    if (this.EnemyID == null)
      return false;
    int num;
    FightDataManager.emyNumDict.TryGetValue(this.EnemyID.GetValue(), out num);
    value = (float) Mathf.Min(num + this.killCountRecord, 999999999);
    if ((double) Mathf.Abs(this.oldValue - value) < 1.0)
      return false;
    this.oldValue = value;
    return true;
  }

  private void GetEnemyKillInfoEvent(params object[] param)
  {
    if (this.EnemyID == null || !(param[0] is GetEnemyKillInfoResponse killInfoResponse))
      return;
    int num = this.EnemyID.GetValue();
    killInfoResponse.EnemyKillInfo.TryGetValue(num, out this.killCountRecord);
  }

  private void SendGetEnemyKillInfoRequest(int[] enemyIDs)
  {
    GetEnemyKillInfoRequest enemyKillInfoRequest = new GetEnemyKillInfoRequest();
    enemyKillInfoRequest.EnemyIDs.Add((IEnumerable<int>) enemyIDs);
    NetworkManager.SendProtoMessage((IMessage) enemyKillInfoRequest);
  }
}
