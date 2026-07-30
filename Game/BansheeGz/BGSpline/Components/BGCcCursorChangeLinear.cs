// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcCursorChangeLinear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcCursorChangeLinear")]
[BGCc.CcDescriptor(Description = "Change cursor position linearly", Name = "Cursor Change Linear", Icon = "BGCcCursorChangeLinear123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcCursorChangeLinear")]
public class BGCcCursorChangeLinear : BGCcWithCursor
{
  public const float SpeedThreshold = 1E-05f;
  [SerializeField]
  [Tooltip("Cursor will be moved in FixedUpdate instead of Update")]
  private bool useFixedUpdate;
  [SerializeField]
  [Tooltip("Constant movement speed along the curve (Speed * Time.deltaTime).You can override this value for each point with speedField")]
  private float speed = 5f;
  [SerializeField]
  [Tooltip("How to change speed, then curve's end reached.")]
  private BGCcCursorChangeLinear.OverflowControlEnum overflowControl;
  [SerializeField]
  [Tooltip("If curve's length changed, cursor position be adjusted with curve's length to ensure visually constant speed along the curve. ")]
  private bool adjustByTotalLength;
  [SerializeField]
  [Tooltip("Field to store the speed between each point. It should be a float field.")]
  private BGCurvePointField speedField;
  [SerializeField]
  [Tooltip("Delay at each point. You can override this value for each point with delayField")]
  private float delay;
  [SerializeField]
  [Tooltip("Field to store the delays at points. It should be a float field.")]
  private BGCurvePointField delayField;
  [SerializeField]
  [Tooltip("Event is fired, then point is reached")]
  private BGCcCursorChangeLinear.PointReachedEvent pointReachedEvent = new BGCcCursorChangeLinear.PointReachedEvent();
  private float oldLength;
  private bool speedReversed;
  private int currentSectionIndex;
  private float delayStarted = -1f;
  private bool speedWasPositiveWhileDelayed;
  private bool skipZeroPoint;

  public event EventHandler<BGCcCursorChangeLinear.PointReachedArgs> PointReached;

  public BGCcCursorChangeLinear.OverflowControlEnum OverflowControl
  {
    get => this.overflowControl;
    set
    {
      if (!this.ParamChanged<BGCcCursorChangeLinear.OverflowControlEnum>(ref this.overflowControl, value))
        return;
      this.Stopped = false;
    }
  }

  public float Speed
  {
    get => this.speed;
    set => this.ParamChanged<float>(ref this.speed, value);
  }

  public bool AdjustByTotalLength
  {
    get => this.adjustByTotalLength;
    set => this.ParamChanged<bool>(ref this.adjustByTotalLength, value);
  }

  public BGCurvePointField SpeedField
  {
    get => this.speedField;
    set => this.ParamChanged<BGCurvePointField>(ref this.speedField, value);
  }

  public float Delay
  {
    get => this.delay;
    set => this.ParamChanged<float>(ref this.delay, value);
  }

  public BGCurvePointField DelayField
  {
    get => this.delayField;
    set => this.ParamChanged<BGCurvePointField>(ref this.delayField, value);
  }

  public bool UseFixedUpdate
  {
    get => this.useFixedUpdate;
    set => this.ParamChanged<bool>(ref this.useFixedUpdate, value);
  }

  public bool Stopped { get; set; }

  public bool SpeedReversed => this.speedReversed;

  public float CurrentSpeed
  {
    get
    {
      if (this.Curve.PointsCount < 2)
        return 0.0f;
      if ((UnityEngine.Object) this.speedField == (UnityEngine.Object) null)
        return this.speed;
      float num = this.Curve[this.Cursor.CalculateSectionIndex()].GetFloat(this.speedField.FieldName);
      return !this.speedReversed ? num : -num;
    }
  }

  public override void Start()
  {
    this.oldLength = this.Cursor.Math.GetDistance(-1);
    if (!Application.isPlaying || this.Curve.PointsCount <= 1 || (double) this.delay <= 0.0 && !((UnityEngine.Object) this.delayField != (UnityEngine.Object) null) && this.pointReachedEvent.GetPersistentEventCount() <= 0 && this.PointReached == null)
      return;
    this.currentSectionIndex = this.Cursor.Math.Math.CalcSectionIndexByDistance(this.Cursor.Distance);
  }

