// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurveTRS
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

[Serializable]
public class BGLiCurveTRS : BGLiCurveEvent
{
  private Transform objectToManipulate;
  private BGLiCurveTRS.CursorChangeModeEnum cursorChangeMode;
  private float speed = 5f;
  private float acceleration = 10f;
  private AnimationCurve accelerationCurve = AnimationCurve.Constant(0.0f, 1f, 0.0f);
  private BGLiCurvePointField speedField;
  private bool useFixedUpdate;
  private BGLiCurveTRS.OverflowControlEnum overflowControl;
  private bool moveObject = true;
  private bool rotateObject;
  private BGLiCurveTRS.RotationInterpolationEnum rotationInterpolation;
  private float lerpSpeed = 5f;
  private float slerpSpeed = 5f;
  private Vector3 offsetAngle;
  private BGLiCurvePointField rotationField;
  private float distance;
  private bool scaleObject;
  private BGLiCurvePointField scaleField;
  private BGLiCurveMath math;
  private BGLiCurve curve;

  public BGLiCurveTRS(BGLiCurve curve, BGLiCurveMath math)
  {
    this.curve = curve;
    this.math = math;
  }

  public bool SpeedIsReversed { get; set; }

  public BGLiCurveMath Math => this.math;

  public BGLiCurve Curve => this.curve;

  public float Distance
  {
    get => this.distance;
    set
    {
      this.distance = this.Math.ClampDistance(value);
      this.FireChangedParams();
    }
  }

  public float DistanceRatio
  {
    get
    {
      float distance = this.Math.GetDistance();
      return (double) distance != 0.0 ? Mathf.Clamp01(this.distance / distance) : 0.0f;
    }
    set
    {
      this.distance = this.Math.GetDistance() * Mathf.Clamp01(value);
      this.FireChangedParams();
    }
  }

  public string Error
  {
    get
    {
      if ((UnityEngine.Object) this.objectToManipulate == (UnityEngine.Object) null)
        return "Object To Manipulate is not set.";
      switch (this.cursorChangeMode)
      {
        case BGLiCurveTRS.CursorChangeModeEnum.LinearField:
        case BGLiCurveTRS.CursorChangeModeEnum.LinearFieldInterpolate:
          if (this.speedField == null)
            return "Speed field is not set.";
          if (this.speedField.Type != BGLiCurvePointField.TypeEnum.Float)
            return "Speed field should have float type.";
          break;
      }
      if (this.rotateObject)
      {
        BGLiCurveMath math = this.Math;
        if (math == null || !math.IsCalculated(BGLiCurveBaseMath.Field.Tangent))
          return "Math does not calculate tangents.";
        if (this.rotationField != null && this.rotationField.Type != BGLiCurvePointField.TypeEnum.Quaternion)
          return "Rotate field should have Quaternion type.";
      }
      if (this.scaleObject)
      {
        if (this.scaleField == null)
          return "Scale field is not set.";
        if (this.scaleField.Type != BGLiCurvePointField.TypeEnum.Vector3)
          return "Scale field should have Vector3 type.";
      }
      return (string) null;
    }
  }

  public BGLiCurveTRS.OverflowControlEnum OverflowControl
  {
    get => this.overflowControl;
    set => this.ParamChanged<BGLiCurveTRS.OverflowControlEnum>(ref this.overflowControl, value);
  }

  public BGLiCurveTRS.CursorChangeModeEnum CursorChangeMode
  {
    get => this.cursorChangeMode;
    set
    {
      if (this.cursorChangeMode == value)
        return;
      this.cursorChangeMode = value;
      this.FireChangedParams();
    }
  }

  public float Speed
  {
    get => this.speed;
    set => this.ParamChanged<float>(ref this.speed, value);
  }

  public AnimationCurve AccelerationCurve
  {
    get => this.accelerationCurve;
    set => this.accelerationCurve = value;
  }

  public float Acceleration
  {
    get => this.acceleration;
    set => this.acceleration = value;
  }

  public BGLiCurvePointField SpeedField
  {
    get => this.speedField;
    set => this.ParamChanged<BGLiCurvePointField>(ref this.speedField, value);
  }

  public Transform ObjectToManipulate
  {
    get => this.objectToManipulate;
    set => this.ParamChanged<Transform>(ref this.objectToManipulate, value);
  }

  public bool UseFixedUpdate
  {
    get => this.useFixedUpdate;
    set => this.ParamChanged<bool>(ref this.useFixedUpdate, value);
  }

  public bool MoveObject
  {
    get => this.moveObject;
    set => this.ParamChanged<bool>(ref this.moveObject, value);
  }

