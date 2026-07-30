// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.TownPathMoveScheduler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class TownPathMoveScheduler
{
  public PlayerObject player;
  public PlayerUnit unit;
  private Seeker seeker;
  private SimpleSmoothModifier smoother;
  private Vector3 dest;
  private int curPathIdx = -1;
  private List<Vector3> pathV;
  private float _disPos = 0.1f;
  public bool ForceSetPos;
  private bool willReSeek;
  private int retrySeekCount;
  private int samePosMonitorCount;
  private Vector3 lastMonitorPos = Vector3.zero;

  private bool running => this.pathV != null;

  public TownPathMoveScheduler(PlayerUnit unit, PlayerObject obj)
  {
    this.unit = unit;
    this.player = obj;
    this.seeker = obj.gameObject.SafeAddComponent<Seeker>();
    this.smoother = obj.gameObject.SafeAddComponent<SimpleSmoothModifier>();
    this.smoother.smoothType = (SimpleSmoothModifier.SmoothType) 0;
  }

  private void OnReachedKeypoint()
  {
    if (!this.willReSeek)
      return;
    this.willReSeek = false;
    if ((double) Vector3.Distance(this.player.transform.position, this.dest) > (double) this._disPos)
      this.Seek(this.player.transform.position, this.dest);
    else
      this.Stop();
  }

  private void Seek(Vector3 startPoint, Vector3 endPoint)
  {
    if (this.running)
    {
      this.willReSeek = true;
    }
    else
    {
      endPoint = endPoint.AstarPosFixed(false);
      // ISSUE: method pointer
      this.seeker.StartPath(startPoint, endPoint, this.OnPathComplete);
    }
  }

  private bool TryRunWithoutAstar(Vector3 start, Vector3 end)
  {
    if (Mathf.Approximately(Mathf.Abs(start.y - end.y), Vector3.Distance(start, end)))
      return false;
    float num = 3f;
    List<Vector3> vector3List = new List<Vector3>();
    vector3List.Add(start);
    for (int index = 0; (double) index < (double) num; ++index)
    {
      Vector3 vector3 = Vector3.Lerp(start, end, (float) (index + 1) / (num + 1f)).AstarPosFixed(false);
      vector3List.Add(vector3);
    }
    if (!Mathf.Approximately(Vector3.Distance(end, vector3List.LastOrDefault<Vector3>()), 0.0f))
    {
      vector3List.RemoveRange(1, vector3List.Count - 2);
      vector3List.Add(end);
    }
    this.DoPath(vector3List);
    return true;
  }

  private void SmoothPath(Path path) => ((MonoModifier) this.smoother).Apply(path);

  private void OnPathComplete(Path path)
  {
    if (path.error)
    {
      this.pathV = (List<Vector3>) null;
      this.Stop();
      this.player.CharacterLocomotion.SetPosition(this.dest, false);
    }
    else if ((double) path.GetTotalLength() > 10.0)
    {
      this.Stop();
      this.player.CharacterLocomotion.SetPosition(this.dest, false);
    }
    else
    {
      this.SmoothPath(path);
      if (path.vectorPath.Count > 0 && (double) Vector3.Distance(path.vectorPath[0], this.player.transform.position) > 0.10000000149011612)
        path.vectorPath.Insert(0, this.player.transform.position);
      this.DoPath(path.vectorPath);
    }
  }

  public void DoPath(List<Vector3> path)
  {
    this.pathV = path;
    this.curPathIdx = 1;
  }

  public bool IsPointInView(Vector3 worldPoint)
  {
    Camera main = Camera.main;
    Vector4 vector4 = main.projectionMatrix * main.worldToCameraMatrix * new Vector4(worldPoint.x, worldPoint.y, worldPoint.z, 1f);
    Vector3 vector3 = new Vector3(vector4.x / vector4.w, vector4.y / vector4.w, vector4.z / vector4.w);
    return (double) vector3.x >= -1.0 && (double) vector3.x <= 1.0 && (double) vector3.y >= -1.0 && (double) vector3.y <= 1.0 && (double) vector3.z >= 0.0 && (double) vector3.z <= 1.0;
  }

  public void SetDest(Vector3 dest)
  {
    if (!RoomManagerDemo.townMultiplayerLodManager.ShouldKeepHighQuality && !this.IsPointInView(dest + Vector3.up * 1.5f) && !this.unit.beObject.Visible)
    {
      this.Stop();
      this.player.CharacterLocomotion.SetPosition(dest, false);
    }
    else
    {
      if ((double) Vector3.Distance(dest, this.dest) < (double) this._disPos)
        return;
      this.dest = dest;
      if (this.TryRunWithoutAstar(this.player.transform.position, this.dest))
        return;
      this.Seek(this.player.transform.position, dest);
    }
  }

  private void RetrySeek()
  {
    ++this.retrySeekCount;
    if (this.retrySeekCount >= 2)
    {
      this.player.CharacterLocomotion.SetPosition(this.dest, false);
      this.retrySeekCount = 0;
    }
    else
      this.Seek(this.player.transform.position, this.dest);
  }

  private void MonitorPathStuck()
  {
    if (!this.ForceSetPos && this.running)
    {
      if (this.lastMonitorPos == Vector3.zero)
        this.lastMonitorPos = this.player.transform.position;
      else if ((double) Vector3.Distance(this.lastMonitorPos, this.player.transform.position) < 0.10000000149011612)
      {
        this.lastMonitorPos = this.player.transform.position;
        ++this.samePosMonitorCount;
        if (this.samePosMonitorCount <= 10)
          return;
        this.Stop();
        this.RetrySeek();
        this.samePosMonitorCount = 0;
      }
      else
      {
        this.lastMonitorPos = this.player.transform.position;
        this.retrySeekCount = 0;
        this.samePosMonitorCount = 0;
      }
    }
    else
    {
      this.retrySeekCount = 0;
      this.samePosMonitorCount = 0;
      this.lastMonitorPos = Vector3.zero;
    }
  }

  public void Stop()
  {
    if (this.willReSeek)
    {
      this.pathV = (List<Vector3>) null;
      this.curPathIdx = -1;
      this.OnReachedKeypoint();
    }
    else
    {
      this.unit.SetTownFakeInput(0.0f, 0.0f);
      this.pathV = (List<Vector3>) null;
      this.curPathIdx = -1;
      this.OnReachedKeypoint();
    }
  }

  public void FixedUpdate()
  {
    if (this.pathV == null || (Object) this.player == (Object) null || this.player.transform.IsNull())
      return;
    if (this.curPathIdx > this.pathV.Count)
    {
      this.Stop();
    }
    else
    {
      Vector3 vector3_1 = this.pathV[this.curPathIdx];
      Transform transform = this.player.transform;
      Vector3 position = transform.position;
      if ((double) Vector3.Distance(new Vector3(vector3_1.x, 0.0f, vector3_1.z), new Vector3(position.x, 0.0f, position.z)) < 0.5)
      {
        ++this.curPathIdx;
        if (this.curPathIdx < this.pathV.Count)
          return;
        this.Stop();
      }
      else
      {
        Vector3 normalized = (vector3_1 - transform.position).normalized;
        Vector3 vector3_2 = new Vector3(normalized.x, 0.0f, normalized.z);
        Vector3 vector3_3 = Vector3.Project(normalized, transform.right);
        Vector3 vector3_4 = Vector3.Project(normalized, this.player.transform.forward);
        this.player.CharacterLocomotion.LookSource.Transform.eulerAngles = new Vector3(0.0f, this.player.transform.eulerAngles.y, 0.0f);
        float hor = vector3_3.magnitude * Vector3.Dot(transform.right, vector3_2.normalized);
        float ver = vector3_4.magnitude * Vector3.Dot(transform.forward, vector3_2.normalized);
        this.player.CharacterLocomotion.ManualMove = false;
        RoomManagerDemo.townMultiplayerLodManager?.SetPlayerShouldDoLocoMove(this.unit);
        this.unit.SetTownFakeInput(hor, ver);
        this.MonitorPathStuck();
      }
    }
  }
}