  private void Update()
  {
    if (this.useFixedUpdate)
      return;
    this.Step();
  }

  private void FixedUpdate()
  {
    if (!this.useFixedUpdate)
      return;
    this.Step();
  }

  private void Step()
  {
    if (this.Stopped || (UnityEngine.Object) this.speedField == (UnityEngine.Object) null && (double) Mathf.Abs(this.speed) < 9.9999997473787516E-06 || this.Curve.PointsCount < 2)
      return;
    BGCcCursor cursor = this.Cursor;
    BGCurveBaseMath math = cursor.Math.Math;
    bool isPlaying = Application.isPlaying;
    if (isPlaying && (double) this.delayStarted >= 0.0 && !this.CheckIfDelayIsOver(math, cursor) || (double) this.delayStarted >= 0.0)
      return;
    float distance = cursor.Distance;
    float num1 = 0.0f;
    if (this.adjustByTotalLength)
    {
      num1 = math.GetDistance(-1);
      if ((double) Math.Abs(num1) > 9.9999997473787516E-06 && (double) Math.Abs(this.oldLength) > 9.9999997473787516E-06 && (double) Math.Abs(num1 - this.oldLength) > 9.9999997473787516E-06)
        distance = distance * num1 / this.oldLength;
    }
    int newSectionIndex = -1;
    bool firingEvents = this.pointReachedEvent.GetPersistentEventCount() > 0 || this.PointReached != null;
    bool checkDelay = isPlaying && ((double) this.delay > 0.0 || (UnityEngine.Object) this.delayField != (UnityEngine.Object) null);
    if (checkDelay | firingEvents && this.CheckForNewDelay(math, distance, ref newSectionIndex, checkDelay, firingEvents))
      return;
    float num2 = this.speed;
    if ((UnityEngine.Object) this.speedField != (UnityEngine.Object) null)
    {
      if (newSectionIndex == -1)
        newSectionIndex = math.CalcSectionIndexByDistance(distance);
      num2 = this.Curve[newSectionIndex].GetFloat(this.speedField.FieldName);
      if (this.speedReversed)
        num2 = -num2;
    }
    float newDistance = distance + num2 * Time.deltaTime;
    if ((double) newDistance < 0.0 || (double) newDistance > (double) math.GetDistance(-1))
      this.Overflow(math, ref newDistance, (double) num2 >= 0.0, checkDelay, firingEvents);
    cursor.Distance = newDistance;
    this.oldLength = num1;
  }

  public float GetDelayAtPoint(int point)
  {
    return !((UnityEngine.Object) this.delayField == (UnityEngine.Object) null) ? this.Curve[point].GetFloat(this.delayField.FieldName) : this.delay;
  }

  public float GetSpeedAtPoint(int point)
  {
    return !((UnityEngine.Object) this.speedField == (UnityEngine.Object) null) ? this.Curve[point].GetFloat(this.speedField.FieldName) : this.speed;
  }

  private bool IsDelayRequired(int pointIndex)
  {
    bool flag = (UnityEngine.Object) this.delayField != (UnityEngine.Object) null;
    if (!flag && (double) this.delay > 0.0)
      return true;
    return flag && (double) this.Curve[pointIndex].GetFloat(this.delayField.FieldName) > 9.9999997473787516E-06;
  }

  private void StartDelay(bool speedIsPositive)
  {
    this.delayStarted = Time.time;
    this.speedWasPositiveWhileDelayed = speedIsPositive;
  }