  public bool RotateObject
  {
    get => this.rotateObject;
    set => this.ParamChanged<bool>(ref this.rotateObject, value);
  }

  public bool ScaleObject
  {
    get => this.scaleObject;
    set => this.ParamChanged<bool>(ref this.scaleObject, value);
  }

  public Vector3 OffsetAngle
  {
    get => this.offsetAngle;
    set => this.ParamChanged<Vector3>(ref this.offsetAngle, value);
  }

  public BGLiCurveTRS.RotationInterpolationEnum RotationInterpolation
  {
    get => this.rotationInterpolation;
    set
    {
      this.ParamChanged<BGLiCurveTRS.RotationInterpolationEnum>(ref this.rotationInterpolation, value);
    }
  }

  public float LerpSpeed
  {
    get => this.lerpSpeed;
    set => this.ParamChanged<float>(ref this.lerpSpeed, value);
  }

  public float SlerpSpeed
  {
    get => this.slerpSpeed;
    set => this.ParamChanged<float>(ref this.slerpSpeed, value);
  }

  public BGLiCurvePointField RotationField
  {
    get => this.rotationField;
    set => this.ParamChanged<BGLiCurvePointField>(ref this.rotationField, value);
  }

  public BGLiCurvePointField ScaleField
  {
    get => this.scaleField;
    set => this.ParamChanged<BGLiCurvePointField>(ref this.scaleField, value);
  }

  public BeUnit OriginalCreator { get; set; }

  public float TimerScale
  {
    get
    {
      float globalTimeScale = GameGlobalManager.GlobalTimeScale;
      float? localTimeScale = this.OriginalCreator?.LocalTimeScale;
      return (localTimeScale.HasValue ? new float?(globalTimeScale * localTimeScale ?? default) : new float?()) ?? 1f;
    }
  }

  public void Update()
  {
    if (this.useFixedUpdate)
      return;
    this.Step();
  }

  public void FixedUpdate()
  {
    if (!this.useFixedUpdate)
      return;
    this.Step();
  }

