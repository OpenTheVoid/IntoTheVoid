// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadDragStopDraggable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadDragStopDraggable : MadDraggable
{
  public MadDragStopDraggable.DragStopCallback dragStopCallback;
  private List<Vector2> dragStops = new List<Vector2>();
  private int forcedDragStopIndex = -1;
  public MadDragStopDraggable.Direction direction;
  public bool directionInvert;
  private float avarageDistance;
  public float swipeVirtualDistanceModifier = 2f;
  public bool limitSwipeToSinglePage;
  public float switchAfterDistance = 0.5f;

  public int dragStopCount => this.dragStops.Count;

  public int dragStopCurrentIndex { get; private set; }

  public override Vector2 progress
  {
    get
    {
      if (this.dragStopCount == 0)
        return Vector2.zero;
      return this.dragStopCount == 1 ? new Vector2((float) this.dragStopCurrentIndex, 0.0f) : new Vector2((float) this.dragStopCurrentIndex / (float) (this.dragStopCount - 1), 0.0f);
    }
  }

  public bool animating { get; private set; }

  protected override void Update()
  {
    if (!Application.isPlaying)
      return;
    base.Update();
    if (this.dragStops.Count == 0)
      return;
    if (!this.IsTouchingSingle())
    {
      if (this.dragging)
      {
        int index = this.IntendedDragStopIndex();
        if (index != this.dragStopCurrentIndex)
        {
          this.dragStopCurrentIndex = index;
          this.dragStopCallback(index);
        }
        this.dragging = false;
      }
      if (this.forcedDragStopIndex != -1)
      {
        this.dragStopCurrentIndex = this.forcedDragStopIndex;
        this.dragStopCallback(this.dragStopCurrentIndex);
        this.forcedDragStopIndex = -1;
      }
      this.ReturnToDragStop();
      this.cameraPos = this.cachedCamPos;
      this.Clear();
    }
    else
    {
      this.forcedDragStopIndex = -1;
      int index1 = this.IntendedDragStopIndex();
      Vector2 cachedCamPos = this.cachedCamPos;
      Vector2 vector2_1 = this.TouchPosition();
      if (this.IsTouchingJustStarted())
      {
        this.lastPosition = vector2_1;
      }
      else
      {
        this.cachedCamPos = this.cachedCamPos - this.ApplyScreenAspect((vector2_1 - this.lastPosition) * (1f - this.ComputeDrag()));
        this.lastPosition = vector2_1;
      }
      int index2 = this.ClosestNeighborTo(index1);
      if (index2 != -1)
      {
        Vector2 vector2_2 = this.dragStops[index2] - this.dragStops[index1];
        float num = Vector2.Dot(this.cachedCamPos - this.dragStops[index1], vector2_2.normalized);
        Vector2 vector2_3 = vector2_2.normalized * num;
        this.cachedCamPos = this.dragStops[index1] + vector2_3;
      }
      else
        this.cachedCamPos = this.dragStops[index1];
      this.RegisterDelta(this.ApplyScreenAspect(this.cachedCamPos - cachedCamPos));
      if ((double) this.dragDistance <= (double) this.deadDistance)
        return;
      this.dragging = true;
      this.cameraPos = this.cachedCamPos;
    }
  }

  private float ComputeDrag()
  {
    int index = this.ClosestDragStopIndex();
    Vector2 dragStop = this.dragStops[index];
    return index == 0 && (double) this.cameraPos.x < (double) dragStop.x || index == this.dragStopCount - 1 && (double) this.cameraPos.x > (double) dragStop.x ? (float) ((double) Mathf.Abs(this.cameraPos.x - dragStop.x) / (double) Screen.width * 2.0) : 0.0f;
  }

  public void ClearDragStops()
  {
    this.dragStops.Clear();
    this.dragStopCurrentIndex = 0;
  }

  public int AddDragStop(float x, float y)
  {
    this.dragStops.Add(new Vector2(x, y));
    this.ComputeAvarageDistance();
    return this.dragStops.Count - 1;
  }

  private void ComputeAvarageDistance()
  {
    if (this.dragStops.Count < 2)
      return;
    float num = 0.0f;
    for (int index = 1; index < this.dragStops.Count; ++index)
      num += Vector2.Distance(this.dragStops[index - 1], this.dragStops[index]);
    this.avarageDistance = num / (float) (this.dragStops.Count - 1);
  }

  public void MoveTo(int dragStop, bool now)
  {
    this.forcedDragStopIndex = dragStop;
    if (now)
      return;
    this.lastTouchTime = Time.time;
    this.lastTouchCameraPos = this.cameraPos;
  }

  private void ReturnToDragStop()
  {
    Vector3 dragStop = (Vector3) this.dragStops[this.dragStopCurrentIndex];
    float num = Time.time - this.lastTouchTime;
    if ((double) num < (double) this.moveEasingDuration && this.cameraPos != (Vector2) dragStop)
    {
      this.animating = true;
      this.cachedCamPos = this.Ease(this.moveEasingType, this.lastTouchCameraPos, (Vector2) dragStop, num / this.moveEasingDuration);
    }
    else
    {
      this.animating = false;
      this.cachedCamPos = (Vector2) dragStop;
    }
  }

  private int IntendedDragStopIndex()
  {
    if (this.dragStops.Count == 0)
      return -1;
    if (this.forcedDragStopIndex != -1)
      return this.forcedDragStopIndex;
    int stopCurrentIndex = this.dragStopCurrentIndex;
    float inertiaForce = this.GetInertiaForce();
    float thredshold = this.avarageDistance * this.swipeVirtualDistanceModifier;
    int num = stopCurrentIndex;
    if ((double) inertiaForce > (double) thredshold)
      num = Mathf.Clamp(stopCurrentIndex + this.IndexChange(inertiaForce, thredshold), 0, this.dragStops.Count);
    else if ((double) inertiaForce < -(double) thredshold)
      num = Mathf.Clamp(stopCurrentIndex - this.IndexChange(inertiaForce, thredshold), 0, this.dragStops.Count);
    int index = Mathf.Clamp(num, 0, this.dragStops.Count - 1);
    if (this.limitSwipeToSinglePage)
      index = Mathf.Clamp(index, stopCurrentIndex - 1, stopCurrentIndex + 1);
    if (index == stopCurrentIndex && (double) Vector2.Distance(this.dragStops[stopCurrentIndex], this.cameraPos) > (double) this.avarageDistance * (double) this.switchAfterDistance)
    {
      index = this.ClosestDragStopIndex(stopCurrentIndex);
      if ((double) Vector2.Distance(this.dragStops[index], this.cameraPos) > (double) this.avarageDistance)
        index = stopCurrentIndex;
    }
    return index;
  }

  private int IndexChange(float force, float thredshold)
  {
    int num1 = (int) Mathf.Abs(force / thredshold);
    int num2 = 1;
    int num3 = 1;
    int num4 = 1;
    while (num1 > num2)
    {
      num2 += ++num3;
      ++num4;
    }
    return num4;
  }

  private float GetInertiaForce()
  {
    switch (this.direction)
    {
      case MadDragStopDraggable.Direction.Horizontal:
        return !this.directionInvert ? this.inertiaForce.x : -this.inertiaForce.x;
      case MadDragStopDraggable.Direction.Vertical:
        return !this.directionInvert ? -this.inertiaForce.y : this.inertiaForce.y;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private int ClosestDragStopIndex(int skip = -1)
  {
    if (this.forcedDragStopIndex != -1 && this.forcedDragStopIndex != skip)
      return this.forcedDragStopIndex;
    Vector3 cachedCamPos = (Vector3) this.cachedCamPos;
    float num1 = float.PositiveInfinity;
    int num2 = -1;
    for (int index = 0; index < this.dragStops.Count; ++index)
    {
      Vector2 dragStop = this.dragStops[index];
      float num3 = Vector2.Distance((Vector2) cachedCamPos, dragStop);
      if ((double) num3 < (double) num1 && index != skip)
      {
        num1 = num3;
        num2 = index;
      }
    }
    return num2;
  }

  private int ClosestNeighborTo(int index)
  {
    int num1 = -1;
    float num2 = float.PositiveInfinity;
    Vector2 dragStop1 = this.dragStops[index];
    if (index - 1 >= 0)
    {
      Vector2 dragStop2 = this.dragStops[index - 1];
      num2 = Vector2.Distance(dragStop1, dragStop2);
      num1 = index - 1;
    }
    if (index + 1 < this.dragStops.Count)
    {
      Vector2 dragStop3 = this.dragStops[index + 1];
      if ((double) Vector2.Distance(dragStop1, dragStop3) < (double) num2)
        num1 = index + 1;
    }
    return num1;
  }

  public float GetProgress()
  {
    if (!this.animating && !this.dragging)
      return (float) this.dragStopCurrentIndex;
    int skip = this.ClosestDragStopIndex();
    int num = this.ClosestDragStopIndex(skip);
    if (skip == -1 || num == -1)
      return (float) this.dragStopCurrentIndex;
    int index1 = skip < num ? skip : num;
    int index2 = skip < num ? num : skip;
    Vector2 dragStop1 = this.dragStops[index1];
    Vector2 dragStop2 = this.dragStops[index2];
    return (float) index1 + Mathf.Abs((this.cameraPos - dragStop1).magnitude / (dragStop2 - dragStop1).magnitude);
  }

  public delegate void DragStopCallback(int index);

  public enum Direction
  {
    Horizontal,
    Vertical,
  }
}
