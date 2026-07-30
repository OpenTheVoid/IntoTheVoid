// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.Curve
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Unity.Collections;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct Curve
{
  internal const float Epsilon = 1E-05f;
  internal const byte False = 0;
  internal const byte True = 1;
  private Matrix4x4 mCurveMatrix;
  private byte hasChanged;
  public JobAction Changed;
  public byte bInited;
  private byte closed;
  internal NativeArray<CurvePoint> Points;
  private EventModeEnum eventMode;
  private ForceChangedEventModeEnum forceChangedEventMode;
  private byte changed;
  private byte immediateChangeEvents;
  private EventModeEnum eventModeOld;
  private ChangeTypeEnum lastEventType;

  public Vector3 TransformPoint(Vector3 localPosition)
  {
    return this.mCurveMatrix.MultiplyPoint(localPosition);
  }

  public Vector3 InverseTransformPoint(Vector3 worldPosition)
  {
    return this.mCurveMatrix.inverse.MultiplyPoint(worldPosition);
  }

  public Vector3 TransformVector(Vector3 localVector)
  {
    return this.mCurveMatrix.MultiplyVector(localVector);
  }

  public Vector3 InverseTransformVector(Vector3 worldVector)
  {
    return this.mCurveMatrix.inverse.MultiplyVector(worldVector);
  }

  public Vector3 TransformDirection(Vector3 localDirection)
  {
    return this.mCurveMatrix.rotation * localDirection;
  }

  public Vector3 InverseTransformDirection(Vector3 worldDirection)
  {
    return this.mCurveMatrix.inverse.rotation * worldDirection;
  }

  public void SetWorldMatrixPosition(Vector3 worldPosition)
  {
    this.mCurveMatrix.m03 = worldPosition.x;
    this.mCurveMatrix.m13 = worldPosition.y;
    this.mCurveMatrix.m23 = worldPosition.z;
    this.hasChanged = (byte) 1;
  }

  public void TranslateWorldMatrix(Vector3 worldVector)
  {
    this.mCurveMatrix.m03 += worldVector.x;
    this.mCurveMatrix.m13 += worldVector.y;
    this.mCurveMatrix.m23 += worldVector.z;
    this.hasChanged = (byte) 1;
  }

  public Vector3 forward => this.TransformVector(Vector3.forward);

  public Vector3 position => (Vector3) this.mCurveMatrix.GetColumn(3);

  public Matrix4x4 CurveMatrix
  {
    get => this.mCurveMatrix;
    set
    {
      this.mCurveMatrix = value;
      this.hasChanged = (byte) 1;
    }
  }

  public void Init()
  {
    this.Points = new NativeArray<CurvePoint>(0, Allocator.Persistent);
    this.bInited = (byte) 1;
  }

  public void Dispose()
  {
    if (this.bInited != (byte) 0)
      return;
    this.Points.Dispose();
  }

  public byte Closed
  {
    get => this.closed;
    set
    {
      if ((int) value == (int) this.closed)
        return;
      this.closed = value;
      this.FireChange(ChangeTypeEnum.Points);
    }
  }

  public ForceChangedEventModeEnum ForceChangedEventMode
  {
    get => this.forceChangedEventMode;
    set
    {
      if (this.forceChangedEventMode == value)
        return;
      this.forceChangedEventMode = value;
      this.FireChange(ChangeTypeEnum.Curve);
    }
  }

  public byte SupressEvents
  {
    get => this.eventMode != EventModeEnum.NoEvents ? (byte) 0 : (byte) 1;
    set
    {
      if (value == (byte) 1 && this.eventMode != EventModeEnum.NoEvents)
        this.eventModeOld = this.eventMode;
      this.eventMode = value == (byte) 1 ? EventModeEnum.NoEvents : this.eventModeOld;
    }
  }

  public byte UseEventsArgs { get; set; }

  public EventModeEnum EventMode
  {
    get => this.eventMode;
    set => this.eventMode = value;
  }

  public byte ImmediateChangeEvents
  {
    get => this.immediateChangeEvents;
    set => this.immediateChangeEvents = value;
  }

  public CurvePoint CreatePointFromWorldPosition(Vector3 worldPos, ControlTypeEnum controlType)
  {
    CurvePoint fromWorldPosition = new CurvePoint();
    fromWorldPosition.Init(this, worldPos, controlType, (byte) 1);
    return fromWorldPosition;
  }

  public CurvePoint CreatePointFromWorldPosition(
    Vector3 worldPos,
    ControlTypeEnum controlType,
    Vector3 control1WorldPos,
    Vector3 control2WorldPos)
  {
    CurvePoint fromWorldPosition = new CurvePoint();
    fromWorldPosition.Init(this, worldPos, controlType, control1WorldPos, control2WorldPos, (byte) 1);
    return fromWorldPosition;
  }

  public CurvePoint CreatePointFromLocalPosition(Vector3 localPos, ControlTypeEnum controlType)
  {
    CurvePoint fromLocalPosition = new CurvePoint();
    fromLocalPosition.Init(this, localPos, controlType);
    return fromLocalPosition;
  }

  public CurvePoint CreatePointFromLocalPosition(
    Vector3 localPos,
    ControlTypeEnum controlType,
    Vector3 control1LocalPos,
    Vector3 control2LocalPos)
  {
    CurvePoint fromLocalPosition = new CurvePoint();
    fromLocalPosition.Init(this, localPos, controlType, control1LocalPos, control2LocalPos);
    return fromLocalPosition;
  }

  public void Clear()
  {
    int length = this.Points.Length;
    this.Points.Dispose();
    this.Points = new NativeArray<CurvePoint>(1, Allocator.Persistent);
    this.FireChange(ChangeTypeEnum.Points);
  }

  public CurvePoint AddPoint(CurvePoint point)
  {
    return this.AddPoint(point, this.Points.Length, (byte) 0);
  }

  public CurvePoint AddPoint(CurvePoint point, int index) => this.AddPoint(point, index, (byte) 0);

  public void AddPoints(NativeArray<CurvePoint> points)
  {
    this.AddPoints(points, this.Points.Length, (byte) 0);
  }

  public void AddPoints(NativeArray<CurvePoint> points, int index)
  {
    this.AddPoints(points, index, (byte) 0);
  }

  public void Swap(int index1, int index2)
  {
    if (index1 < 0 || index1 >= this.Points.Length || index2 < 0 || index2 >= this.Points.Length)
    {
      Debug.LogError((object) $"Unable to remove a point. Invalid indexes: {index1.ToString()}, {index2.ToString()}");
    }
    else
    {
      NativeArray<CurvePoint> points = this.Points;
      CurvePoint curvePoint1 = points[index1];
      CurvePoint curvePoint2 = points[index2];
      points[index2] = curvePoint1;
      points[index1] = curvePoint2;
      this.FireChange(ChangeTypeEnum.Points);
    }
  }

  public void Reverse()
  {
    int length = this.Points.Length;
    if (length < 2)
      return;
    NativeArray<CurvePoint> points = this.Points;
    int index1 = length >> 1;
    int num = length - 1;
    for (int index2 = 0; index2 < index1; ++index2)
    {
      CurvePoint curvePoint1 = points[index2];
      CurvePoint curvePoint2 = points[num - index2];
      Vector3 positionLocal = curvePoint2.PositionLocal;
      ControlTypeEnum controlType = curvePoint2.ControlType;
      Vector3 controlFirstLocal = curvePoint2.ControlFirstLocal;
      Vector3 controlSecondLocal = curvePoint2.ControlSecondLocal;
      curvePoint2.PositionLocal = curvePoint1.PositionLocal;
      curvePoint2.ControlType = curvePoint1.ControlType;
      curvePoint2.ControlFirstLocal = curvePoint1.ControlSecondLocal;
      curvePoint2.ControlSecondLocal = curvePoint1.ControlFirstLocal;
      curvePoint1.PositionLocal = positionLocal;
      curvePoint1.ControlType = controlType;
      curvePoint1.ControlFirstLocal = controlSecondLocal;
      curvePoint1.ControlSecondLocal = controlFirstLocal;
    }
    if (length % 2 != 0)
    {
      CurvePoint curvePoint = points[index1];
      Vector3 controlFirstLocal = curvePoint.ControlFirstLocal;
      curvePoint.ControlFirstLocal = curvePoint.ControlSecondLocal;
      curvePoint.ControlSecondLocal = controlFirstLocal;
    }
    this.FireChange(ChangeTypeEnum.Points);
  }

  public void Apply2D(CurvePoint point)
  {
    point.PositionLocal = point.PositionLocal;
    point.ControlFirstLocal = point.ControlFirstLocal;
    point.ControlSecondLocal = point.ControlSecondLocal;
  }

  public void FireChange(ChangeTypeEnum changeType, object sender = null)
  {
    if (this.eventMode == EventModeEnum.NoEvents || this.Changed.Callback == null)
      return;
    this.Changed.Callback();
  }

  public void Update()
  {
    if (Time.frameCount == 1)
      this.hasChanged = (byte) 0;
    if (this.eventMode != EventModeEnum.Update || this.Changed.Callback == null)
      return;
    this.FireFinalEvent();
  }

  public void LateUpdate()
  {
    if (this.eventMode != EventModeEnum.LateUpdate || this.Changed.Callback == null)
      return;
    this.FireFinalEvent();
  }

  public Vector3 ToLocal(Vector3 worldPoint) => this.InverseTransformPoint(worldPoint);

  public Vector3 ToWorld(Vector3 localPoint) => this.TransformPoint(localPoint);

  public Vector3 ToLocalDirection(Vector3 direction) => this.InverseTransformDirection(direction);

  public Vector3 ToWorldDirection(Vector3 direction) => this.TransformDirection(direction);

  private CurvePoint AddPoint(CurvePoint point, int index, byte skipFieldsProcessing = 0)
  {
    if (index < 0 || index > this.Points.Length)
    {
      Debug.LogError((object) ("Unable to add a point. Invalid index: " + index.ToString()));
      return new CurvePoint();
    }
    NativeArray<CurvePoint> nativeArray = new NativeArray<CurvePoint>(this.Points.Length + 1, Allocator.Persistent);
    NativeArray<CurvePoint> subArray1 = this.Points.GetSubArray(0, index);
    NativeArray<CurvePoint> subArray2 = this.Points.GetSubArray(index, this.Points.Length - 1);
    if (subArray1.Length != 0)
      NativeArray<CurvePoint>.Copy(subArray1, 0, nativeArray, 0, subArray1.Length);
    nativeArray[index] = point;
    if (subArray2.Length != 0)
      NativeArray<CurvePoint>.Copy(subArray2, 0, nativeArray, index + 1, subArray2.Length);
    this.Points.CopyFrom(nativeArray);
    CurvePoint curvePoint = point;
    this.FireChange(ChangeTypeEnum.Point);
    return curvePoint;
  }

  private void AddPoints(NativeArray<CurvePoint> points, int index, byte skipFieldsProcessing = 0)
  {
    if (points.Length == 0)
      return;
    if (index < 0 || index > this.Points.Length)
    {
      Debug.LogError((object) ("Unable to add points. Invalid index: " + index.ToString()));
    }
    else
    {
      NativeArray<CurvePoint> nativeArray = new NativeArray<CurvePoint>(this.Points.Length + points.Length, Allocator.Persistent);
      NativeArray<CurvePoint> subArray1 = this.Points.GetSubArray(0, index);
      NativeArray<CurvePoint> subArray2 = this.Points.GetSubArray(index, this.Points.Length - 1);
      if (subArray1.Length != 0)
        NativeArray<CurvePoint>.Copy(subArray1, 0, nativeArray, 0, subArray1.Length);
      NativeArray<CurvePoint>.Copy(points, 0, nativeArray, index, points.Length);
      if (subArray2.Length != 0)
        NativeArray<CurvePoint>.Copy(subArray2, 0, nativeArray, index + points.Length, subArray2.Length);
      this.Points.CopyFrom(nativeArray);
      this.FireChange(ChangeTypeEnum.Points);
    }
  }

  private void FireFinalEvent()
  {
    bool flag = this.forceChangedEventMode == ForceChangedEventModeEnum.EditorAndRuntime;
    if (this.hasChanged == (byte) 0 && this.immediateChangeEvents == (byte) 1 && !flag || this.hasChanged == (byte) 0 && this.changed == (byte) 0 && !flag)
      return;
    if (this.changed == (byte) 1)
      this.FireChange(this.lastEventType, (object) true);
    else if (this.hasChanged == (byte) 1)
      this.FireChange(ChangeTypeEnum.CurveTransform);
    else
      this.FireChange(ChangeTypeEnum.Curve);
    this.hasChanged = this.changed = (byte) 0;
  }
}
