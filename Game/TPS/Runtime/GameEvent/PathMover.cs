// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.PathMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class PathMover
{
  public List<Vector3> pathPoints;
  public float moveSpeed = 5f;
  public int loopmode;
  public float timeScale = 1f;
  private int currentPointIndex;
  private Vector3 targetPoint;
  public Transform transform;
  private CoroutineHandle timer;
  private const float tickTime = 0.0166666675f;
  private Action onUpdate;
  private bool isPause;

  public PathMover(Transform t) => this.transform = t;

  public void SetUpdate(Action Update) => this.onUpdate = Update;

  public void StartPath(List<Vector3> points, float baseSpeed)
  {
    this.pathPoints = points;
    this.moveSpeed = baseSpeed;
    if (this.pathPoints.Count > 0)
    {
      this.transform.position = this.pathPoints[0];
      this.SetNextTarget();
    }
    this.timer = Timing.CallPeriodicallyFixedUpdate(0.0166666675f, new Action(this.Update), true);
  }

  private void Update()
  {
    if (this.isPause || this.pathPoints.Count < 2)
      return;
    this.transform.position = Vector3.MoveTowards(this.transform.position, this.targetPoint, this.moveSpeed * this.timeScale * Time.deltaTime);
    if ((double) Vector3.Distance(this.transform.position, this.targetPoint) < 0.10000000149011612)
      this.SetNextTarget();
    Action onUpdate = this.onUpdate;
    if (onUpdate == null)
      return;
    onUpdate();
  }

  public void Pause() => this.isPause = true;

  public void Resume() => this.isPause = false;

  public void End() => Timing.KillCoroutines(this.timer);

  private void SetNextTarget()
  {
    ++this.currentPointIndex;
    if (this.currentPointIndex >= this.pathPoints.Count)
    {
      if (this.loopmode == 1)
        this.currentPointIndex = 0;
      else if (this.loopmode == 2)
      {
        this.pathPoints.Reverse();
        this.currentPointIndex = 0;
      }
      else
      {
        this.End();
        return;
      }
    }
    this.targetPoint = this.pathPoints[this.currentPointIndex];
  }
}
