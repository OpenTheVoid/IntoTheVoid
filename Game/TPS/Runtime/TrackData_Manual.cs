// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrackData_Manual
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime;

public class TrackData_Manual
{
  private int _targetLevelID;
  private BeUnit _targetUnit;

  public void Init()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<InteractiveUnit>("OnCreateMainInteractive", new Action<InteractiveUnit>(this.OnInteractiveCreated));
  }

  public void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<InteractiveUnit>("OnCreateMainInteractive", new Action<InteractiveUnit>(this.OnInteractiveCreated));
    this.Clear();
  }

  public void Clear()
  {
    this._targetLevelID = 0;
    this._targetUnit = (BeUnit) null;
    Singleton<TrackSystem>.instance.StopTracking(TrackType.Temporary);
  }

  public void SetTarget(BeUnit unit)
  {
    if (unit == null)
    {
      this.ClearTarget();
    }
    else
    {
      this._targetUnit = unit;
      this._targetLevelID = 0;
      this.StartPresentation(unit);
    }
  }

  public void SetTarget(InteractiveUnit unit)
  {
    if (unit == null)
    {
      this.ClearTarget();
    }
    else
    {
      this._targetUnit = (BeUnit) unit;
      this._targetLevelID = unit.LevelID;
      this.StartPresentation((BeUnit) unit);
    }
  }

  public void SetTarget(int levelID)
  {
    if (levelID <= 0)
    {
      this.ClearTarget();
    }
    else
    {
      this._targetLevelID = levelID;
      this._targetUnit = (BeUnit) Singleton<InteractiveManager>.instance.GetUnitByLevelID(levelID);
      if (this._targetUnit == null || !((UnityEngine.Object) this._targetUnit.beObject != (UnityEngine.Object) null))
        return;
      this.StartPresentation(this._targetUnit);
    }
  }

  public void ClearTarget()
  {
    this._targetLevelID = 0;
    this._targetUnit = (BeUnit) null;
    Singleton<TrackSystem>.instance.StopTracking(TrackType.Temporary);
  }

  public bool IsTracking(int levelID) => this._targetLevelID == levelID && this._targetLevelID > 0;

  public int GetTargetLevelID() => this._targetLevelID;

  private void OnInteractiveCreated(InteractiveUnit unit)
  {
    if (this._targetLevelID <= 0 || unit.LevelID != this._targetLevelID)
      return;
    this._targetUnit = (BeUnit) unit;
    this.StartPresentation((BeUnit) unit);
  }

  private void StartPresentation(BeUnit unit)
  {
    Singleton<TrackSystem>.instance.StartTracking(TrackTargetInfo.CreateManualTrack(unit));
  }
}