  private bool CheckForNewDelay(
    BGCurveBaseMath math,
    float distance,
    ref int newSectionIndex,
    bool checkDelay,
    bool firingEvents)
  {
    if (this.currentSectionIndex == 0 && this.skipZeroPoint || !math.Curve.Closed && this.currentSectionIndex == math.Curve.PointsCount - 1)
      return false;
    newSectionIndex = math.CalcSectionIndexByDistance(distance);
    if (this.currentSectionIndex != newSectionIndex)
    {
      bool speedPositive;
      if ((UnityEngine.Object) this.speedField == (UnityEngine.Object) null)
      {
        speedPositive = (double) this.speed > 0.0;
      }
      else
      {
        speedPositive = (double) this.Curve[this.currentSectionIndex].GetFloat(this.speedField.FieldName) > 0.0;
        if (this.speedReversed)
          speedPositive = !speedPositive;
      }
      if (this.CheckDelayAtSectionChanged(newSectionIndex, checkDelay, firingEvents, speedPositive))
        return true;
    }
    this.delayStarted = -1f;
    return false;
  }

  private bool CheckDelayAtSectionChanged(
    int newSectionIndex,
    bool checkDelay,
    bool firingEvents,
    bool speedPositive)
  {
    BGCcCursor cursor = this.Cursor;
    BGCurveBaseMath math = cursor.Math.Math;
    int num = this.Curve.PointsCount - 1;
    if (speedPositive)
    {
      if (newSectionIndex > this.currentSectionIndex)
      {
        for (int pointIndex = this.currentSectionIndex + 1; pointIndex <= newSectionIndex; ++pointIndex)
        {
          if (firingEvents)
            this.FirePointReachedEvent(pointIndex);
          if (checkDelay && this.CheckDelayAtPoint(math, cursor, pointIndex, speedPositive))
            return true;
        }
      }
    }
    else
    {
      if (this.currentSectionIndex == 0 && !this.Curve.Closed)
        this.currentSectionIndex = num;
      if (newSectionIndex < this.currentSectionIndex)
      {
        for (int currentSectionIndex = this.currentSectionIndex; currentSectionIndex > newSectionIndex; --currentSectionIndex)
        {
          if (firingEvents)
            this.FirePointReachedEvent(currentSectionIndex);
          if (checkDelay && this.CheckDelayAtPoint(math, cursor, currentSectionIndex, speedPositive))
            return true;
        }
      }
    }
    this.currentSectionIndex = newSectionIndex;
    return false;
  }

  private bool CheckDelayAtPoint(
    BGCurveBaseMath math,
    BGCcCursor cursor,
    int pointIndex,
    bool speedPositive)
  {
    if (!this.IsDelayRequired(pointIndex))
      return false;
    this.currentSectionIndex = pointIndex;
    cursor.Distance = this.Curve.PointsCount - 1 != pointIndex || this.Curve.Closed ? math[pointIndex].DistanceFromStartToOrigin : math.GetDistance(-1);
    this.StartDelay(speedPositive);
    return true;
  }

  private void Overflow(
    BGCurveBaseMath math,
    ref float newDistance,
    bool currentSpeedPositive,
    bool checkDelay,
    bool firingEvents)
  {
    bool flag = (double) newDistance < 0.0;
    float distance = math.GetDistance(-1);
    int num = this.Curve.PointsCount - 1;
    if (checkDelay | firingEvents)
    {
      if (currentSpeedPositive)
      {
        int newSectionIndex = num;
        if (this.currentSectionIndex != newSectionIndex && this.CheckDelayAtSectionChanged(newSectionIndex, checkDelay, firingEvents, true))
          return;
      }
      else
      {
        if (this.currentSectionIndex > 0 && this.CheckDelayAtSectionChanged(0, checkDelay, firingEvents, false))
          return;
        if (!this.skipZeroPoint && checkDelay && this.CheckDelayAtPoint(math, this.Cursor, 0, false))
        {
          if (firingEvents)
            this.FirePointReachedEvent(0);
          this.skipZeroPoint = true;
          return;
        }
      }
    }
    switch (this.overflowControl)
    {
      case BGCcCursorChangeLinear.OverflowControlEnum.Cycle:
        newDistance = flag ? distance + newDistance : newDistance - distance;
        break;
      case BGCcCursorChangeLinear.OverflowControlEnum.PingPong:
        if ((UnityEngine.Object) this.speedField == (UnityEngine.Object) null)
          this.speed = -this.speed;
        this.speedReversed = !this.speedReversed;
        currentSpeedPositive = !currentSpeedPositive;
        newDistance = flag ? -newDistance : distance * 2f - newDistance;
        break;
      case BGCcCursorChangeLinear.OverflowControlEnum.Stop:
        newDistance = flag ? 0.0f : distance;
        this.Stopped = true;
        break;
    }
    if ((double) newDistance < 0.0)
      newDistance = 0.0f;
    else if ((double) newDistance > (double) distance)
      newDistance = distance;
    if (!(checkDelay | firingEvents))
      return;
    if (this.Curve.Closed)
    {
      if (this.skipZeroPoint)
      {
        this.skipZeroPoint = false;
      }
      else
      {
        if (firingEvents)
          this.FirePointReachedEvent(0);
        this.currentSectionIndex = currentSpeedPositive ? 0 : num;
        if (!checkDelay)
          return;
        this.CheckDelayAtPoint(math, this.Cursor, 0, currentSpeedPositive);
      }
    }
    else if (flag)
    {
      if (this.skipZeroPoint)
      {
        this.skipZeroPoint = false;
      }
      else
      {
        this.currentSectionIndex = 0;
        if (firingEvents)
          this.FirePointReachedEvent(0);
        if (!checkDelay)
          return;
        this.CheckDelayAtPoint(math, this.Cursor, 0, currentSpeedPositive);
      }
    }
    else
    {
      if (this.Curve.Closed)
        return;
      if (currentSpeedPositive)
      {
        this.currentSectionIndex = 0;
        if (firingEvents)
          this.FirePointReachedEvent(0);
        if (!checkDelay)
          return;
        this.CheckDelayAtPoint(math, this.Cursor, 0, currentSpeedPositive);
      }
      else
        this.currentSectionIndex = num - 1;
    }
  }

