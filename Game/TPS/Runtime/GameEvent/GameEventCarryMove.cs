// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventCarryMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventCarryMove : IGameEvent
{
  private static readonly int RotBuffId = 13140305;
  private BeUnit _followTarget;
  private CarryMover _carryMove;
  private List<BeUnit> _addCarryMoveUnitGroup;
  private bool _canRot;
  private bool _addOrRemove;

  public override string GameEventTag => nameof (GameEventCarryMove);

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this._followTarget = baseUnit as BeUnit;
    if ((UnityEngine.Object) this._followTarget?.beObject == (UnityEngine.Object) null)
      return;
    this.StartCarryMove();
    Opsive.Shared.Events.EventHandler.RegisterEvent<List<BeUnit>, bool, bool>((object) this._followTarget, this.GameEventTag, new Action<List<BeUnit>, bool, bool>(this.InitData));
  }

  public override void UnInit()
  {
    if (this._followTarget != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<List<BeUnit>, bool, bool>((object) this._followTarget, this.GameEventTag, new Action<List<BeUnit>, bool, bool>(this.InitData));
    this._followTarget = (BeUnit) null;
    this._carryMove?.End();
    this._carryMove = (CarryMover) null;
  }

  private void InitData(List<BeUnit> unitGroup, bool canRotate, bool addOrRemove)
  {
    this._addCarryMoveUnitGroup = unitGroup;
    this._canRot = canRotate;
    this._addOrRemove = addOrRemove;
    if (this._addOrRemove)
      this.AddUnitList();
    else
      this.RemoveUnitList();
  }

  private void StartCarryMove()
  {
    this._carryMove = new CarryMover(this._followTarget);
    this._carryMove.Start();
  }

  private void AddUnitList()
  {
    foreach (BeUnit beUnit in this._addCarryMoveUnitGroup)
    {
      BeUnit target = beUnit;
      if (target is CharacterUnit)
        target = (BeUnit) Singleton<TeamManager>.instance.TeamUnit;
      if (this._canRot)
      {
        if (this._carryMove.MoveAndRotGroup == null)
          this._carryMove.MoveAndRotGroup = new List<BeUnit>(1);
        if (this._carryMove.MoveGroup != null && this._carryMove.MoveGroup.Contains(target))
        {
          this._carryMove.MoveGroup.Remove(target);
          Debug.Log((object) $"{target.beObject.gameObject.name}结束位置跟随{this._followTarget.beObject.gameObject.name}移动");
        }
        if (!this._carryMove.MoveAndRotGroup.Contains(target))
        {
          this._carryMove.MoveAndRotGroup.Add(target);
          Debug.Log((object) $"{target.beObject.gameObject.name}开始位置和旋转跟随{this._followTarget.beObject.gameObject.name}移动");
          if (target is TeamUnit)
            Singleton<BuffManager>.instance.AddBuff((IBuffTarget) target, GameEventCarryMove.RotBuffId);
        }
      }
      else
      {
        if (this._carryMove.MoveGroup == null)
          this._carryMove.MoveGroup = new List<BeUnit>(1);
        if (this._carryMove.MoveAndRotGroup != null && this._carryMove.MoveAndRotGroup.Contains(target))
        {
          this._carryMove.MoveAndRotGroup.Remove(target);
          Debug.Log((object) $"{target.beObject.gameObject.name}结束位置和旋转跟随{this._followTarget.beObject.gameObject.name}移动");
          if (target is TeamUnit)
            Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) target, GameEventCarryMove.RotBuffId);
        }
        if (!this._carryMove.MoveGroup.Contains(target))
        {
          this._carryMove.MoveGroup.Add(target);
          Debug.Log((object) $"{target.beObject.gameObject.name}开始位置跟随{this._followTarget.beObject.gameObject.name}移动");
        }
      }
    }
  }

  private void RemoveUnitList()
  {
    foreach (BeUnit beUnit in this._addCarryMoveUnitGroup)
    {
      BeUnit target = beUnit;
      if (target is CharacterUnit)
        target = (BeUnit) Singleton<TeamManager>.instance.TeamUnit;
      if (this._carryMove.MoveAndRotGroup == null || this._carryMove.MoveAndRotGroup.Count == 0)
      {
        if (this._carryMove.MoveGroup != null)
        {
          if (this._carryMove.MoveGroup.Count == 0)
            break;
        }
        else
          break;
      }
      if (this._carryMove.MoveAndRotGroup != null && this._carryMove.MoveAndRotGroup.Contains(target))
      {
        this._carryMove.MoveAndRotGroup.Remove(target);
        Debug.Log((object) $"{target.beObject.gameObject.name}结束位置和旋转跟随{this._followTarget.beObject.gameObject.name}移动");
        if (target is TeamUnit)
          Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) target, GameEventCarryMove.RotBuffId);
      }
      if (this._carryMove.MoveGroup != null && this._carryMove.MoveGroup.Contains(target))
      {
        this._carryMove.MoveGroup.Remove(target);
        Debug.Log((object) $"{target.beObject.gameObject.name}结束位置跟随{this._followTarget.beObject.gameObject.name}移动");
      }
    }
    if (this._carryMove.MoveAndRotGroup != null && this._carryMove.MoveAndRotGroup.Count != 0 || this._carryMove.MoveGroup != null && this._carryMove.MoveGroup.Count != 0)
      return;
    GameEventManager.RemoveGameEvent<GameEventCarryMove>((BaseUnit) this._followTarget);
  }
}
