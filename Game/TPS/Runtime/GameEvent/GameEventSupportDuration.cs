// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventSupportDuration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Protos;
using System;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventSupportDuration : IGameEvent
{
  private AlliedUnit _alliedUnit;
  private CoroutineHandle _handle;
  private float _endTime;
  private float _duration;
  private bool _isCooldownTriggered;

  public override string GameEventTag => nameof (GameEventSupportDuration);

  public override void Init(BaseUnit baseUnit)
  {
    this._alliedUnit = (AlliedUnit) baseUnit;
    base.Init(baseUnit);
    this._isCooldownTriggered = false;
    if (this._alliedUnit.AlliedLevelSht == null)
      return;
    this._duration = this._alliedUnit.AlliedLevelSht.BattleSupDuration / 1000f;
    this._duration *= 1f + Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(this._alliedUnit.AlliedType, AttributeType.BattleSupDuration);
    if ((double) this._duration > 0.0)
    {
      this._endTime = Singleton<FightDataManager>.GetInstance().BattleTime + this._duration;
      this._handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.Update));
    }
    this.StartCoolDown();
  }

  public override void UnInit()
  {
    Timing.KillCoroutines(this._handle);
    this._alliedUnit = (AlliedUnit) null;
  }

  private void Update()
  {
    if (this._alliedUnit == null || this._alliedUnit.IsDead)
    {
      Timing.KillCoroutines(this._handle);
    }
    else
    {
      if ((double) Singleton<FightDataManager>.GetInstance().BattleTime < (double) this._endTime)
        return;
      if (this._alliedUnit.AlliedType == CampType.Tower)
      {
        Singleton<WheelManager>.instance.Remove(this._alliedUnit);
      }
      else
      {
        if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
        {
          ItemData itemData;
          bool towerSeqId = Singleton<AlliedManager>.instance.GetTowerSeqID(this._alliedUnit.UID, out itemData);
          Vector3 beObjectPos = this._alliedUnit.beObject.GetBeObjectPos();
          RoomManagerDemo.SendActionSubMsg<CS_CreateTower>(new CS_CreateTower()
          {
            Remove = true,
            CreatorNetId = Singleton<RoomManagerDemo>.instance.myNetworkedId,
            Pos = new v3()
            {
              X = beObjectPos.x,
              Y = beObjectPos.y,
              Z = beObjectPos.z
            },
            SeqId = towerSeqId ? (itemData != null ? itemData.SeqID : 0) : 0
          });
        }
        this._alliedUnit.SetDead();
      }
      Timing.KillCoroutines(this._handle);
    }
  }

  private void StartCoolDown()
  {
    if (this._isCooldownTriggered)
      return;
    this._isCooldownTriggered = true;
    if (this._alliedUnit == null || this._alliedUnit.AlliedLevelSht == null)
      return;
    float duration = (float) ((double) this._alliedUnit.AlliedLevelSht.BattleSupCoolDown * (1.0 + (double) Singleton<LevelManager>.instance.GetAlliedUnitTechTreeAttribute(this._alliedUnit.AlliedType, AttributeType.BattleSupCoolDown)) / 1000.0);
    if ((double) duration <= 0.0)
      return;
    Singleton<TeamManager>.GetInstance().SetSupportItemCooldown(this._alliedUnit.AlliedLevelID, duration);
  }
}