  private bool CheckIfDelayIsOver(BGCurveBaseMath math, BGCcCursor cursor)
  {
    int num = this.Curve.PointsCount - 1;
    if (this.adjustByTotalLength)
      this.oldLength = math.GetDistance(-1);
    bool flag = !this.Curve.Closed && this.currentSectionIndex == num;
    cursor.Distance = flag ? math.GetDistance(-1) : math[this.currentSectionIndex].DistanceFromStartToOrigin;
    if ((double) Time.time - (double) this.delayStarted <= (double) this.GetDelayAtPoint(this.currentSectionIndex))
      return false;
    float speed = this.speed;
    if ((UnityEngine.Object) this.speedField != (UnityEngine.Object) null)
      speed = this.Curve[this.currentSectionIndex].GetFloat(this.speedField.FieldName);
    this.delayStarted = -1f;
    if (this.speedWasPositiveWhileDelayed)
      cursor.Distance += Mathf.Abs(speed * Time.deltaTime);
    else if (this.currentSectionIndex > 0)
    {
      --this.currentSectionIndex;
      cursor.Distance -= Mathf.Abs(speed * Time.deltaTime);
    }
    else if (!this.skipZeroPoint)
    {
      this.currentSectionIndex = num;
      cursor.Distance = math.GetDistance(-1) - Mathf.Abs(speed * Time.deltaTime);
    }
    return true;
  }

  private void FirePointReachedEvent(int pointIndex)
  {
    if (this.PointReached != null)
      this.PointReached((object) this, BGCcCursorChangeLinear.PointReachedArgs.GetInstance(pointIndex));
    if (this.pointReachedEvent.GetPersistentEventCount() <= 0)
      return;
    this.pointReachedEvent.Invoke(pointIndex);
  }

  public enum OverflowControlEnum
  {
    Cycle,
    PingPong,
    Stop,
  }

  [Serializable]
  public class PointReachedEvent : UnityEvent<int>
  {
  }

  public class PointReachedArgs : EventArgs
  {
    private static readonly BGCcCursorChangeLinear.PointReachedArgs Instance = new BGCcCursorChangeLinear.PointReachedArgs();

    public int PointIndex { get; private set; }

    private PointReachedArgs()
    {
    }

    public static BGCcCursorChangeLinear.PointReachedArgs GetInstance(int index)
    {
      BGCcCursorChangeLinear.PointReachedArgs.Instance.PointIndex = index;
      return BGCcCursorChangeLinear.PointReachedArgs.Instance;
    }
  }
}
