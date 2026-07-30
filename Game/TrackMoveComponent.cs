// Decompiled with JetBrains decompiler
// Type: TrackMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class TrackMoveComponent : InteractionComponentBase
{
  [SerializeField]
  private TrackMoveComponent.TrackMoveData data;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    if (string.IsNullOrEmpty(this.data.cinemachinePathName) && LinqExtensions.IsNullOrEmpty<TrackMoveComponent.PointData>((IList<TrackMoveComponent.PointData>) this.data.endPointData))
      LogManager.LogError("@策划 TrackMoveComponent：终点数量为0");
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventTrackMove>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    GameEventManager.AddGameEvent<GameEventTrackMove>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<TrackMoveComponent.TrackMoveData>((object) beUnit, "GameEventTrackMove", this.data);
  }

  [Serializable]
  public enum TrackMoveType
  {
    Null,
    Restart,
    Yoyo,
    Incremental,
  }

  [Serializable]
  public struct PointData
  {
    public string path;
    public TrackMoveComponent.PointData.PointEvent pointEvent;

    [Serializable]
    public enum PointEvent
    {
      Null,
      EntityUniversalEvent3,
      EntityUniversalEvent4,
      TrackMovePause,
      TrackMoveContinue,
    }
  }

  [Serializable]
  public struct TrackMoveData
  {
    public bool autoStart;
    public string startPath;
    public List<TrackMoveComponent.PointData> endPointData;
    public bool reverse;
    public TrackMoveComponent.TrackMoveType moveType;
    public Ease ease;
    public bool autoRotate;
    public string cinemachinePathName;
  }
}