  private void Step()
  {
    if ((UnityEngine.Object) this.objectToManipulate != (UnityEngine.Object) null && !this.objectToManipulate.gameObject.activeSelf || this.cursorChangeMode == BGLiCurveTRS.CursorChangeModeEnum.Constant && (double) System.Math.Abs(this.speed) < 9.9999997473787516E-06 && (double) System.Math.Abs(this.acceleration) < 9.9999997473787516E-06 || this.Curve.PointsCount < 2 || this.Error != null)
      return;
    int sectionIndex = -1;
    float num;
    switch (this.cursorChangeMode)
    {
      case BGLiCurveTRS.CursorChangeModeEnum.Constant:
        num = this.speed * Time.deltaTime;
        break;
      case BGLiCurveTRS.CursorChangeModeEnum.LinearField:
        sectionIndex = this.CalculateSectionIndex();
        num = this.Curve[sectionIndex].GetFloat(this.speedField.FieldName) * Time.deltaTime;
        break;
      case BGLiCurveTRS.CursorChangeModeEnum.LinearFieldInterpolate:
        BGLiCurvePoint fromPoint;
        BGLiCurvePoint toPoint;
        float ratio;
        this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
        num = Mathf.Lerp(fromPoint.GetFloat(this.speedField.FieldName), toPoint.GetFloat(this.speedField.FieldName), ratio) * Time.deltaTime;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if (this.SpeedIsReversed)
      num = -num;
    this.distance += num;
    if ((double) this.distance < 0.0)
    {
      switch (this.overflowControl)
      {
        case BGLiCurveTRS.OverflowControlEnum.Cycle:
          this.distance = this.Math.GetDistance();
          break;
        case BGLiCurveTRS.OverflowControlEnum.PingPong:
          this.SpeedIsReversed = !this.SpeedIsReversed;
          this.distance = 0.0f;
          break;
        case BGLiCurveTRS.OverflowControlEnum.Stop:
          this.Speed = 0.0f;
          break;
        case BGLiCurveTRS.OverflowControlEnum.KeepMomentum:
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
    else
    {
      float distance = this.Math.GetDistance();
      if ((double) this.distance > (double) distance)
      {
        switch (this.overflowControl)
        {
          case BGLiCurveTRS.OverflowControlEnum.Cycle:
            this.distance = 0.0f;
            break;
          case BGLiCurveTRS.OverflowControlEnum.PingPong:
            this.SpeedIsReversed = !this.SpeedIsReversed;
            this.distance = distance;
            break;
          case BGLiCurveTRS.OverflowControlEnum.Stop:
            this.Speed = 0.0f;
            break;
          case BGLiCurveTRS.OverflowControlEnum.KeepMomentum:
            break;
          default:
            throw new ArgumentOutOfRangeException();
        }
      }
    }
    this.Trs(sectionIndex);
    this.speed += this.acceleration * Time.deltaTime;
    this.acceleration = this.accelerationCurve.Evaluate(this.DistanceRatio);
  }

  public void Trs(int sectionIndex = -1)
  {
    if ((UnityEngine.Object) this.objectToManipulate == (UnityEngine.Object) null)
      return;
    if ((double) this.distance >= (double) this.Math.GetDistance())
    {
      this.objectToManipulate.position += this.Math.CalcTangentByDistanceRatio(1f) * (this.speed * Time.deltaTime * this.TimerScale);
    }
    else
    {
      Vector3 position1 = this.objectToManipulate.position;
      if (this.moveObject)
        this.objectToManipulate.position = this.Math.CalcPositionByDistance(this.distance);
      Vector3 position2 = this.objectToManipulate.position;
      Debug.DrawLine(position1, position2);
      if (this.rotateObject)
      {
        Quaternion quaternion = this.rotationField == null ? Quaternion.LookRotation(this.CalculateTangent(), Vector3.up) : this.LerpQuaternion(ref sectionIndex, this.rotationField.FieldName);
        if ((double) quaternion.x != 0.0 || (double) quaternion.y != 0.0 || (double) quaternion.z != 0.0 || (double) quaternion.w != 0.0)
        {
          Quaternion b = quaternion * Quaternion.Euler(this.offsetAngle);
          switch (this.rotationInterpolation)
          {
            case BGLiCurveTRS.RotationInterpolationEnum.None:
              this.objectToManipulate.rotation = b;
              break;
            case BGLiCurveTRS.RotationInterpolationEnum.Lerp:
              this.objectToManipulate.rotation = Quaternion.Lerp(this.objectToManipulate.rotation, b, this.lerpSpeed * Time.deltaTime);
              break;
            case BGLiCurveTRS.RotationInterpolationEnum.Slerp:
              this.objectToManipulate.rotation = Quaternion.Slerp(this.objectToManipulate.rotation, b, this.slerpSpeed * Time.deltaTime);
              break;
            default:
              throw new ArgumentOutOfRangeException();
          }
        }
      }
      if (!this.scaleObject || this.scaleField == null)
        return;
      this.objectToManipulate.localScale = this.LerpVector3(ref sectionIndex, this.scaleField.FieldName);
    }
  }

  public Vector3 CalculateTangent()
  {
    return this.Math.CalcByDistance(BGLiCurveBaseMath.Field.Tangent, this.distance);
  }

  public Vector3 CalculatePosition()
  {
    return this.Math.CalcByDistance(BGLiCurveBaseMath.Field.Position, this.distance);
  }

  public int CalculateSectionIndex() => this.Math.CalcSectionIndexByDistance(this.distance);

  private Vector3 LerpVector3(ref int sectionIndex, string fieldName)
  {
    BGLiCurvePoint fromPoint;
    BGLiCurvePoint toPoint;
    float ratio;
    this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
    return Vector3.Lerp(fromPoint.GetVector3(fieldName), toPoint.GetVector3(fieldName), ratio);
  }

  private Quaternion LerpQuaternion(ref int sectionIndex, string fieldName)
  {
    BGLiCurvePoint fromPoint;
    BGLiCurvePoint toPoint;
    float ratio;
    this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
    return Quaternion.Lerp(fromPoint.GetQuaternion(fieldName), toPoint.GetQuaternion(fieldName), ratio);
  }

  private void FillInterpolationInfo(
    ref int sectionIndex,
    out BGLiCurvePoint fromPoint,
    out BGLiCurvePoint toPoint,
    out float ratio)
  {
    if (sectionIndex == -1)
      sectionIndex = this.CalculateSectionIndex();
    fromPoint = this.Curve[sectionIndex];
    toPoint = sectionIndex == this.Curve.PointsCount - 1 ? this.Curve[0] : this.Curve[sectionIndex + 1];
    BGLiCurveBaseMath.SectionInfo sectionInfo = this.Math[sectionIndex];
    ratio = (float) (((double) this.Distance - (double) sectionInfo.DistanceFromStartToOrigin) / ((double) sectionInfo.DistanceFromEndToOrigin - (double) sectionInfo.DistanceFromStartToOrigin));
  }

  public enum OverflowControlEnum
  {
    Cycle,
    PingPong,
    Stop,
    KeepMomentum,
  }

  public enum CursorChangeModeEnum
  {
    Constant,
    LinearField,
    LinearFieldInterpolate,
  }

  public enum RotationInterpolationEnum
  {
    None,
    Lerp,
    Slerp,
  }
}
