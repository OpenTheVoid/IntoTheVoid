// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventGhostState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventGhostState : IGameEvent
{
  private BeUnit _beUnit;
  private CoroutineHandle _timerHandle;
  private Dictionary<TPSData.PointType, Vector3> _pointPos;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventGhostState);

  public override void Init(BaseUnit baseUnit)
  {
    if (baseUnit == null)
      return;
    this._beUnit = baseUnit as BeUnit;
    base.Init(baseUnit);
    this._pointPos = new Dictionary<TPSData.PointType, Vector3>();
    int period = 5;
    this.RecordPos();
    this._timerHandle = Timing.CallPeriodically((float) int.MaxValue, (float) period, new Action(this.RecordPos));
  }

  private void RecordPos()
  {
    if (this._beUnit == null || this._beUnit.isDestroyed)
      return;
    for (int index = 0; index < 89; ++index)
    {
      TPSData.PointType pointType = (TPSData.PointType) index;
      if (this._pointPos.ContainsKey(pointType))
        this._pointPos[pointType] = this._beUnit.beObject.GetPointPosIgnoreCache(pointType);
      else
        this._pointPos.Add(pointType, this._beUnit.beObject.GetPointPosIgnoreCache(pointType));
    }
  }

  public Vector3 GetGhostPos(TPSData.PointType type)
  {
    Vector3 ghostPos;
    if (this._pointPos.TryGetValue(type, out ghostPos))
      return ghostPos;
    LogManager.LogError("Ghost 状态下未保存坐标!");
    return Vector3.zero;
  }

  public override void UnInit()
  {
    Timing.KillCoroutines(this._timerHandle);
    this._pointPos.Clear();
  }
}
