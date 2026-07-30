// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurve
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

public class BGLiCurve
{
  public SplineData mSplineData;
  public const float Version = 1.25f;
  public const float Epsilon = 1E-05f;
  public const float MinSnapDistance = 0.1f;
  public const float MaxSnapDistance = 100f;
  public const string MethodAddPoint = "AddPoint";
  public const string MethodDeletePoint = "Delete";
  public const string MethodSetPointsNames = "SetPointsNames";
  public const string MethodAddField = "AddField";
  public const string MethodDeleteField = "DeleteField";
  public const string MethodConvertPoints = "ConvertPoints";
  public const string EventClosed = "closed is changed";
  public const string EventSnapType = "snapType is changed";
  public const string EventSnapAxis = "snapAxis is changed";
  public const string EventSnapDistance = "snapDistance is changed";
  public const string EventSnapTrigger = "snapTriggerInteraction is changed";
  public const string EventSnapBackfaces = "snapToBackFaces is changed";
  public const string EventSnapLayerMask = "snapLayerMask is changed";
  public const string EventSnapMonitoring = "snapMonitoring is changed";
  public const string EventAddField = "add a field";
  public const string EventDeleteField = "delete a field";
  public const string EventFieldName = "field name is changed";
  public const string Event2D = "2d mode is changed";
  public const string EventForceUpdate = "force update is changed";
  public const string EventPointsMode = "points mode is changed";
  public const string EventClearAllPoints = "clear all points";
  public const string EventAddPoint = "add a point";
  public const string EventAddPoints = "add points";
  public const string EventDeletePoints = "delete points";
  public const string EventSwapPoints = "swap points";
  public const string EventReversePoints = "reverse points";
  public const string EventTransaction = "changes in transaction";
  public const string EventTransform = "transform is changed";
  public const string EventForcedUpdate = "forced update";
  public const string EventPointPosition = "point position is changed";
  public const string EventPointTransform = "point transform is changed";
  public const string EventPointControl = "point control is changed";
  public const string EventPointControlType = "point control type is changed";
  public const string EventPointField = "point field value is changed";
  private static readonly RaycastHit[] raycastHitArray = new RaycastHit[50];
  private static readonly BGLiCurvePoint[] pointArray = new BGLiCurvePoint[1];
  private static readonly List<BGLiCurvePoint> pointsList = new List<BGLiCurvePoint>();
  private static readonly List<int> pointsIndexesList = new List<int>();
  private Matrix4x4 mCurveMatrix;
  private bool hasChanged;
  private bool closed;
  private BGLiCurvePoint[] points = new BGLiCurvePoint[0];
  private BGLiCurvePointField[] fields = new BGLiCurvePointField[0];
  private BGLiCurve.SnapTypeEnum snapType;
  private BGLiCurve.SnapAxisEnum snapAxis = BGLiCurve.SnapAxisEnum.Y;
  private float snapDistance = 10f;
  private LayerMask snapLayerMask = -1;
  private QueryTriggerInteraction snapTriggerInteraction;
  private bool snapToBackFaces;
  private bool snapMonitoring;
  private BGLiCurve.EventModeEnum eventMode;
  private BGLiCurve.ForceChangedEventModeEnum forceChangedEventMode;
  private int transactionLevel;
  private List<BGLiCurveChangedArgs> changeList;
  private BGLiCurve.FieldsTree fieldsTree;
  private bool changed;
  private bool immediateChangeEvents;
  private BGLiCurve.EventModeEnum eventModeOld;
  private BGLiCurveChangedArgs.ChangeTypeEnum lastEventType;
  private string lastEventMessage;
  private List<int> pointsWithTransforms;

  public BGLiCurve(Transform transform) => this.mCurveMatrix = transform.localToWorldMatrix;

  public BGLiCurve(Matrix4x4 matrix) => this.mCurveMatrix = matrix;

  public BGLiCurve(Vector3 translate, Quaternion rotate, Vector3 scale)
  {
    this.mCurveMatrix = Matrix4x4.TRS(translate, rotate, scale);
  }

  public BGLiCurve()
  {
  }

