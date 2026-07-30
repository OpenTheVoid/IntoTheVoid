// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurve
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

[HelpURL("http://www.bansheegz.com/BGCurve/")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
[AddComponentMenu("BansheeGz/BGCurve/BGCurve")]
[Serializable]
public class BGCurve : MonoBehaviour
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
  private static readonly BGCurvePointI[] pointArray = new BGCurvePointI[1];
  private static readonly List<BGCurvePointI> pointsList = new List<BGCurvePointI>();
  private static readonly List<int> pointsIndexesList = new List<int>();
  [Tooltip("If curve is closed")]
  [SerializeField]
  private bool closed;
  [SerializeField]
  private BGCurvePoint[] points = new BGCurvePoint[0];
  [SerializeField]
  private BGCurvePointComponent[] pointsComponents = new BGCurvePointComponent[0];
  [SerializeField]
  private BGCurvePointField[] fields = new BGCurvePointField[0];
  [Tooltip("Snap type. A collider should exists for points to snap to.\r\n 1) Off - snaping is off\r\n 2) Points - only curve's points will be snapped.\r\n 3) Curve - both curve's points and split points will be snapped. With 'Curve' mode Base Math type gives better results, than Adaptive Math, cause snapping occurs after approximation.Also, 'Curve' mode can add a huge overhead if you are changing curve's points at runtime.")]
  [SerializeField]
  private BGCurve.SnapTypeEnum snapType;
  [Tooltip("Axis for snapping points")]
  [SerializeField]
  private BGCurve.SnapAxisEnum snapAxis = BGCurve.SnapAxisEnum.Y;
  [Tooltip("Snapping distance.")]
  [SerializeField]
  [Range(0.1f, 100f)]
  private float snapDistance = 10f;
  [Tooltip("Layer mask for snapping")]
  [SerializeField]
  private LayerMask snapLayerMask = -1;
  [Tooltip("Should snapping takes triggers into account")]
  [SerializeField]
  private QueryTriggerInteraction snapTriggerInteraction;
  [Tooltip("Should snapping takes backfaces of colliders into account")]
  [SerializeField]
  private bool snapToBackFaces;
  [Tooltip("Should curve monitor surrounding environment every frame. This is super costly in terms of performance (especially for Curve snap mode)")]
  [SerializeField]
  private bool snapMonitoring;
  [Tooltip("Event mode for runtime")]
  [SerializeField]
  private BGCurve.EventModeEnum eventMode;
  [Tooltip("Force firing of Changed event. This can be useful if you use Unity's Animation. Do not use it unless you really need it.")]
  [SerializeField]
  private BGCurve.ForceChangedEventModeEnum forceChangedEventMode;
  private int transactionLevel;
  private List<BGCurveChangedArgs> changeList;
  private BGCurve.FieldsTree fieldsTree;
  private bool changed;
  private bool immediateChangeEvents;
  private BGCurve.EventModeEnum eventModeOld;
  private BGCurveChangedArgs.ChangeTypeEnum lastEventType;
  private string lastEventMessage;
  private List<int> pointsWithTransforms;

  public void ReloadSpline(SplineData spline)
  {
    this.Clear();
    if (spline == null)
      return;
    foreach (BGCurvePoint mPoint in spline.mPoints)
      this.AddPoint(new BGCurvePoint(this, mPoint.PositionLocal, mPoint.ControlType, mPoint.ControlFirstLocal, mPoint.ControlSecondLocal));
    this.mSplineData = spline;
  }

  public event EventHandler<BGCurveChangedArgs> Changed;

  public event EventHandler<BGCurveChangedArgs.BeforeChange> BeforeChange;

  public BGCurvePointI[] Points => (BGCurvePointI[]) this.points;

  public int PointsCount => this.points.Length;

  public BGCurvePointField[] Fields => this.fields;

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
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Points, "closed is changed"));
    }
  }

  public BGCurve.SnapTypeEnum SnapType
  {
    get => this.snapType;
    set
    {
      if (this.snapType == value)
        return;
      this.FireBeforeChange("snapType is changed");
      this.snapType = value;
      if (this.snapType != BGCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapType is changed"));
    }
  }

  public BGCurve.SnapAxisEnum SnapAxis
  {
    get => this.snapAxis;
    set
    {
      if (this.snapAxis == value)
        return;
      this.FireBeforeChange("snapAxis is changed");
      this.snapAxis = value;
      if (this.snapType != BGCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapAxis is changed"));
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
      if (this.snapType != BGCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapDistance is changed"));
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
      if (this.snapType != BGCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapTriggerInteraction is changed"));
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
      if (this.snapType != BGCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapToBackFaces is changed"));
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
      if (this.snapType != BGCurve.SnapTypeEnum.Off)
        this.ApplySnapping();
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapLayerMask is changed"));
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
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Snap, "snapMonitoring is changed"));
    }
  }

  public BGCurve.ForceChangedEventModeEnum ForceChangedEventMode
  {
    get => this.forceChangedEventMode;
    set
    {
      if (this.forceChangedEventMode == value)
        return;
      this.FireBeforeChange("force update is changed");
      this.forceChangedEventMode = value;
      this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Curve, "force update is changed"));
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
    get => this.eventMode == BGCurve.EventModeEnum.NoEvents;
    set
    {
      if (value && this.eventMode != BGCurve.EventModeEnum.NoEvents)
        this.eventModeOld = this.eventMode;
      this.eventMode = value ? BGCurve.EventModeEnum.NoEvents : this.eventModeOld;
    }
  }

  public bool UseEventsArgs { get; set; }

  public BGCurve.EventModeEnum EventMode
  {
    get => this.eventMode;
    set => this.eventMode = value;
  }

  public bool ImmediateChangeEvents
  {
    get => this.immediateChangeEvents;
    set => this.immediateChangeEvents = value;
  }

  private List<BGCurveChangedArgs> ChangeList
  {
    get => this.changeList ?? (this.changeList = new List<BGCurveChangedArgs>());
  }

  public BGCurvePoint CreatePointFromWorldPosition(
    Vector3 worldPos,
    BGCurvePoint.ControlTypeEnum controlType)
  {
    return new BGCurvePoint(this, worldPos, controlType, true);
  }

  public BGCurvePoint CreatePointFromWorldPosition(
    Vector3 worldPos,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 control1WorldPos,
    Vector3 control2WorldPos)
  {
    return new BGCurvePoint(this, worldPos, controlType, control1WorldPos, control2WorldPos, true);
  }

  public BGCurvePoint CreatePointFromLocalPosition(
    Vector3 localPos,
    BGCurvePoint.ControlTypeEnum controlType)
  {
    return new BGCurvePoint(this, localPos, controlType);
  }

  public BGCurvePoint CreatePointFromLocalPosition(
    Vector3 localPos,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 control1LocalPos,
    Vector3 control2LocalPos)
  {
    return new BGCurvePoint(this, localPos, controlType, control1LocalPos, control2LocalPos);
  }

  public void Clear()
  {
    if (this.PointsCount == 0)
      return;
    this.FireBeforeChange("clear all points");
    this.points = new BGCurvePoint[0];
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Points, "clear all points"));
  }

  public int IndexOf(BGCurvePointI point) => BGCurve.IndexOf<BGCurvePointI>(this.Points, point);

  public BGCurvePointI AddPoint(BGCurvePoint point)
  {
    return this.AddPoint(point, this.PointsCount, (Func<BGCurvePointI>) null);
  }

  public BGCurvePointI AddPoint(BGCurvePoint point, int index)
  {
    return this.AddPoint(point, index, (Func<BGCurvePointI>) null);
  }

  public void AddPoints(BGCurvePoint[] points)
  {
    this.AddPoints(points, this.PointsCount, false, (Func<BGCurvePointI>) null);
  }

  public void AddPoints(BGCurvePoint[] points, int index)
  {
    this.AddPoints(points, index, false, (Func<BGCurvePointI>) null);
  }

  public void Delete(BGCurvePointI point)
  {
    this.Delete(this.IndexOf(point), (Action<BGCurvePointI>) null);
  }

  public void Delete(int index) => this.Delete(index, (Action<BGCurvePointI>) null);

  public void Delete(BGCurvePointI[] points) => this.Delete(points, (Action<BGCurvePointI>) null);

  public void Swap(int index1, int index2)
  {
    if (index1 < 0 || index1 >= this.PointsCount || index2 < 0 || index2 >= this.PointsCount)
      throw new UnityException($"Unable to remove a point. Invalid indexes: {index1.ToString()}, {index2.ToString()}");
    this.FireBeforeChange("swap points");
    BGCurvePointI[] points = this.Points;
    BGCurvePointI bgCurvePointI1 = points[index1];
    BGCurvePointI bgCurvePointI2 = points[index2];
    int num = (UnityEngine.Object) bgCurvePointI1.PointTransform != (UnityEngine.Object) null ? 1 : ((UnityEngine.Object) bgCurvePointI2.PointTransform != (UnityEngine.Object) null ? 1 : 0);
    points[index2] = bgCurvePointI1;
    points[index1] = bgCurvePointI2;
    if (num != 0)
      this.CachePointsWithTransforms();
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Points, "swap points"));
  }

  public void Reverse()
  {
    int pointsCount = this.PointsCount;
    if (pointsCount < 2)
      return;
    this.FireBeforeChange("reverse points");
    BGCurvePointI[] points = this.Points;
    bool flag = this.FieldsCount > 0;
    int index1 = pointsCount >> 1;
    int num = pointsCount - 1;
    for (int index2 = 0; index2 < index1; ++index2)
    {
      BGCurvePointI point1 = points[index2];
      BGCurvePointI point2 = points[num - index2];
      Vector3 positionLocal = point2.PositionLocal;
      BGCurvePoint.ControlTypeEnum controlType = point2.ControlType;
      Vector3 controlFirstLocal = point2.ControlFirstLocal;
      Vector3 controlSecondLocal = point2.ControlSecondLocal;
      BGCurvePoint.FieldsValues fieldsValues = flag ? this.GetFieldsValues(point2) : (BGCurvePoint.FieldsValues) null;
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
      BGCurvePointI bgCurvePointI = points[index1];
      Vector3 controlFirstLocal = bgCurvePointI.ControlFirstLocal;
      bgCurvePointI.ControlFirstLocal = bgCurvePointI.ControlSecondLocal;
      bgCurvePointI.ControlSecondLocal = controlFirstLocal;
    }
    this.CachePointsWithTransforms();
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Points, "reverse points"));
  }

  public BGCurvePointI this[int i]
  {
    get => (BGCurvePointI) this.points[i];
    set => this.points[i] = (BGCurvePoint) value;
  }

  public BGCurvePointField AddField(string name, BGCurvePointField.TypeEnum type)
  {
    return this.AddField(name, type, (Func<BGCurvePointField>) null);
  }

  public void DeleteField(BGCurvePointField field)
  {
    this.DeleteField(field, (Action<BGCurvePointField>) null);
  }

  public int IndexOf(BGCurvePointField field)
  {
    return BGCurve.IndexOf<BGCurvePointField>(this.fields, field);
  }

  public BGCurvePointField GetField(string name)
  {
    for (int index = 0; index < this.fields.Length; ++index)
    {
      BGCurvePointField field = this.fields[index];
      if (string.Equals(field.FieldName, name))
        return field;
    }
    return (BGCurvePointField) null;
  }

  public bool HasField(string name)
  {
    if (this.FieldsCount == 0)
      return false;
    foreach (BGCurvePointField field in this.fields)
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
    this.fieldsTree = this.fieldsTree ?? new BGCurve.FieldsTree();
    this.fieldsTree.Update(this.fields);
  }

  public virtual void Apply2D(BGCurvePointI point)
  {
    point.PositionLocal = point.PositionLocal;
    point.ControlFirstLocal = point.ControlFirstLocal;
    point.ControlSecondLocal = point.ControlSecondLocal;
  }

  public bool ApplySnapping()
  {
    if (this.snapType == BGCurve.SnapTypeEnum.Off)
      return false;
    BGCurvePointI[] points = this.Points;
    int length = points.Length;
    bool flag = false;
    for (int index = 0; index < length; ++index)
      flag |= this.ApplySnapping(points[index]);
    return flag;
  }

  public bool ApplySnapping(BGCurvePointI point)
  {
    if (this.snapType == BGCurve.SnapTypeEnum.Off)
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
    if (this.snapType == BGCurve.SnapTypeEnum.Off)
      return false;
    Vector3 direction;
    switch (this.snapAxis)
    {
      case BGCurve.SnapAxisEnum.X:
        direction = Vector3.right;
        break;
      case BGCurve.SnapAxisEnum.Y:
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
        int num2 = Physics.RaycastNonAlloc(index1 == 0 ? new Ray(new Vector3(pos.x + direction.x * this.snapDistance, pos.y + direction.y * this.snapDistance, pos.z + direction.z * this.snapDistance), -direction) : new Ray(new Vector3(pos.x - direction.x * this.snapDistance, pos.y - direction.y * this.snapDistance, pos.z - direction.z * this.snapDistance), direction), BGCurve.raycastHitArray, this.snapDistance, (int) this.snapLayerMask, this.snapTriggerInteraction);
        if (num2 != 0)
        {
          for (int index2 = 0; index2 < num2; ++index2)
          {
            RaycastHit raycastHit = BGCurve.raycastHitArray[index2];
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
      case BGCurve.SnapTypeEnum.Off:
        break;
      case BGCurve.SnapTypeEnum.Points:
        this.ApplySnapping();
        break;
      case BGCurve.SnapTypeEnum.Curve:
        if (this.ApplySnapping())
          break;
        if (this.immediateChangeEvents && this.forceChangedEventMode != BGCurve.ForceChangedEventModeEnum.EditorAndRuntime)
        {
          this.FireChange(this.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this, this.lastEventType, this.lastEventMessage) : (BGCurveChangedArgs) null, true);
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
        this.FireChange(this.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this, this.ChangeList.ToArray(), "changes in transaction") : (BGCurveChangedArgs) null);
        if (this.UseEventsArgs)
          this.ChangeList.Clear();
      }
    }
  }

  public int TransactionLevel => this.transactionLevel;

  protected internal static int IndexOf<T>(T[] array, T item) => Array.IndexOf<T>(array, item);

  public void FireBeforeChange(string operation)
  {
    if (this.eventMode == BGCurve.EventModeEnum.NoEvents || this.transactionLevel > 0 || this.BeforeChange == null)
      return;
    this.BeforeChange((object) this, this.UseEventsArgs ? BGCurveChangedArgs.BeforeChange.GetInstance(operation) : (BGCurveChangedArgs.BeforeChange) null);
  }

  public void FireChange(BGCurveChangedArgs change, bool ignoreEventsGrouping = false, object sender = null)
  {
    if (this.eventMode == BGCurve.EventModeEnum.NoEvents || this.Changed == null)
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
      this.ChangeList.Add((BGCurveChangedArgs) change.Clone());
    }
    else
      this.Changed(sender ?? (object) this, change);
  }

  public void Start() => this.CachePointsWithTransforms();

  protected void Update()
  {
    if (Time.frameCount == 1)
      this.transform.hasChanged = false;
    if (this.eventMode != BGCurve.EventModeEnum.Update)
      return;
    if (this.snapMonitoring && this.snapType != BGCurve.SnapTypeEnum.Off)
      this.SnapIt();
    if (this.Changed == null)
      return;
    this.FireFinalEvent();
  }

  protected void LateUpdate()
  {
    if (this.eventMode != BGCurve.EventModeEnum.LateUpdate)
      return;
    if (this.snapMonitoring && this.snapType != BGCurve.SnapTypeEnum.Off)
      this.SnapIt();
    if (this.Changed == null)
      return;
    this.FireFinalEvent();
  }

  public Vector3 ToLocal(Vector3 worldPoint) => this.transform.InverseTransformPoint(worldPoint);

  public Vector3 ToWorld(Vector3 localPoint) => this.transform.TransformPoint(localPoint);

  public Vector3 ToLocalDirection(Vector3 direction)
  {
    return this.transform.InverseTransformDirection(direction);
  }

  public Vector3 ToWorldDirection(Vector3 direction)
  {
    return this.transform.TransformDirection(direction);
  }

  public void ForEach(BGCurve.IterationCallback iterationCallback)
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
    int num = this.GetInstanceID();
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

  private BGCurvePointI AddPoint(BGCurvePoint point, int index, Func<BGCurvePointI> provider = null)
  {
    if (index < 0 || index > this.PointsCount)
      throw new UnityException("Unable to add a point. Invalid index: " + index.ToString());
    this.FireBeforeChange("add a point");
    this.points = BGCurve.Insert<BGCurvePoint>(this.points, index, point);
    BGCurvePointI point1 = (BGCurvePointI) point;
    if (this.FieldsCount > 0)
    {
      BGCurvePoint.FieldsValues fieldsValues = this.GetFieldsValues(point1);
      foreach (BGCurvePointField field in this.fields)
        BGCurvePoint.PrivateFieldAdded(field, fieldsValues);
    }
    if ((UnityEngine.Object) point.PointTransform != (UnityEngine.Object) null || this.pointsWithTransforms != null && this.pointsWithTransforms.Count > 0)
      this.CachePointsWithTransforms();
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Point, "add a point"));
    return point1;
  }

  private BGCurvePoint.FieldsValues GetFieldsValues(BGCurvePointI point)
  {
    return ((BGCurvePoint) point).PrivateValuesForFields;
  }

  private void SetFieldsValues(BGCurvePointI point, BGCurvePoint.FieldsValues fieldsValues)
  {
    ((BGCurvePoint) point).PrivateValuesForFields = fieldsValues;
  }

  private void AddPoints(
    BGCurvePoint[] points,
    int index,
    bool skipFieldsProcessing = false,
    Func<BGCurvePointI> provider = null)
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
    this.points = BGCurve.Insert<BGCurvePoint>(this.points, index, points);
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
    BGCurvePointI[] addedPoints = (BGCurvePointI[]) points;
    if (!skipFieldsProcessing && this.FieldsCount > 0)
      this.AddFields(addedPoints);
    if (flag)
      this.CachePointsWithTransforms();
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Points, "add points"));
  }

  private void Delete(int index, Action<BGCurvePointI> destroyer)
  {
    BGCurve.pointArray[0] = index >= 0 && index < this.PointsCount ? (BGCurvePointI) this.points[index] : throw new UnityException("Unable to remove a point. Invalid index: " + index.ToString());
    this.Delete(BGCurve.pointArray, destroyer);
  }

  private void Delete(BGCurvePointI[] pointsToDelete, Action<BGCurvePointI> destroyer)
  {
    if (pointsToDelete == null || pointsToDelete.Length == 0 || this.PointsCount == 0)
      return;
    BGCurve.pointsList.Clear();
    BGCurve.pointsIndexesList.Clear();
    BGCurvePointI[] points1 = this.Points;
    int length = pointsToDelete.Length;
    for (int index = 0; index < length; ++index)
    {
      int num = Array.IndexOf<BGCurvePointI>(points1, pointsToDelete[index]);
      if (num >= 0)
        BGCurve.pointsIndexesList.Add(num);
    }
    if (BGCurve.pointsIndexesList.Count == 0)
      return;
    this.FireBeforeChange("delete points");
    this.points = new BGCurvePoint[points1.Length - BGCurve.pointsIndexesList.Count];
    BGCurvePointI[] points2 = (BGCurvePointI[]) this.points;
    BGCurve.pointsIndexesList.Sort();
    int sourceIndex = 0;
    int count1 = BGCurve.pointsIndexesList.Count;
    for (int index = 0; index < count1; ++index)
    {
      int pointsIndexes = BGCurve.pointsIndexesList[index];
      if (pointsIndexes > sourceIndex)
        Array.Copy((Array) points1, sourceIndex, (Array) points2, sourceIndex - index, pointsIndexes - sourceIndex);
      sourceIndex = pointsIndexes + 1;
    }
    if (sourceIndex < points1.Length)
      Array.Copy((Array) points1, sourceIndex, (Array) points2, sourceIndex - count1, points1.Length - sourceIndex);
    if (BGCurve.pointsList.Count > 0)
    {
      int count2 = BGCurve.pointsList.Count;
      for (int index = 0; index < count2; ++index)
      {
        BGCurvePointI points3 = BGCurve.pointsList[index];
        if (destroyer != null)
          destroyer(points3);
      }
    }
    this.CachePointsWithTransforms();
    BGCurve.pointsList.Clear();
    BGCurve.pointsIndexesList.Clear();
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Points, "delete points"));
  }

  private void FireFinalEvent()
  {
    bool hasChanged = this.transform.hasChanged;
    bool flag = this.forceChangedEventMode == BGCurve.ForceChangedEventModeEnum.EditorAndRuntime;
    if (!hasChanged && this.immediateChangeEvents && !flag)
      return;
    if (this.pointsWithTransforms != null)
    {
      int count = this.pointsWithTransforms.Count;
      if (count > 0)
      {
        BGCurvePointI[] points = this.Points;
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
              this.lastEventType = BGCurveChangedArgs.ChangeTypeEnum.Points;
              this.lastEventMessage = "point position is changed";
            }
          }
        }
      }
    }
    if (!hasChanged && !this.changed && !flag)
      return;
    if (this.changed)
      this.FireChange(this.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this, this.lastEventType, this.lastEventMessage) : (BGCurveChangedArgs) null, true);
    else if (hasChanged)
      this.FireChange(this.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.CurveTransform, "transform is changed") : (BGCurveChangedArgs) null, true);
    else
      this.FireChange(this.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Curve, "forced update") : (BGCurveChangedArgs) null, true);
    this.transform.hasChanged = this.changed = false;
  }

  private void AddFields(BGCurvePointI[] addedPoints)
  {
    foreach (BGCurvePointI addedPoint in addedPoints)
    {
      BGCurvePoint.FieldsValues fieldsValues = this.GetFieldsValues(addedPoint);
      foreach (BGCurvePointField field in this.fields)
        BGCurvePoint.PrivateFieldAdded(field, fieldsValues);
    }
  }

  private BGCurvePointField AddField(
    string name,
    BGCurvePointField.TypeEnum type,
    Func<BGCurvePointField> provider = null)
  {
    BGCurvePointField.CheckName(this, name, true);
    this.FireBeforeChange("add a field");
    BGCurvePointField bgCurvePointField = provider == null ? this.gameObject.AddComponent<BGCurvePointField>() : provider();
    bgCurvePointField.hideFlags = HideFlags.HideInInspector;
    bgCurvePointField.Init(this, name, type);
    this.fields = BGCurve.Insert<BGCurvePointField>(this.fields, this.fields.Length, bgCurvePointField);
    this.PrivateUpdateFieldsValuesIndexes();
    if (this.PointsCount > 0)
    {
      foreach (BGCurvePointI point in this.Points)
        BGCurvePoint.PrivateFieldAdded(bgCurvePointField, this.GetFieldsValues(point));
    }
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Fields, "add a field"));
    return bgCurvePointField;
  }

  private void DeleteField(BGCurvePointField field, Action<BGCurvePointField> destroyer = null)
  {
    int index = BGCurve.IndexOf<BGCurvePointField>(this.fields, field);
    if (index < 0 || index >= this.fields.Length)
      throw new UnityException("Unable to remove a fields. Invalid index: " + index.ToString());
    int indexOfField = this.IndexOfFieldValue(field.FieldName);
    this.FireBeforeChange("delete a field");
    this.fields = BGCurve.Remove<BGCurvePointField>(this.fields, index);
    this.PrivateUpdateFieldsValuesIndexes();
    if (this.PointsCount > 0)
    {
      foreach (BGCurvePointI point in this.Points)
        BGCurvePoint.PrivateFieldDeleted(field, indexOfField, this.GetFieldsValues(point));
    }
    if (destroyer == null)
      BGCurve.DestroyIt((UnityEngine.Object) field);
    else
      destroyer(field);
    this.FireChange(BGCurveChangedArgs.GetInstance(this, BGCurveChangedArgs.ChangeTypeEnum.Fields, "delete a field"));
  }

  private void CachePointsWithTransforms()
  {
    if (this.pointsWithTransforms != null)
      this.pointsWithTransforms.Clear();
    BGCurvePointI[] points = this.Points;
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

  public static void DestroyIt(UnityEngine.Object obj)
  {
    if (Application.isEditor)
      UnityEngine.Object.DestroyImmediate(obj);
    else
      UnityEngine.Object.Destroy(obj);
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

  public delegate void IterationCallback(BGCurvePointI point, int index, int count);

  private sealed class FieldsTree
  {
    private readonly Dictionary<string, int> fieldName2Index = new Dictionary<string, int>();

    public bool Comply(BGCurvePointField[] fields)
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

    public void Update(BGCurvePointField[] fields)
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
      foreach (BGCurvePointField field in fields)
      {
        int num15;
        switch (field.Type)
        {
          case BGCurvePointField.TypeEnum.Bool:
            num15 = num1++;
            break;
          case BGCurvePointField.TypeEnum.Int:
            num15 = num2++;
            break;
          case BGCurvePointField.TypeEnum.Float:
            num15 = num3++;
            break;
          case BGCurvePointField.TypeEnum.String:
            num15 = num7++;
            break;
          case BGCurvePointField.TypeEnum.Vector3:
            num15 = num4++;
            break;
          case BGCurvePointField.TypeEnum.Bounds:
            num15 = num5++;
            break;
          case BGCurvePointField.TypeEnum.Color:
            num15 = num6++;
            break;
          case BGCurvePointField.TypeEnum.Quaternion:
            num15 = num8++;
            break;
          case BGCurvePointField.TypeEnum.AnimationCurve:
            num15 = num9++;
            break;
          case BGCurvePointField.TypeEnum.GameObject:
            num15 = num10++;
            break;
          case BGCurvePointField.TypeEnum.Component:
            num15 = num11++;
            break;
          case BGCurvePointField.TypeEnum.BGCurve:
            num15 = num12++;
            break;
          case BGCurvePointField.TypeEnum.BGCurvePointComponent:
            num15 = num13++;
            break;
          case BGCurvePointField.TypeEnum.BGCurvePointGO:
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
