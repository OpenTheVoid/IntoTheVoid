// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventTrackMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventTrackMove : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private CoroutineHandle timer;
  private bool useCinemachinePath;
  private float currentSpeed;
  private TrackMoveComponent.TrackMoveData data;
  private PathMover pathMover;
  private float acc;
  private bool isPause;

  public override string GameEventTag => nameof (GameEventTrackMove);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this._linkEntity = this._interactiveUnit.beObject.GetLinkEntity();
    if (this._linkEntity == null)
    {
      LogManager.LogError(this._interactiveUnit.beObject.name + "没有关联实体");
    }
    else
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<TrackMoveComponent.TrackMoveData>((object) this._interactiveUnit, this.GameEventTag, new Action<TrackMoveComponent.TrackMoveData>(this.InitData));
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
      Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this._linkEntity, "GameEventTrackMoveSpeedChange", new Action<float>(this.OnChangeSpeed));
    }
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<TrackMoveComponent.TrackMoveData>((object) this._interactiveUnit, this.GameEventTag, new Action<TrackMoveComponent.TrackMoveData>(this.InitData));
    if (this._linkEntity != null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this._linkEntity, "GameEventTrackMoveSpeedChange", new Action<float>(this.OnChangeSpeed));
      if (!this.data.autoStart)
      {
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent1", ((StartMove)));
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent3", ((PauseMove)));
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent4", ((ResumeMove)));
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "TrackMovePause", ((PauseMove)));
        // ISSUE: method pointer
        Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "TrackMoveContinue", ((ResumeMove)));
      }
    }
    this._linkEntity = (EntityUnit) null;
    this._interactiveUnit = (InteractiveUnit) null;
    this.pathMover?.End();
    this.pathMover = (PathMover) null;
    Timing.KillCoroutines(this.timer);
  }

  private void InitData(TrackMoveComponent.TrackMoveData data)
  {
    this.data = data;
    this.currentSpeed = this._interactiveUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
    this.useCinemachinePath = !string.IsNullOrEmpty(data.cinemachinePathName);
    if (data.autoStart)
    {
      this.StartMove(0, 0, 0, 0, 0);
    }
    else
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent1", ((StartMove)));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent3", ((PauseMove)));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent4", ((ResumeMove)));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "TrackMovePause", ((PauseMove)));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "TrackMoveContinue", ((ResumeMove)));
    }
  }

  private void DispatchPointEvent(int i)
  {
    if (this.data.endPointData == null || i > this.data.endPointData.Count)
      return;
    TrackMoveComponent.PointData pointData = this.data.endPointData[i];
    if (pointData.pointEvent == TrackMoveComponent.PointData.PointEvent.Null)
      return;
    switch (pointData.pointEvent)
    {
      case TrackMoveComponent.PointData.PointEvent.EntityUniversalEvent3:
      case TrackMoveComponent.PointData.PointEvent.TrackMovePause:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) this._linkEntity, "TrackMovePause", 0, 0, 0, 0, 0);
        break;
      default:
        switch (pointData.pointEvent)
        {
          case TrackMoveComponent.PointData.PointEvent.EntityUniversalEvent4:
          case TrackMoveComponent.PointData.PointEvent.TrackMoveContinue:
            Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) this._linkEntity, "TrackMoveContinue", 0, 0, 0, 0, 0);
            return;
          default:
            return;
        }
    }
  }

  private void StartMoveImplUseDotween()
  {
    Transform trans = this._interactiveUnit.beObject.transform;
    if (!this.TryFindPoints(this.data, out Transform[] _))
      return;
    List<int> eventPoints = new List<int>();
    this.data.endPointData.ForEach((Action<TrackMoveComponent.PointData>) (d =>
    {
      if (d.pointEvent == TrackMoveComponent.PointData.PointEvent.Null)
        return;
      eventPoints.Add(this.data.endPointData.IndexOf(d));
    }));
    this.pathMover?.End();
    this.pathMover = new PathMover(trans);
    if (this.data.reverse)
    {
      Transform[] transformArray = points;
      Transform transform = transformArray[transformArray.Length - 1];
      trans.position = transform.position;
      Vector3[] path = GameEventTrackMove.CatmullRomSpline.Path(points);
      this.pathMover.StartPath(((IEnumerable<Vector3>) path).ToList<Vector3>(), this.currentSpeed);
      this.pathMover.SetUpdate((Action) (() =>
      {
        trans.rotation = Quaternion.Lerp(trans.rotation, GameEventTrackMove.CatmullRomSpline.CalculateRotation(trans, path), Time.deltaTime * 1f);
        foreach (int i in eventPoints)
        {
          if ((double) Vector3.Distance(trans.position, points[i + 1].position) < 0.10000000149011612)
          {
            this.DispatchPointEvent(i);
            eventPoints.Remove(i);
            break;
          }
        }
      }));
    }
    else
    {
      Transform transform = points[0];
      trans.position = transform.position;
      Vector3[] path = GameEventTrackMove.CatmullRomSpline.Path(points);
      this.pathMover.StartPath(((IEnumerable<Vector3>) path).ToList<Vector3>(), this.currentSpeed);
      this.pathMover.SetUpdate((Action) (() =>
      {
        trans.rotation = Quaternion.Lerp(trans.rotation, GameEventTrackMove.CatmullRomSpline.CalculateRotation(trans, path), Time.deltaTime * 1f);
        foreach (int i in eventPoints)
        {
          if ((double) Vector3.Distance(trans.position, points[i + 1].position) < 0.10000000149011612)
          {
            this.DispatchPointEvent(i);
            eventPoints.Remove(i);
            break;
          }
        }
      }));
    }
    switch (this.data.moveType)
    {
      case TrackMoveComponent.TrackMoveType.Null:
        this.pathMover.loopmode = 0;
        break;
      case TrackMoveComponent.TrackMoveType.Restart:
        this.pathMover.loopmode = 1;
        break;
      case TrackMoveComponent.TrackMoveType.Yoyo:
        this.pathMover.loopmode = 2;
        break;
      case TrackMoveComponent.TrackMoveType.Incremental:
        this.pathMover.loopmode = 0;
        break;
      default:
        LogManager.LogError($"GameEventTrackMove: 未实现移动类型 {this.data.moveType}");
        break;
    }
    this.pathMover.timeScale = GameGlobalManager.GlobalTimeScale;
  }

  private void StartMoveImplUseCinemachine()
  {
    Transform trans = this._interactiveUnit.beObject.transform;
    Transform transform = trans.parent.Find(this.data.cinemachinePathName);
    if (!(bool) (UnityEngine.Object) transform)
    {
      LogManager.LogError($"{this._interactiveUnit.beObject.name}找不到地址为cinemachinepath: {this.data.cinemachinePathName}");
    }
    else
    {
      CinemachinePath cpath = transform.GetComponent<CinemachinePath>();
      float distAlongPath = 0.0f;
      float tickTime = 0.0166666675f;
      this.timer = Timing.CallPeriodicallyFixedUpdate(tickTime, (Action) (() =>
      {
        distAlongPath += tickTime * GetSpeed();
        float num = distAlongPath;
        if (this.data.moveType == TrackMoveComponent.TrackMoveType.Null)
        {
          distAlongPath = math.clamp(distAlongPath, 0.0f, ((CinemachinePathBase) cpath).PathLength);
          num = distAlongPath;
        }
        else if (this.data.moveType == TrackMoveComponent.TrackMoveType.Restart)
        {
          distAlongPath %= ((CinemachinePathBase) cpath).PathLength;
          num = distAlongPath;
        }
        else if (this.data.moveType == TrackMoveComponent.TrackMoveType.Yoyo)
        {
          distAlongPath %= ((CinemachinePathBase) cpath).PathLength * 2f;
          num = distAlongPath;
          if ((double) num > (double) ((CinemachinePathBase) cpath).PathLength)
            num = ((CinemachinePathBase) cpath).PathLength - (distAlongPath - ((CinemachinePathBase) cpath).PathLength);
        }
        else
          LogManager.LogError($"GameEventTrackMove: cine 未实现移动类型 {this.data.moveType}");
        if (this.data.reverse)
          num = ((CinemachinePathBase) cpath).PathLength - num;
        Vector3 positionAtUnit = ((CinemachinePathBase) cpath).EvaluatePositionAtUnit(((CinemachinePathBase) cpath).StandardizeUnit(num, (CinemachinePathBase.PositionUnits) 1), (CinemachinePathBase.PositionUnits) 1);
        Quaternion orientationAtUnit = ((CinemachinePathBase) cpath).EvaluateOrientationAtUnit(((CinemachinePathBase) cpath).StandardizeUnit(num, (CinemachinePathBase.PositionUnits) 1), (CinemachinePathBase.PositionUnits) 1);
        trans.position = positionAtUnit;
        trans.rotation = orientationAtUnit;
      }), true);
    }

    float GetSpeed() => this.isPause ? 0.0f : this.currentSpeed;
  }

  private void StartMove(int value1, int value2, int value3, int value4, int value5)
  {
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    if (this.useCinemachinePath)
      this.StartMoveImplUseCinemachine();
    else
      this.StartMoveImplUseDotween();
  }

  private void PauseMove(int value1, int value2, int value3, int value4, int value5)
  {
    this.isPause = true;
    if (this.useCinemachinePath)
      return;
    this.pathMover.Pause();
  }

  private void ResumeMove(int value1, int value2, int value3, int value4, int value5)
  {
    this.isPause = false;
    if (this.useCinemachinePath)
      return;
    this.pathMover.Resume();
  }

  private void OnChangeSpeed(float spd)
  {
    this.currentSpeed = spd;
    if (this.pathMover == null)
      return;
    this.pathMover.moveSpeed = spd;
  }

  private bool TryFindPoints(TrackMoveComponent.TrackMoveData data, out Transform[] points)
  {
    points = new Transform[data.endPointData.Count + 1];
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return false;
    Transform transform1 = this._interactiveUnit.beObject.transform.parent.Find(data.startPath);
    if (!(bool) (UnityEngine.Object) transform1)
    {
      LogManager.LogError($"{this._interactiveUnit.beObject.name}找不到地址为{data.startPath}的起点");
      return false;
    }
    points[0] = transform1;
    if (data.endPointData.Count == 0)
    {
      LogManager.LogError(this._interactiveUnit.beObject.name + "终点信息太少");
      return false;
    }
    for (int index = 0; index < data.endPointData.Count; ++index)
    {
      string path = data.endPointData[index].path;
      Transform transform2 = this._interactiveUnit.beObject.transform.parent.Find(path);
      if (!(bool) (UnityEngine.Object) transform2)
      {
        LogManager.LogError($"{this._interactiveUnit.beObject.name}找不到地址为{path}的第{index}个点");
        return false;
      }
      points[index + 1] = transform2;
    }
    return true;
  }

  private void OnGlobalTimeScaleChange()
  {
    if (this.pathMover == null)
      return;
    this.pathMover.timeScale = GameGlobalManager.GlobalTimeScale;
  }

  private static class CatmullRomSpline
  {
    public static Vector3[] Path(Transform[] controlPoints)
    {
      Vector3[] vector3Array1 = new Vector3[(controlPoints.Length - 3) * 10 + 1];
      for (int index = 0; index < controlPoints.Length - 3; ++index)
      {
        Vector3 position1 = controlPoints[index].position;
        Vector3 position2 = controlPoints[index + 1].position;
        Vector3 position3 = controlPoints[index + 2].position;
        Vector3 position4 = controlPoints[index + 3].position;
        for (float t = 0.0f; (double) t <= 1.0; t += 0.1f)
        {
          Vector3 vector3 = GameEventTrackMove.CatmullRomSpline.CatmullRom(position1, position2, position3, position4, t);
          vector3Array1[index * 10 + (int) ((double) t * 10.0)] = vector3;
        }
      }
      Vector3[] vector3Array2 = vector3Array1;
      int index1 = vector3Array2.Length - 1;
      Transform[] transformArray = controlPoints;
      Vector3 position = transformArray[transformArray.Length - 1].position;
      vector3Array2[index1] = position;
      return vector3Array1;
    }

    private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
      float num1 = t * t;
      float num2 = num1 * t;
      return 0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * num1 + (-p0 + 3f * p1 - 3f * p2 + p3) * num2);
    }

    public static Quaternion CalculateRotation(Transform trans, Vector3[] path)
    {
      if (path == null || path.Length < 2)
        return Quaternion.identity;
      Vector3 position = trans.position;
      float num1 = 99999f;
      int index1 = -1;
      for (int index2 = 0; index2 < path.Length; ++index2)
      {
        float num2 = Vector3.Distance(position, path[index2]);
        if ((double) num2 < (double) num1)
        {
          num1 = num2;
          index1 = index2;
        }
      }
      int index3 = index1 + 1;
      int index4 = index1 - 1;
      return index3 >= path.Length || index4 < 0 ? trans.rotation : Quaternion.LookRotation((path[index3] - path[index1] + (path[index1] - path[index4])).normalized);
    }

    private static Vector3 ClosestPointOnSegment(
      Vector3 point,
      Vector3 segmentStart,
      Vector3 segmentEnd)
    {
      Vector3 rhs = segmentEnd - segmentStart;
      float magnitude = rhs.magnitude;
      rhs.Normalize();
      float num = Mathf.Clamp(Vector3.Dot(point - segmentStart, rhs), 0.0f, magnitude);
      return segmentStart + num * rhs;
    }
  }
}
