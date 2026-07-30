// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventUnitTrackMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventUnitTrackMove : IGameEvent
{
  private BeUnit _mainTarget;
  private UnitTrackMover _unitTrackMover;
  private GameEventUnitTrackMove.TrackMoveData _data;

  public override string GameEventTag => nameof (GameEventUnitTrackMove);

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this._mainTarget = baseUnit as BeUnit;
    if ((UnityEngine.Object) this._mainTarget?.beObject == (UnityEngine.Object) null)
      return;
    this.StartUnitTrackMove();
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameEventUnitTrackMove.TrackMoveData>((object) this._mainTarget, this.GameEventTag, new Action<GameEventUnitTrackMove.TrackMoveData>(this.InitData));
  }

  public override void UnInit()
  {
  }

  private void InitData(GameEventUnitTrackMove.TrackMoveData data)
  {
    this._data = data;
    switch (this._data.ActionMode)
    {
      case 0:
        this._unitTrackMover.ConstantSpeed = this._data.MoveSpeed;
        this._unitTrackMover.UseDynamicSpeed = this._data.DynamicSpeed;
        this._unitTrackMover.RotSpeed1 = this._data.RotSpeed1;
        this._unitTrackMover.RotSpeed2 = this._data.RotSpeed2;
        this._unitTrackMover.MaxCriticalRot = this._data.MaxCriticalRot;
        this._unitTrackMover.SetPause(false);
        this.AddPointGroups(this._data.PointGroups);
        break;
      case 1:
        this._unitTrackMover.SetPause(true);
        break;
      case 2:
        this._unitTrackMover.SetPause(false);
        break;
    }
  }

  private void StartUnitTrackMove()
  {
    this._unitTrackMover = new UnitTrackMover(this._mainTarget);
    this._unitTrackMover.PathGroups = new Dictionary<int, List<Vector3>>();
    this._unitTrackMover._animMonitor = this._mainTarget.beObject.gameObject.GetComponent<EnemyAnimatorMonitor>();
    this._unitTrackMover.StartPath();
  }

  private void AddPointGroups(List<Vector3> pointGroup)
  {
    int num = 0;
    if (this._unitTrackMover.PathGroups != null)
      num = this._unitTrackMover.PathGroups.Count;
    this._unitTrackMover.PathGroups.Add(num, pointGroup);
    if (num != this._unitTrackMover.CurPathIndex)
      return;
    this._unitTrackMover.SetNextTarget(num);
  }

  public struct TrackMoveData
  {
    public List<Vector3> PointGroups;
    public float MoveSpeed;
    public bool DynamicSpeed;
    public float RotSpeed1;
    public float RotSpeed2;
    public float MaxCriticalRot;
    public int ActionMode;
  }
}
