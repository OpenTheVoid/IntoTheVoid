// Decompiled with JetBrains decompiler
// Type: CommonGameEventTrackMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class CommonGameEventTrackMoveComponent : CommonComponentBase
{
  public CommonGameEventTrackMoveComponent.ActionType actionType;
  public SharedPBeUnit TargetBeUnit;
  public SharedPBool UseDynamicSpeed;
  public SharedPFloat MoveSpeed;
  public SharedPFloat RotSpeed1;
  public SharedPFloat RotSpeed2;
  public SharedPFloat MaxCriticalRot;
  public SharedPInt PointGroupIndex;
  private BeUnit _target;
  private GameEventUnitTrackMove.TrackMoveData _data;

  public override void EditorInit()
  {
    this.actionType = CommonGameEventTrackMoveComponent.ActionType.开始移动;
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.UseDynamicSpeed = SharedPBool.Acquire();
    this.MoveSpeed = SharedPFloat.Acquire();
    this.RotSpeed1 = SharedPFloat.Acquire();
    this.RotSpeed2 = SharedPFloat.Acquire();
    this.MaxCriticalRot = SharedPFloat.Acquire();
    this.PointGroupIndex = SharedPInt.Acquire();
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.UseDynamicSpeed?.SafeSetReferenceID(uid);
    this.MoveSpeed?.SafeSetReferenceID(uid);
    this.RotSpeed1?.SafeSetReferenceID(uid);
    this.RotSpeed2?.SafeSetReferenceID(uid);
    this.MaxCriticalRot?.SafeSetReferenceID(uid);
    this.PointGroupIndex?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGameEventTrackMoveComponent trackMoveComponent = ReferencePool.Acquire<CommonGameEventTrackMoveComponent>();
    trackMoveComponent.actionType = this.actionType;
    trackMoveComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    trackMoveComponent.UseDynamicSpeed = this.UseDynamicSpeed?.Copy();
    trackMoveComponent.MoveSpeed = this.MoveSpeed?.Copy();
    trackMoveComponent.RotSpeed1 = this.RotSpeed1?.Copy();
    trackMoveComponent.RotSpeed2 = this.RotSpeed2?.Copy();
    trackMoveComponent.MaxCriticalRot = this.MaxCriticalRot?.Copy();
    trackMoveComponent.PointGroupIndex = this.PointGroupIndex?.Copy();
    return (IComponent) trackMoveComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPBool useDynamicSpeed = this.UseDynamicSpeed;
    if (useDynamicSpeed != null)
      ((IReference) useDynamicSpeed).Release();
    SharedPFloat moveSpeed = this.MoveSpeed;
    if (moveSpeed != null)
      ((IReference) moveSpeed).Release();
    SharedPFloat rotSpeed1 = this.RotSpeed1;
    if (rotSpeed1 != null)
      ((IReference) rotSpeed1).Release();
    SharedPFloat rotSpeed2 = this.RotSpeed2;
    if (rotSpeed2 != null)
      ((IReference) rotSpeed2).Release();
    SharedPFloat maxCriticalRot = this.MaxCriticalRot;
    if (maxCriticalRot != null)
      ((IReference) maxCriticalRot).Release();
    SharedPInt pointGroupIndex = this.PointGroupIndex;
    if (pointGroupIndex == null)
      return;
    ((IReference) pointGroupIndex).Release();
  }

  public override bool OnEnter()
  {
    this._target = this.TargetBeUnit?.Value;
    this._target = this.TargetBeUnit?.Value;
    if (this._target == null)
    {
      LogManager.LogError($"{this.OwnerExcelID} 通用注册轨道移动事件组件，目标不合法！");
      return false;
    }
    if (this._target.IsDead)
      return false;
    if (this._target.Invalid())
    {
      LogManager.LogError($"{this.OwnerExcelID} 通用注册轨道移动事件组件，目标不合法！");
      return false;
    }
    this._data = new GameEventUnitTrackMove.TrackMoveData();
    if (this.actionType == CommonGameEventTrackMoveComponent.ActionType.开始移动)
    {
      if (this.PointGroupIndex == null)
      {
        Debug.LogError((object) "通用注册轨道移动事件组件，输入的点组数据索引为空！");
        return false;
      }
      Dictionary<int, List<Vector3>> pointGroups = this._target.beObject.GetComponent<BeUnitTrackMoveData>().PointGroups;
      if (this.PointGroupIndex.Value > pointGroups.Count - 1 || this.PointGroupIndex.Value < 0)
      {
        Debug.LogError((object) "通用注册轨道移动事件组件，输入的点组数据索引非法！");
        return false;
      }
      this._data.DynamicSpeed = this.UseDynamicSpeed.Value;
      this._data.MoveSpeed = this.MoveSpeed.Value;
      this._data.RotSpeed1 = this.RotSpeed1.Value;
      this._data.RotSpeed2 = this.RotSpeed2.Value;
      this._data.MaxCriticalRot = this.MaxCriticalRot.Value;
      this._data.PointGroups = pointGroups[this.PointGroupIndex.Value];
      this._data.ActionMode = 0;
      GameEventManager.AddGameEvent<GameEventUnitTrackMove>((BaseUnit) this._target);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameEventUnitTrackMove.TrackMoveData>((object) this._target, "GameEventUnitTrackMove", this._data);
    }
    if (this.actionType == CommonGameEventTrackMoveComponent.ActionType.暂停)
    {
      this._data.ActionMode = 1;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameEventUnitTrackMove.TrackMoveData>((object) this._target, "GameEventUnitTrackMove", this._data);
    }
    if (this.actionType == CommonGameEventTrackMoveComponent.ActionType.重启)
    {
      this._data.ActionMode = 2;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameEventUnitTrackMove.TrackMoveData>((object) this._target, "GameEventUnitTrackMove", this._data);
    }
    return true;
  }

  public enum ActionType : byte
  {
    开始移动,
    暂停,
    重启,
    销毁,
  }
}
