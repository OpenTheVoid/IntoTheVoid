// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurveTRS
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using UnityEngine;
using UnityEngine.Jobs;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurveTRS
{
  private CursorChangeModeEnum cursorChangeMode;
  private float speed;
  private float acceleration;
  private byte useFixedUpdate;
  private OverflowControlEnum overflowControl;
  private byte moveObject;
  private byte rotateObject;
  private RotationInterpolationEnum rotationInterpolation;
  private float lerpSpeed;
  private float slerpSpeed;
  private Vector3 offsetAngle;
  private float distance;
  private byte scaleObject;
  private byte speedIsReversed;
  private CurveMath math;
  private TPS.RunTime.Curve.Curve curve;
  private int uid;
  private byte closed;
  public byte bInited;

  public void Init(TPS.RunTime.Curve.Curve curve, CurveMath math)
  {
    this.curve = curve;
    this.math = math;
    this.speed = 5f;
    this.acceleration = 10f;
    this.moveObject = (byte) 1;
    this.lerpSpeed = 5f;
    this.slerpSpeed = 5f;
    this.bInited = (byte) 1;
  }

  public void Init(
    TPS.RunTime.Curve.Curve curve,
    CurveMath math,
    float speed = 5f,
    float acceleration = 10f,
    byte moveObject = 1,
    float lerpSpeed = 5f,
    float slerpSpeed = 5f)
  {
    this.curve = curve;
    this.math = math;
    this.speed = speed;
    this.acceleration = acceleration;
    this.moveObject = moveObject;
    this.lerpSpeed = lerpSpeed;
    this.slerpSpeed = slerpSpeed;
    this.bInited = (byte) 1;
  }

  public void Dispose()
  {
    if (this.bInited != (byte) 1)
      return;
    if (this.curve.bInited == (byte) 1)
      this.curve.Dispose();
    if (this.math.bInited != (byte) 1)
      return;
    this.math.Dispose();
  }

  public byte SpeedIsReversed
  {
    get => this.speedIsReversed;
    set => this.speedIsReversed = value;
  }

  public CurveMath Math => this.math;

  public TPS.RunTime.Curve.Curve Curve => this.curve;

  public int UID => this.uid;

  public byte Closed
  {
    get => this.closed;
    set => this.closed = value;
  }

  public float Distance
  {
    get => this.distance;
    set => this.distance = this.Math.ClampDistance(value);
  }

  public float DistanceRatio
  {
    get
    {
      float distance = this.Math.GetDistance();
      return (double) distance != 0.0 ? Mathf.Clamp01(this.distance / distance) : 0.0f;
    }
    set => this.distance = this.Math.GetDistance() * Mathf.Clamp01(value);
  }

  public OverflowControlEnum OverflowControl
  {
    get => this.overflowControl;
    set => this.overflowControl = value;
  }

  public CursorChangeModeEnum CursorChangeMode
  {
    get => this.cursorChangeMode;
    set
    {
      if (this.cursorChangeMode == value)
        return;
      this.cursorChangeMode = value;
    }
  }

  public float Speed
  {
    get => this.speed;
    set => this.speed = value;
  }

  public float Acceleration
  {
    get => this.acceleration;
    set => this.acceleration = value;
  }

  public byte UseFixedUpdate
  {
    get => this.useFixedUpdate;
    set => this.useFixedUpdate = value;
  }

  public byte MoveObject
  {
    get => this.moveObject;
    set => this.moveObject = value;
  }

  public byte RotateObject
  {
    get => this.rotateObject;
    set => this.rotateObject = value;
  }

  public byte ScaleObject
  {
    get => this.scaleObject;
    set => this.scaleObject = value;
  }

  public Vector3 OffsetAngle
  {
    get => this.offsetAngle;
    set => this.offsetAngle = value;
  }

  public RotationInterpolationEnum RotationInterpolation
  {
    get => this.rotationInterpolation;
    set => this.rotationInterpolation = value;
  }

  public float LerpSpeed
  {
    get => this.lerpSpeed;
    set => this.lerpSpeed = value;
  }

  public float SlerpSpeed
  {
    get => this.slerpSpeed;
    set => this.slerpSpeed = value;
  }

  public void CreateCurve(
    Vector3 entityPosition,
    Vector3 targetPosition,
    int uid,
    BGCurvePoint[] points,
    byte moveObject,
    byte rotateObject,
    float speed,
    float rotateZ,
    float targetAnchor,
    float scaleXY)
  {
    TPS.RunTime.Curve.Curve curve = new TPS.RunTime.Curve.Curve();
    curve.Init();
    CurveMath math = new CurveMath();
    Config config = new Config();
    config.Reset();
    config.Fields = Fields.PositionAndTangent;
    math.Init(this.Curve, config);
    this.Init(curve, math);
    this.uid = uid;
    curve.CurveMatrix = Matrix4x4.identity;
    curve.SetWorldMatrixPosition(entityPosition);
    this.OverflowControl = OverflowControlEnum.KeepMomentum;
    this.MoveObject = moveObject;
    this.RotateObject = rotateObject;
    foreach (BGCurvePoint point1 in points)
    {
      CurvePoint point2 = new CurvePoint();
      point2.Init(curve, point1.PositionLocal, (ControlTypeEnum) point1.ControlType, point1.ControlFirstLocal, point1.ControlSecondLocal);
      curve.AddPoint(point2);
    }
    this.Speed = moveObject == (byte) 1 ? speed : 0.0f;
    Vector3 view = targetPosition - entityPosition;
    Quaternion identity = Quaternion.identity;
    identity.SetLookRotation(view);
    Quaternion quaternion = Quaternion.AngleAxis(rotateZ, curve.forward);
    curve.CurveMatrix = Matrix4x4.TRS(curve.position, identity * quaternion, Vector3.one);
    Vector3 vector3_1 = math.CalcPositionByDistanceRatio(targetAnchor) - curve.Points[0].PositionWorld;
    Vector3 vector3_2 = Vector3.one * (view.magnitude / vector3_1.magnitude);
    Vector3 s = (vector3_2 * scaleXY).WithZ(vector3_2.z);
    curve.CurveMatrix = Matrix4x4.TRS(curve.position, identity * quaternion, s);
  }

  public void Update(TransformAccess transfrom)
  {
    if (this.useFixedUpdate == (byte) 1 || this.closed == (byte) 1)
      return;
    this.Step(transfrom);
  }

  public void FixedUpdate(TransformAccess transfrom)
  {
    if (this.useFixedUpdate == (byte) 0 || this.closed == (byte) 1)
      return;
    this.Step(transfrom);
  }

  private void Step(TransformAccess transfrom)
  {
    if (this.cursorChangeMode == CursorChangeModeEnum.Constant && (double) System.Math.Abs(this.speed) < 9.9999997473787516E-06 && (double) System.Math.Abs(this.acceleration) < 9.9999997473787516E-06 || this.Curve.Points.Length < 2)
      return;
    int sectionIndex = -1;
    float num;
    switch (this.cursorChangeMode)
    {
      case CursorChangeModeEnum.Constant:
        num = this.speed * Time.deltaTime;
        break;
      case CursorChangeModeEnum.LinearField:
        sectionIndex = this.CalculateSectionIndex();
        num = this.Curve.Points[sectionIndex].SpeedField * Time.deltaTime;
        break;
      case CursorChangeModeEnum.LinearFieldInterpolate:
        CurvePoint fromPoint;
        CurvePoint toPoint;
        float ratio;
        this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
        num = Mathf.Lerp(fromPoint.SpeedField, toPoint.SpeedField, ratio) * Time.deltaTime;
        break;
      default:
        Debug.LogError((object) "Argument Out Of Range");
        return;
    }
    if (this.SpeedIsReversed == (byte) 1)
      num = -num;
    this.distance += num;
    if ((double) this.distance < 0.0)
    {
      switch (this.overflowControl)
      {
        case OverflowControlEnum.Cycle:
          this.distance = this.Math.GetDistance();
          break;
        case OverflowControlEnum.PingPong:
          this.SpeedIsReversed = (byte) ((uint) ~this.SpeedIsReversed & 1U);
          this.distance = 0.0f;
          break;
        case OverflowControlEnum.Stop:
          this.Speed = 0.0f;
          break;
        case OverflowControlEnum.KeepMomentum:
          break;
        default:
          Debug.LogError((object) "Argument Out Of Range");
          break;
      }
    }
    else
    {
      float distance = this.Math.GetDistance();
      if ((double) this.distance > (double) distance)
      {
        switch (this.overflowControl)
        {
          case OverflowControlEnum.Cycle:
            this.distance = 0.0f;
            break;
          case OverflowControlEnum.PingPong:
            this.SpeedIsReversed = (byte) ((uint) ~this.SpeedIsReversed & 1U);
            this.distance = distance;
            break;
          case OverflowControlEnum.Stop:
            this.Speed = 0.0f;
            break;
          case OverflowControlEnum.KeepMomentum:
            break;
          default:
            Debug.LogError((object) "Argument Out Of Range");
            break;
        }
      }
    }
    this.Trs(transfrom, sectionIndex);
    this.speed += this.acceleration * Time.deltaTime;
  }

  public void Trs(TransformAccess transform, int sectionIndex = -1)
  {
    if ((double) this.distance >= (double) this.Math.GetDistance())
    {
      transform.position += this.Math.CalcTangentByDistanceRatio(1f) * (this.speed * Time.deltaTime);
    }
    else
    {
      if (this.moveObject == (byte) 1)
        transform.position = this.Math.CalcPositionByDistance(this.distance);
      if (this.rotateObject == (byte) 1)
      {
        Quaternion quaternion = Quaternion.LookRotation(this.CalculateTangent(), Vector3.up);
        if ((double) quaternion.x != 0.0 || (double) quaternion.y != 0.0 || (double) quaternion.z != 0.0 || (double) quaternion.w != 0.0)
        {
          Quaternion b = quaternion * Quaternion.Euler(this.offsetAngle);
          switch (this.rotationInterpolation)
          {
            case RotationInterpolationEnum.None:
              transform.rotation = b;
              break;
            case RotationInterpolationEnum.Lerp:
              transform.rotation = Quaternion.Lerp(transform.rotation, b, this.lerpSpeed * Time.deltaTime);
              break;
            case RotationInterpolationEnum.Slerp:
              transform.rotation = Quaternion.Slerp(transform.rotation, b, this.slerpSpeed * Time.deltaTime);
              break;
            default:
              Debug.LogError((object) "Argument Out Of Range");
              break;
          }
        }
      }
      if (this.scaleObject != (byte) 1)
        return;
      transform.localScale = this.LerpScale(ref sectionIndex);
    }
  }

  public Vector3 CalculateTangent() => this.Math.CalcByDistance(Field.Tangent, this.distance);

  public Vector3 CalculatePosition() => this.Math.CalcByDistance(Field.Position, this.distance);

  public int CalculateSectionIndex() => this.Math.CalcSectionIndexByDistance(this.distance);

  private Vector3 LerpScale(ref int sectionIndex)
  {
    CurvePoint fromPoint;
    CurvePoint toPoint;
    float ratio;
    this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
    return Vector3.Lerp(fromPoint.ScaleField, toPoint.ScaleField, ratio);
  }

  private Quaternion LerpRotation(ref int sectionIndex)
  {
    CurvePoint fromPoint;
    CurvePoint toPoint;
    float ratio;
    this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
    return Quaternion.Lerp(fromPoint.RotationField, toPoint.RotationField, ratio);
  }

  private void FillInterpolationInfo(
    ref int sectionIndex,
    out CurvePoint fromPoint,
    out CurvePoint toPoint,
    out float ratio)
  {
    if (sectionIndex == -1)
      sectionIndex = this.CalculateSectionIndex();
    fromPoint = this.Curve.Points[sectionIndex];
    toPoint   = sectionIndex == this.Curve.Points.Length - 1 ? this.Curve.Points[0] : this.Curve.Points[sectionIndex + 1];
    SectionInfo sectionInfo = this.Math.CachedSectionInfos.ElementAt(sectionIndex);
    ratio = (float) (((double) this.Distance - (double) sectionInfo.DistanceFromStartToOrigin) / ((double) sectionInfo.DistanceFromEndToOrigin - (double) sectionInfo.DistanceFromStartToOrigin));
  }
}