  public void ReloadSpline(SplineData spline)
  {
    this.Clear();
    if (spline == null)
      return;
    foreach (BGCurvePoint mPoint in spline.mPoints)
      this.AddPoint(new BGLiCurvePoint(this, mPoint.PositionLocal, mPoint.ControlType, mPoint.ControlFirstLocal, mPoint.ControlSecondLocal));
    this.mSplineData = spline;
  }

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
    this.hasChanged = true;
  }

  public void TranslateWorldMatrix(Vector3 worldVector)
  {
    this.mCurveMatrix.m03 += worldVector.x;
    this.mCurveMatrix.m13 += worldVector.y;
    this.mCurveMatrix.m23 += worldVector.z;
    this.hasChanged = true;
  }

  public Vector3 forward => this.TransformVector(Vector3.forward);

  public Vector3 position => (Vector3) this.mCurveMatrix.GetColumn(3);

  public Matrix4x4 CurveMatrix
  {
    get => this.mCurveMatrix;
    set
    {
      this.mCurveMatrix = value;
      this.hasChanged = true;
    }
  }

  public event EventHandler<BGLiCurveChangedArgs> Changed;

  public event EventHandler<BGLiCurveChangedArgs.BeforeChange> BeforeChange;

  public BGLiCurvePoint[] Points => this.points;

  public int PointsCount => this.points.Length;

  public BGLiCurvePointField[] Fields => this.fields;

  public int FieldsCount => this.fields.Length;

  public bool Closed
  {
    get => this.closed;
    set
    {
      if (value == this.closed)
        return;
      this.FireBeforeChange("closed is changed");
      this.closed = value;
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Points, "closed is changed"));
    }
  }

  public BGLiCurve.SnapTypeEnum SnapType
  {
    get => this.snapType;
    set
    {
      if (this.snapType == value)
        return;
      this.FireBeforeChange("snapType is changed");
      this.snapType = value;
      if (this.snapType != BGLiCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapType is changed"));
    }
  }

  public BGLiCurve.SnapAxisEnum SnapAxis
  {
    get => this.snapAxis;
    set
    {
      if (this.snapAxis == value)
        return;
      this.FireBeforeChange("snapAxis is changed");
      this.snapAxis = value;
      if (this.snapType != BGLiCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapAxis is changed"));
    }
  }

  public float SnapDistance
  {
    get => this.snapDistance;
    set
    {
      if ((double) Math.Abs(this.snapDistance - value) < 9.9999997473787516E-06)
        return;
      this.FireBeforeChange("snapDistance is changed");
      this.snapDistance = Mathf.Clamp(value, 0.1f, 100f);
      if (this.snapType != BGLiCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapDistance is changed"));
    }
  }

  public QueryTriggerInteraction SnapTriggerInteraction
  {
    get => this.snapTriggerInteraction;
    set
    {
      if (this.snapTriggerInteraction == value)
        return;
      this.FireBeforeChange("snapTriggerInteraction is changed");
      this.snapTriggerInteraction = value;
      if (this.snapType != BGLiCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapTriggerInteraction is changed"));
    }
  }

  public bool SnapToBackFaces
  {
    get => this.snapToBackFaces;
    set
    {
      if (this.snapToBackFaces == value)
        return;
      this.FireBeforeChange("snapToBackFaces is changed");
      this.snapToBackFaces = value;
      if (this.snapType != BGLiCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapToBackFaces is changed"));
    }
  }

  public LayerMask SnapLayerMask
  {
    get => this.snapLayerMask;
    set
    {
      if ((int) this.snapLayerMask == (int) value)
        return;
      this.FireBeforeChange("snapLayerMask is changed");
      this.snapLayerMask = value;
      if (this.snapType != BGLiCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapLayerMask is changed"));
    }
  }

  public bool SnapMonitoring
  {
    get => this.snapMonitoring;
    set
    {
      if (this.snapMonitoring == value)
        return;
      this.FireBeforeChange("snapMonitoring is changed");
      this.snapMonitoring = value;
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Snap, "snapMonitoring is changed"));
    }
  }

  public BGLiCurve.ForceChangedEventModeEnum ForceChangedEventMode
  {
    get => this.forceChangedEventMode;
    set
    {
      if (this.forceChangedEventMode == value)
        return;
      this.FireBeforeChange("force update is changed");
      this.forceChangedEventMode = value;
      this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Curve, "force update is changed"));
    }
  }

  [Obsolete("It is not used anymore and should be removed")]
  public bool TraceChanges
  {
    get => this.Changed != null;
    set
    {
    }
  }

  public bool SupressEvents
  {
    get => this.eventMode == BGLiCurve.EventModeEnum.NoEvents;
    set
    {
      if (value && this.eventMode != BGLiCurve.EventModeEnum.NoEvents)
        this.eventModeOld = this.eventMode;
      this.eventMode = value ? BGLiCurve.EventModeEnum.NoEvents : this.eventModeOld;
    }
  }

  public bool UseEventsArgs { get; set; }

  public BGLiCurve.EventModeEnum EventMode
  {
    get => this.eventMode;
    set => this.eventMode = value;
  }

  public bool ImmediateChangeEvents
  {
    get => this.immediateChangeEvents;
    set => this.immediateChangeEvents = value;
  }

  private List<BGLiCurveChangedArgs> ChangeList
  {
    get => this.changeList ?? (this.changeList = new List<BGLiCurveChangedArgs>());
  }

  public BGLiCurvePoint CreatePointFromWorldPosition(
    Vector3 worldPos,
    BGCurvePoint.ControlTypeEnum controlType)
  {
    return new BGLiCurvePoint(this, worldPos, controlType, true);
  }

  public BGLiCurvePoint CreatePointFromWorldPosition(
    Vector3 worldPos,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 control1WorldPos,
    Vector3 control2WorldPos)
  {
    return new BGLiCurvePoint(this, worldPos, controlType, control1WorldPos, control2WorldPos, true);
  }

  public BGLiCurvePoint CreatePointFromLocalPosition(
    Vector3 localPos,
    BGCurvePoint.ControlTypeEnum controlType)
  {
    return new BGLiCurvePoint(this, localPos, controlType);
  }

  public BGLiCurvePoint CreatePointFromLocalPosition(
    Vector3 localPos,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 control1LocalPos,
    Vector3 control2LocalPos)
  {
    return new BGLiCurvePoint(this, localPos, controlType, control1LocalPos, control2LocalPos);
  }

  public void Clear()
  {
    if (this.PointsCount == 0)
      return;
    this.FireBeforeChange("clear all points");
    this.points = new BGLiCurvePoint[0];
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Points, "clear all points"));
  }

  public int IndexOf(BGLiCurvePoint point) => BGLiCurve.IndexOf<BGLiCurvePoint>(this.Points, point);

  public BGLiCurvePoint AddPoint(BGLiCurvePoint point)
  {
    return this.AddPoint(point, this.PointsCount, (Func<BGLiCurvePoint>) null);
  }

  public BGLiCurvePoint AddPoint(BGLiCurvePoint point, int index)
  {
    return this.AddPoint(point, index, (Func<BGLiCurvePoint>) null);
  }

  public void AddPoints(BGLiCurvePoint[] points)
  {
    this.AddPoints(points, this.PointsCount, false, (Func<BGLiCurvePoint>) null);
  }

  public void AddPoints(BGLiCurvePoint[] points, int index)
  {
    this.AddPoints(points, index, false, (Func<BGLiCurvePoint>) null);
  }

  public void Delete(BGLiCurvePoint point)
  {
    this.Delete(this.IndexOf(point), (Action<BGLiCurvePoint>) null);
  }

  public void Delete(int index) => this.Delete(index, (Action<BGLiCurvePoint>) null);

  public void Delete(BGLiCurvePoint[] points) => this.Delete(points, (Action<BGLiCurvePoint>) null);

  public void Swap(int index1, int index2)
  {
    if (index1 < 0 || index1 >= this.PointsCount || index2 < 0 || index2 >= this.PointsCount)
      throw new UnityException($"Unable to remove a point. Invalid indexes: {index1.ToString()}, {index2.ToString()}");
    this.FireBeforeChange("swap points");
    BGLiCurvePoint[] points = this.Points;
    BGLiCurvePoint bgLiCurvePoint1 = points[index1];
    BGLiCurvePoint bgLiCurvePoint2 = points[index2];
    int num = (UnityEngine.Object) bgLiCurvePoint1.PointTransform != (UnityEngine.Object) null ? 1 : ((UnityEngine.Object) bgLiCurvePoint2.PointTransform != (UnityEngine.Object) null ? 1 : 0);
    points[index2] = bgLiCurvePoint1;
    points[index1] = bgLiCurvePoint2;
    if (num != 0)
      this.CachePointsWithTransforms();
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Points, "swap points"));
  }

  public void Reverse()
  {
    int pointsCount = this.PointsCount;
    if (pointsCount < 2)
      return;
    this.FireBeforeChange("reverse points");
    BGLiCurvePoint[] points = this.Points;
    bool flag = this.FieldsCount > 0;
    int index1 = pointsCount >> 1;
    int num = pointsCount - 1;
    for (int index2 = 0; index2 < index1; ++index2)
    {
      BGLiCurvePoint point1 = points[index2];
      BGLiCurvePoint point2 = points[num - index2];
      Vector3 positionLocal = point2.PositionLocal;
      BGCurvePoint.ControlTypeEnum controlType = point2.ControlType;
      Vector3 controlFirstLocal = point2.ControlFirstLocal;
      Vector3 controlSecondLocal = point2.ControlSecondLocal;
      BGLiCurvePoint.FieldsValues fieldsValues = flag ? this.GetFieldsValues(point2) : (BGLiCurvePoint.FieldsValues) null;
      point2.PositionLocal = point1.PositionLocal;
      point2.ControlType = point1.ControlType;
      point2.ControlFirstLocal = point1.ControlSecondLocal;
      point2.ControlSecondLocal = point1.ControlFirstLocal;
      if (flag)
        this.SetFieldsValues(point2, this.GetFieldsValues(point1));
      point1.PositionLocal = positionLocal;
      point1.ControlType = controlType;
      point1.ControlFirstLocal = controlSecondLocal;
      point1.ControlSecondLocal = controlFirstLocal;
      if (flag)
        this.SetFieldsValues(point1, fieldsValues);
    }
    if (pointsCount % 2 != 0)
    {
      BGLiCurvePoint bgLiCurvePoint = points[index1];
      Vector3 controlFirstLocal = bgLiCurvePoint.ControlFirstLocal;
      bgLiCurvePoint.ControlFirstLocal = bgLiCurvePoint.ControlSecondLocal;
      bgLiCurvePoint.ControlSecondLocal = controlFirstLocal;
    }
    this.CachePointsWithTransforms();
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Points, "reverse points"));
  }

  public BGLiCurvePoint this[int i]
  {
    get => this.points[i];
    set => this.points[i] = value;
  }

  public BGLiCurvePointField AddField(string name, BGLiCurvePointField.TypeEnum type)
  {
    return this.AddField(name, type, (Func<BGLiCurvePointField>) null);
  }

  public void DeleteField(BGLiCurvePointField field)
  {
    this.DeleteField(field, (Action<BGLiCurvePointField>) null);
  }

  public int IndexOf(BGLiCurvePointField field)
  {
    return BGLiCurve.IndexOf<BGLiCurvePointField>(this.fields, field);
  }

  public BGLiCurvePointField GetField(string name)
  {
    for (int index = 0; index < this.fields.Length; ++index)
    {
      BGLiCurvePointField field = this.fields[index];
      if (string.Equals(field.FieldName, name))
        return field;
    }
    return (BGLiCurvePointField) null;
  }

  public bool HasField(string name)
  {
    if (this.FieldsCount == 0)
      return false;
    foreach (BGLiCurvePointField field in this.fields)
    {
      if (string.Equals(name, field.FieldName))
        return true;
    }
    return false;
  }

  public int IndexOfFieldValue(string name)
  {
    if (this.fieldsTree == null || !this.fieldsTree.Comply(this.fields))
      this.PrivateUpdateFieldsValuesIndexes();
    return this.fieldsTree.GetIndex(name);
  }

  public void PrivateUpdateFieldsValuesIndexes()
  {
    this.fieldsTree = this.fieldsTree ?? new BGLiCurve.FieldsTree();
    this.fieldsTree.Update(this.fields);
  }

  public virtual void Apply2D(BGLiCurvePoint point)
  {
    point.PositionLocal = point.PositionLocal;
    point.ControlFirstLocal = point.ControlFirstLocal;
    point.ControlSecondLocal = point.ControlSecondLocal;
  }

  public bool ApplySnapping()
  {
    if (this.snapType == BGLiCurve.SnapTypeEnum.Off)
      return false;
    BGLiCurvePoint[] points = this.Points;
    int length = points.Length;
    bool flag = false;
    for (int index = 0; index < length; ++index)
      flag |= this.ApplySnapping(points[index]);
    return flag;
  }

  public bool ApplySnapping(BGLiCurvePoint point)
  {
    if (this.snapType == BGLiCurve.SnapTypeEnum.Off)
      return false;
    Vector3 positionWorld = point.PositionWorld;
    int num = this.ApplySnapping(ref positionWorld) ? 1 : 0;
    if (num == 0)
      return num != 0;
    point.PositionWorld = positionWorld;
    return num != 0;
  }

  public bool ApplySnapping(ref Vector3 pos)
  {
    if (this.snapType == BGLiCurve.SnapTypeEnum.Off)
      return false;
    Vector3 direction;
    switch (this.snapAxis)
    {
      case BGLiCurve.SnapAxisEnum.X:
        direction = Vector3.right;
        break;
      case BGLiCurve.SnapAxisEnum.Y:
        direction = Vector3.up;
        break;
      default:
        direction = Vector3.forward;
        break;
    }
    Vector3 vector3 = new Vector3();
    float num1 = -1f;
    for (int index = 0; index < 2; ++index)
    {
      RaycastHit hitInfo;
      if (Physics.Raycast(new Ray(pos, index == 0 ? direction : -direction), out hitInfo, this.snapDistance, (int) this.snapLayerMask, this.snapTriggerInteraction) && ((double) num1 < 0.0 || (double) num1 > (double) hitInfo.distance))
      {
        num1 = hitInfo.distance;
        vector3 = hitInfo.point;
      }
    }
    if (this.snapToBackFaces)
    {
      for (int index1 = 0; index1 < 2; ++index1)
      {
        int num2 = Physics.RaycastNonAlloc(index1 == 0 ? new Ray(new Vector3(pos.x + direction.x * this.snapDistance, pos.y + direction.y * this.snapDistance, pos.z + direction.z * this.snapDistance), -direction) : new Ray(new Vector3(pos.x - direction.x * this.snapDistance, pos.y - direction.y * this.snapDistance, pos.z - direction.z * this.snapDistance), direction), BGLiCurve.raycastHitArray, this.snapDistance, (int) this.snapLayerMask, this.snapTriggerInteraction);
        if (num2 != 0)
        {
          for (int index2 = 0; index2 < num2; ++index2)
          {
            RaycastHit raycastHit = BGLiCurve.raycastHitArray[index2];
            float num3 = this.snapDistance - raycastHit.distance;
            if ((double) num1 < 0.0 || (double) num1 > (double) num3)
            {
              num1 = num3;
              vector3 = raycastHit.point;
            }
          }
        }
      }
    }
    if ((double) num1 < 0.0)
      return false;
    pos = vector3;
    return true;
  }

  private void SnapIt()
  {
    switch (this.snapType)
    {
      case BGLiCurve.SnapTypeEnum.Off:
        break;
      case BGLiCurve.SnapTypeEnum.Points:
        this.ApplySnapping();
        break;
      case BGLiCurve.SnapTypeEnum.Curve:
        if (this.ApplySnapping())
          break;
        if (this.immediateChangeEvents && this.forceChangedEventMode != BGLiCurve.ForceChangedEventModeEnum.EditorAndRuntime)
        {
          this.FireChange(this.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this, this.lastEventType, this.lastEventMessage) : (BGLiCurveChangedArgs) null, true);
          break;
        }
        this.changed = true;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public void Transaction(Action action)
  {
    this.FireBeforeChange("changes in transaction");
    ++this.transactionLevel;
    if (this.UseEventsArgs && this.transactionLevel == 1)
      this.ChangeList.Clear();
    try
    {
      action();
    }
    finally
    {
      --this.transactionLevel;
      if (this.transactionLevel == 0)
      {
        this.FireChange(this.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this, this.ChangeList.ToArray(), "changes in transaction") : (BGLiCurveChangedArgs) null);
        if (this.UseEventsArgs)
          this.ChangeList.Clear();
      }
    }
  }

  public int TransactionLevel => this.transactionLevel;

  protected internal static int IndexOf<T>(T[] array, T item) => Array.IndexOf<T>(array, item);

  public void FireBeforeChange(string operation)
  {
    if (this.eventMode == BGLiCurve.EventModeEnum.NoEvents || this.transactionLevel > 0 || this.BeforeChange == null)
      return;
    this.BeforeChange((object) this, this.UseEventsArgs ? BGLiCurveChangedArgs.BeforeChange.GetInstance(operation) : (BGLiCurveChangedArgs.BeforeChange) null);
  }

  public void FireChange(BGLiCurveChangedArgs change, bool ignoreEventsGrouping = false, object sender = null)
  {
    if (this.eventMode == BGLiCurve.EventModeEnum.NoEvents || this.Changed == null)
      return;
    if (this.transactionLevel > 0 || !this.immediateChangeEvents && !ignoreEventsGrouping)
    {
      this.changed = true;
      if (change != null)
      {
        this.lastEventType = change.ChangeType;
        this.lastEventMessage = change.Message;
      }
      if (!this.UseEventsArgs || this.ChangeList.Contains(change))
        return;
      this.ChangeList.Add((BGLiCurveChangedArgs) change.Clone());
    }
    else
      this.Changed(sender ?? (object) this, change);
  }

  public void Start() => this.CachePointsWithTransforms();

  public void Update()
  {
    if (Time.frameCount == 1)
      this.hasChanged = false;
    if (this.eventMode != BGLiCurve.EventModeEnum.Update)
      return;
    if (this.snapMonitoring && this.snapType != BGLiCurve.SnapTypeEnum.Off)
      this.SnapIt();
    if (this.Changed == null)
      return;
    this.FireFinalEvent();
  }

  public void LateUpdate()
  {
    if (this.eventMode != BGLiCurve.EventModeEnum.LateUpdate)
      return;
    if (this.snapMonitoring && this.snapType != BGLiCurve.SnapTypeEnum.Off)
      this.SnapIt();
    if (this.Changed == null)
      return;
    this.FireFinalEvent();
  }

  public Vector3 ToLocal(Vector3 worldPoint) => this.InverseTransformPoint(worldPoint);

  public Vector3 ToWorld(Vector3 localPoint) => this.TransformPoint(localPoint);

  public Vector3 ToLocalDirection(Vector3 direction) => this.InverseTransformDirection(direction);

  public Vector3 ToWorldDirection(Vector3 direction) => this.TransformDirection(direction);

  public void ForEach(BGLiCurve.IterationCallback iterationCallback)
  {
    for (int index = 0; index < this.PointsCount; ++index)
      iterationCallback(this.Points[index], index, this.PointsCount);
  }

  public static T[] Insert<T>(T[] oldArray, int index, T[] newElements)
  {
    T[] destinationArray = new T[oldArray.Length + newElements.Length];
    if (index > 0)
      Array.Copy((Array) oldArray, (Array) destinationArray, index);
    if (index < oldArray.Length)
      Array.Copy((Array) oldArray, index, (Array) destinationArray, index + newElements.Length, oldArray.Length - index);
    Array.Copy((Array) newElements, 0, (Array) destinationArray, index, newElements.Length);
    return destinationArray;
  }

  public static T[] Insert<T>(T[] oldArray, int index, T newElement)
  {
    T[] destinationArray = new T[oldArray.Length + 1];
    if (index > 0)
      Array.Copy((Array) oldArray, (Array) destinationArray, index);
    if (index < oldArray.Length)
      Array.Copy((Array) oldArray, index, (Array) destinationArray, index + 1, oldArray.Length - index);
    destinationArray[index] = newElement;
    return destinationArray;
  }

  public static T[] Remove<T>(T[] oldArray, int index)
  {
    T[] destinationArray = new T[oldArray.Length - 1];
    if (index > 0)
      Array.Copy((Array) oldArray, (Array) destinationArray, index);
    if (index < oldArray.Length - 1)
      Array.Copy((Array) oldArray, index + 1, (Array) destinationArray, index, oldArray.Length - 1 - index);
    return destinationArray;
  }

  public override string ToString()
  {
    int num = this.GetHashCode();
    string str1 = num.ToString();
    num = this.PointsCount;
    string str2 = num.ToString();
    return $"BGCurve [id={str1}], points={str2}";
  }

  public void PrivateTransformForPointAdded(int index)
  {
    if (index < 0 || this.PointsCount >= index)
      return;
    if (this.pointsWithTransforms == null)
      this.pointsWithTransforms = new List<int>();
    if (this.pointsWithTransforms.IndexOf(index) != -1)
      return;
    this.pointsWithTransforms.Add(index);
  }

  public void PrivateTransformForPointRemoved(int index)
  {
    if (this.pointsWithTransforms == null || this.pointsWithTransforms.IndexOf(index) == -1)
      return;
    this.pointsWithTransforms.Remove(index);
  }

  private BGLiCurvePoint AddPoint(BGLiCurvePoint point, int index, Func<BGLiCurvePoint> provider = null)
  {
    if (index < 0 || index > this.PointsCount)
      throw new UnityException("Unable to add a point. Invalid index: " + index.ToString());
    this.FireBeforeChange("add a point");
    this.points = BGLiCurve.Insert<BGLiCurvePoint>(this.points, index, point);
    BGLiCurvePoint point1 = point;
    if (this.FieldsCount > 0)
    {
      BGLiCurvePoint.FieldsValues fieldsValues = this.GetFieldsValues(point1);
      foreach (BGLiCurvePointField field in this.fields)
        BGLiCurvePoint.PrivateFieldAdded(field, fieldsValues);
    }
    if ((UnityEngine.Object) point.PointTransform != (UnityEngine.Object) null || this.pointsWithTransforms != null && this.pointsWithTransforms.Count > 0)
      this.CachePointsWithTransforms();
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Point, "add a point"));
    return point1;
  }

  private BGLiCurvePoint.FieldsValues GetFieldsValues(BGLiCurvePoint point)
  {
    return point.PrivateValuesForFields;
  }

  private void SetFieldsValues(BGLiCurvePoint point, BGLiCurvePoint.FieldsValues fieldsValues)
  {
    point.PrivateValuesForFields = fieldsValues;
  }

  private void AddPoints(
    BGLiCurvePoint[] points,
    int index,
    bool skipFieldsProcessing = false,
    Func<BGLiCurvePoint> provider = null)
  {
    if (points == null)
      return;
    int length = points.Length;
    if (length == 0)
      return;
    if (index < 0 || index > this.PointsCount)
      throw new UnityException("Unable to add points. Invalid index: " + index.ToString());
    this.FireBeforeChange("add points");
    bool flag = this.pointsWithTransforms != null && this.pointsWithTransforms.Count > 0;
    this.points = BGLiCurve.Insert<BGLiCurvePoint>(this.points, index, points);
    if (!flag)
    {
      for (int index1 = 0; index1 < length; ++index1)
      {
        if (!((UnityEngine.Object) points[index1].PointTransform == (UnityEngine.Object) null))
        {
          flag = true;
          break;
        }
      }
    }
    BGLiCurvePoint[] addedPoints = points;
    if (!skipFieldsProcessing && this.FieldsCount > 0)
      this.AddFields(addedPoints);
    if (flag)
      this.CachePointsWithTransforms();
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Points, "add points"));
  }

  private void Delete(int index, Action<BGLiCurvePoint> destroyer)
  {
    BGLiCurve.pointArray[0] = index >= 0 && index < this.PointsCount ? this.points[index] : throw new UnityException("Unable to remove a point. Invalid index: " + index.ToString());
    this.Delete(BGLiCurve.pointArray, destroyer);
  }

  private void Delete(BGLiCurvePoint[] pointsToDelete, Action<BGLiCurvePoint> destroyer)
  {
    if (pointsToDelete == null || pointsToDelete.Length == 0 || this.PointsCount == 0)
      return;
    BGLiCurve.pointsList.Clear();
    BGLiCurve.pointsIndexesList.Clear();
    BGLiCurvePoint[] points1 = this.Points;
    int length = pointsToDelete.Length;
    for (int index = 0; index < length; ++index)
    {
      int num = Array.IndexOf<BGLiCurvePoint>(points1, pointsToDelete[index]);
      if (num >= 0)
        BGLiCurve.pointsIndexesList.Add(num);
    }
    if (BGLiCurve.pointsIndexesList.Count == 0)
      return;
    this.FireBeforeChange("delete points");
    this.points = new BGLiCurvePoint[points1.Length - BGLiCurve.pointsIndexesList.Count];
    BGLiCurvePoint[] points2 = this.points;
    BGLiCurve.pointsIndexesList.Sort();
    int sourceIndex = 0;
    int count1 = BGLiCurve.pointsIndexesList.Count;
    for (int index = 0; index < count1; ++index)
    {
      int pointsIndexes = BGLiCurve.pointsIndexesList[index];
      if (pointsIndexes > sourceIndex)
        Array.Copy((Array) points1, sourceIndex, (Array) points2, sourceIndex - index, pointsIndexes - sourceIndex);
      sourceIndex = pointsIndexes + 1;
    }
    if (sourceIndex < points1.Length)
      Array.Copy((Array) points1, sourceIndex, (Array) points2, sourceIndex - count1, points1.Length - sourceIndex);
    if (BGLiCurve.pointsList.Count > 0)
    {
      int count2 = BGLiCurve.pointsList.Count;
      for (int index = 0; index < count2; ++index)
      {
        BGLiCurvePoint points3 = BGLiCurve.pointsList[index];
        if (destroyer != null)
          destroyer(points3);
      }
    }
    this.CachePointsWithTransforms();
    BGLiCurve.pointsList.Clear();
    BGLiCurve.pointsIndexesList.Clear();
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Points, "delete points"));
  }

  private void FireFinalEvent()
  {
    bool hasChanged = this.hasChanged;
    bool flag = this.forceChangedEventMode == BGLiCurve.ForceChangedEventModeEnum.EditorAndRuntime;
    if (!hasChanged && this.immediateChangeEvents && !flag)
      return;
    if (this.pointsWithTransforms != null)
    {
      int count = this.pointsWithTransforms.Count;
      if (count > 0)
      {
        BGLiCurvePoint[] points = this.Points;
        int length = points.Length;
        for (int index = 0; index < count; ++index)
        {
          int pointsWithTransform = this.pointsWithTransforms[index];
          if (pointsWithTransform < length)
          {
            Transform pointTransform = points[pointsWithTransform].PointTransform;
            if (!((UnityEngine.Object) pointTransform == (UnityEngine.Object) null) && pointTransform.hasChanged)
            {
              pointTransform.hasChanged = false;
              this.changed = true;
              this.lastEventType = BGLiCurveChangedArgs.ChangeTypeEnum.Points;
              this.lastEventMessage = "point position is changed";
            }
          }
        }
      }
    }
    if (!hasChanged && !this.changed && !flag)
      return;
    if (this.changed)
      this.FireChange(this.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this, this.lastEventType, this.lastEventMessage) : (BGLiCurveChangedArgs) null, true);
    else if (hasChanged)
      this.FireChange(this.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.CurveTransform, "transform is changed") : (BGLiCurveChangedArgs) null, true);
    else
      this.FireChange(this.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Curve, "forced update") : (BGLiCurveChangedArgs) null, true);
    this.hasChanged = this.changed = false;
  }

  private void AddFields(BGLiCurvePoint[] addedPoints)
  {
    foreach (BGLiCurvePoint addedPoint in addedPoints)
    {
      BGLiCurvePoint.FieldsValues fieldsValues = this.GetFieldsValues(addedPoint);
      foreach (BGLiCurvePointField field in this.fields)
        BGLiCurvePoint.PrivateFieldAdded(field, fieldsValues);
    }
  }

  private BGLiCurvePointField AddField(
    string name,
    BGLiCurvePointField.TypeEnum type,
    Func<BGLiCurvePointField> provider = null)
  {
    BGLiCurvePointField.CheckName(this, name, true);
    this.FireBeforeChange("add a field");
    BGLiCurvePointField liCurvePointField = new BGLiCurvePointField();
    liCurvePointField.Init(this, name, type);
    this.fields = BGLiCurve.Insert<BGLiCurvePointField>(this.fields, this.fields.Length, liCurvePointField);
    this.PrivateUpdateFieldsValuesIndexes();
    if (this.PointsCount > 0)
    {
      foreach (BGLiCurvePoint point in this.Points)
        BGLiCurvePoint.PrivateFieldAdded(liCurvePointField, this.GetFieldsValues(point));
    }
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Fields, "add a field"));
    return liCurvePointField;
  }

  private void DeleteField(BGLiCurvePointField field, Action<BGLiCurvePointField> destroyer = null)
  {
    int index = BGLiCurve.IndexOf<BGLiCurvePointField>(this.fields, field);
    if (index < 0 || index >= this.fields.Length)
      throw new UnityException("Unable to remove a fields. Invalid index: " + index.ToString());
    int indexOfField = this.IndexOfFieldValue(field.FieldName);
    this.FireBeforeChange("delete a field");
    this.fields = BGLiCurve.Remove<BGLiCurvePointField>(this.fields, index);
    this.PrivateUpdateFieldsValuesIndexes();
    if (this.PointsCount > 0)
    {
      foreach (BGLiCurvePoint point in this.Points)
        BGLiCurvePoint.PrivateFieldDeleted(field, indexOfField, this.GetFieldsValues(point));
    }
    this.FireChange(BGLiCurveChangedArgs.GetInstance(this, BGLiCurveChangedArgs.ChangeTypeEnum.Fields, "delete a field"));
  }

  private void CachePointsWithTransforms()
  {
    if (this.pointsWithTransforms != null)
      this.pointsWithTransforms.Clear();
    BGLiCurvePoint[] points = this.Points;
    int length = points.Length;
    for (int index = 0; index < length; ++index)
    {
      if ((UnityEngine.Object) points[index].PointTransform != (UnityEngine.Object) null)
      {
        if (this.pointsWithTransforms == null)
          this.pointsWithTransforms = new List<int>();
        this.pointsWithTransforms.Add(index);
      }
    }
  }

  public enum SnapTypeEnum
  {
    Off,
    Points,
    Curve,
  }

  public enum SnapAxisEnum
  {
    X,
    Y,
    Z,
  }

  public enum EventModeEnum
  {
    Update,
    LateUpdate,
    NoEvents,
  }

  public enum ForceChangedEventModeEnum
  {
    Off,
    EditorOnly,
    EditorAndRuntime,
  }

  public delegate void IterationCallback(BGLiCurvePoint point, int index, int count);

  private sealed class FieldsTree
  {
    private readonly Dictionary<string, int> fieldName2Index = new Dictionary<string, int>();

    public bool Comply(BGLiCurvePointField[] fields)
    {
      return fields != null ? this.fieldName2Index.Count == fields.Length : this.fieldName2Index.Count == 0;
    }

    public int GetIndex(string name)
    {
      int index;
      if (this.fieldName2Index.TryGetValue(name, out index))
        return index;
      throw new UnityException("Can not find a index of field " + name);
    }

    public void Update(BGLiCurvePointField[] fields)
    {
      this.fieldName2Index.Clear();
      int num1 = 0;
      int num2 = 0;
      int num3 = 0;
      int num4 = 0;
      int num5 = 0;
      int num6 = 0;
      int num7 = 0;
      int num8 = 0;
      int num9 = 0;
      int num10 = 0;
      int num11 = 0;
      int num12 = 0;
      int num13 = 0;
      int num14 = 0;
      foreach (BGLiCurvePointField field in fields)
      {
        int num15;
        switch (field.Type)
        {
          case BGLiCurvePointField.TypeEnum.Bool:
            num15 = num1++;
            break;
          case BGLiCurvePointField.TypeEnum.Int:
            num15 = num2++;
            break;
          case BGLiCurvePointField.TypeEnum.Float:
            num15 = num3++;
            break;
          case BGLiCurvePointField.TypeEnum.String:
            num15 = num7++;
            break;
          case BGLiCurvePointField.TypeEnum.Vector3:
            num15 = num4++;
            break;
          case BGLiCurvePointField.TypeEnum.Bounds:
            num15 = num5++;
            break;
          case BGLiCurvePointField.TypeEnum.Color:
            num15 = num6++;
            break;
          case BGLiCurvePointField.TypeEnum.Quaternion:
            num15 = num8++;
            break;
          case BGLiCurvePointField.TypeEnum.AnimationCurve:
            num15 = num9++;
            break;
          case BGLiCurvePointField.TypeEnum.GameObject:
            num15 = num10++;
            break;
          case BGLiCurvePointField.TypeEnum.Component:
            num15 = num11++;
            break;
          case BGLiCurvePointField.TypeEnum.BGCurve:
            num15 = num12++;
            break;
          case BGLiCurvePointField.TypeEnum.BGCurvePointComponent:
            num15 = num13++;
            break;
          case BGLiCurvePointField.TypeEnum.BGCurvePointGO:
            num15 = num14++;
            break;
          default:
            throw new UnityException("Unknown type " + field.Type.ToString());
        }
        this.fieldName2Index[field.FieldName] = num15;
      }
    }
  }
}
