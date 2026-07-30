// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcTrs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcTrs")]
[BGCc.CcDescriptor(Description = "Translate + rotate + scale an object with one single component. It's 5 components in one (Cursor+CursorChangeLinear+MoveByCursor+RotateByCursor+ScaleByCursor) with basic functionality", Name = "TRS", Icon = "BGCcTrs123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcTrs")]
public class BGCcTrs : BGCcCursor
{
  [SerializeField]
  [Tooltip("Object to manipulate.\r\n")]
  private Transform objectToManipulate;
  [SerializeField]
  [Tooltip("Modes for changing cursor position.\n1)Constant- speed value is constant.\n2)LinearField- each point has its own speed value.\n3)LinearFieldInterpolate- each point has its own speed value and the final speed is linear interpolation based on the distance between 2 points values")]
  private BGCcTrs.CursorChangeModeEnum cursorChangeMode;
  [SerializeField]
  [Tooltip("Constant movement speed along the curve (Speed * Time.deltaTime). You can override this value for each point with speedField")]
  private float speed = 5f;
  [SerializeField]
  private float acceleration = 10f;
  [SerializeField]
  private AnimationCurve accelerationCurve = AnimationCurve.Constant(0.0f, 1f, 0.0f);
  [SerializeField]
  [Tooltip("Field to store the speed between each point. It should be a float field.")]
  private BGCurvePointField speedField;
  [SerializeField]
  [Tooltip("Cursor will be moved in FixedUpdate instead of Update")]
  private bool useFixedUpdate;
  [SerializeField]
  [Tooltip("How to change speed, when curve reaches the end.")]
  private BGCcTrs.OverflowControlEnum overflowControl;
  [SerializeField]
  [Tooltip("Object should be translated.\r\n")]
  private bool moveObject = true;
  [SerializeField]
  [Tooltip("Object should be rotated.\r\n")]
  private bool rotateObject;
  [SerializeField]
  [Tooltip("Rotation interpolation mode.\r\n")]
  private BGCcTrs.RotationInterpolationEnum rotationInterpolation;
  [SerializeField]
  [Tooltip("Rotation Lerp rotationSpeed. (Quaternion.Lerp(from,to, lerpSpeed * Time.deltaTime)) ")]
  private float lerpSpeed = 5f;
  [SerializeField]
  [Tooltip("Rotation Slerp rotationSpeed. (Quaternion.Slerp(from,to, slerpSpeed * Time.deltaTime)) ")]
  private float slerpSpeed = 5f;
  [SerializeField]
  [Tooltip("Angle to add to final result.")]
  private Vector3 offsetAngle;
  [SerializeField]
  [Tooltip("Field to store the rotation between each point. It should be a Quaternion field.")]
  private BGCurvePointField rotationField;
  [SerializeField]
  [Tooltip("Object should be scaled.\r\n")]
  private bool scaleObject;
  [SerializeField]
  [Tooltip("Field to store the scale value at points. It should be a Vector3 field.")]
  private BGCurvePointField scaleField;

  public bool SpeedIsReversed { get; set; }

  public override string Error
  {
    get
    {
      if ((UnityEngine.Object) this.objectToManipulate == (UnityEngine.Object) null)
        return "Object To Manipulate is not set.";
      switch (this.cursorChangeMode)
      {
        case BGCcTrs.CursorChangeModeEnum.LinearField:
        case BGCcTrs.CursorChangeModeEnum.LinearFieldInterpolate:
          if ((UnityEngine.Object) this.speedField == (UnityEngine.Object) null)
            return "Speed field is not set.";
          if (this.speedField.Type != BGCurvePointField.TypeEnum.Float)
            return "Speed field should have float type.";
          break;
      }
      if (this.rotateObject)
      {
        BGCcMath math = this.Math;
        if ((UnityEngine.Object) math == (UnityEngine.Object) null || !math.IsCalculated(BGCurveBaseMath.Field.Tangent))
          return "Math does not calculate tangents.";
        if ((UnityEngine.Object) this.rotationField != (UnityEngine.Object) null && this.rotationField.Type != BGCurvePointField.TypeEnum.Quaternion)
          return "Rotate field should have Quaternion type.";
      }
      if (this.scaleObject)
      {
        if ((UnityEngine.Object) this.scaleField == (UnityEngine.Object) null)
          return "Scale field is not set.";
        if (this.scaleField.Type != BGCurvePointField.TypeEnum.Vector3)
          return "Scale field should have Vector3 type.";
      }
      return (string) null;
    }
  }

  public BGCcTrs.OverflowControlEnum OverflowControl
  {
    get => this.overflowControl;
    set => this.ParamChanged<BGCcTrs.OverflowControlEnum>(ref this.overflowControl, value);
  }

  public BGCcTrs.CursorChangeModeEnum CursorChangeMode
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

  public BGCurvePointField SpeedField
  {
    get => this.speedField;
    set => this.ParamChanged<BGCurvePointField>(ref this.speedField, value);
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

  public BGCcTrs.RotationInterpolationEnum RotationInterpolation
  {
    get => this.rotationInterpolation;
    set
    {
      this.ParamChanged<BGCcTrs.RotationInterpolationEnum>(ref this.rotationInterpolation, value);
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

  public BGCurvePointField RotationField
  {
    get => this.rotationField;
    set => this.ParamChanged<BGCurvePointField>(ref this.rotationField, value);
  }

  public BGCurvePointField ScaleField
  {
    get => this.scaleField;
    set => this.ParamChanged<BGCurvePointField>(ref this.scaleField, value);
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
    if ((UnityEngine.Object) this.objectToManipulate != (UnityEngine.Object) null && !this.objectToManipulate.gameObject.activeSelf)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    if (this.cursorChangeMode == BGCcTrs.CursorChangeModeEnum.Constant && (double) System.Math.Abs(this.speed) < 9.9999997473787516E-06 && (double) System.Math.Abs(this.acceleration) < 9.9999997473787516E-06 || this.Curve.PointsCount < 2 || this.Error != null)
      return;
    int sectionIndex = -1;
    float num;
    switch (this.cursorChangeMode)
    {
      case BGCcTrs.CursorChangeModeEnum.Constant:
        num = this.speed * Time.deltaTime;
        break;
      case BGCcTrs.CursorChangeModeEnum.LinearField:
        sectionIndex = this.CalculateSectionIndex();
        num = this.Curve[sectionIndex].GetFloat(this.speedField.FieldName) * Time.deltaTime;
        break;
      case BGCcTrs.CursorChangeModeEnum.LinearFieldInterpolate:
        BGCurvePointI fromPoint;
        BGCurvePointI toPoint;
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
        case BGCcTrs.OverflowControlEnum.Cycle:
          this.distance = this.Math.GetDistance(-1);
          break;
        case BGCcTrs.OverflowControlEnum.PingPong:
          this.SpeedIsReversed = !this.SpeedIsReversed;
          this.distance = 0.0f;
          break;
        case BGCcTrs.OverflowControlEnum.Stop:
          this.Speed = 0.0f;
          UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
          break;
        case BGCcTrs.OverflowControlEnum.KeepMomentum:
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
    else
    {
      float distance = this.Math.GetDistance(-1);
      if ((double) this.distance > (double) distance)
      {
        switch (this.overflowControl)
        {
          case BGCcTrs.OverflowControlEnum.Cycle:
            this.distance = 0.0f;
            break;
          case BGCcTrs.OverflowControlEnum.PingPong:
            this.SpeedIsReversed = !this.SpeedIsReversed;
            this.distance = distance;
            break;
          case BGCcTrs.OverflowControlEnum.Stop:
            UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
            this.Speed = 0.0f;
            break;
          case BGCcTrs.OverflowControlEnum.KeepMomentum:
            break;
          default:
            throw new ArgumentOutOfRangeException();
        }
      }
    }
    this.Trs(sectionIndex);
    this.acceleration = this.accelerationCurve.Evaluate(this.DistanceRatio);
  }

  public void Trs(int sectionIndex = -1)
  {
    if ((UnityEngine.Object) this.objectToManipulate == (UnityEngine.Object) null)
      return;
    if ((double) this.distance >= (double) this.Math.GetDistance(-1))
    {
      Vector3 position = this.objectToManipulate.position;
      this.objectToManipulate.position += this.Math.CalcTangentByDistanceRatio(1f, false) * (this.speed * Time.deltaTime * this.TimerScale);
      float magnitude = (this.objectToManipulate.position - position).magnitude;
      Debug.LogFormat($"SplineFollowJob: Drift  hashcode - {this.GetHashCode()} distance - {magnitude}", Array.Empty<object>());
    }
    else
    {
      Vector3 position1 = this.objectToManipulate.position;
      if (this.moveObject)
        this.objectToManipulate.position = this.Math.CalcPositionByDistance(this.distance, false);
      Vector3 position2 = this.objectToManipulate.position;
      Debug.DrawLine(position1, position2);
      if (this.rotateObject)
      {
        Quaternion quaternion = (UnityEngine.Object) this.rotationField == (UnityEngine.Object) null ? Quaternion.LookRotation(this.CalculateTangent(), Vector3.up) : this.LerpQuaternion(ref sectionIndex, this.rotationField.FieldName);
        if ((double) quaternion.x != 0.0 || (double) quaternion.y != 0.0 || (double) quaternion.z != 0.0 || (double) quaternion.w != 0.0)
        {
          Quaternion b = quaternion * Quaternion.Euler(this.offsetAngle);
          switch (this.rotationInterpolation)
          {
            case BGCcTrs.RotationInterpolationEnum.None:
              this.ObjectToManipulate.rotation = b;
              break;
            case BGCcTrs.RotationInterpolationEnum.Lerp:
              this.ObjectToManipulate.rotation = Quaternion.Lerp(this.ObjectToManipulate.rotation, b, this.lerpSpeed * Time.deltaTime);
              break;
            case BGCcTrs.RotationInterpolationEnum.Slerp:
              this.ObjectToManipulate.rotation = Quaternion.Slerp(this.ObjectToManipulate.rotation, b, this.slerpSpeed * Time.deltaTime);
              break;
            default:
              throw new ArgumentOutOfRangeException();
          }
        }
      }
      if (!this.scaleObject || !((UnityEngine.Object) this.scaleField != (UnityEngine.Object) null))
        return;
      this.ObjectToManipulate.localScale = this.LerpVector3(ref sectionIndex, this.scaleField.FieldName);
    }
  }

  private Vector3 LerpVector3(ref int sectionIndex, string fieldName)
  {
    BGCurvePointI fromPoint;
    BGCurvePointI toPoint;
    float ratio;
    this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
    return Vector3.Lerp(fromPoint.GetVector3(fieldName), toPoint.GetVector3(fieldName), ratio);
  }

  private Quaternion LerpQuaternion(ref int sectionIndex, string fieldName)
  {
    BGCurvePointI fromPoint;
    BGCurvePointI toPoint;
    float ratio;
    this.FillInterpolationInfo(ref sectionIndex, out fromPoint, out toPoint, out ratio);
    return Quaternion.Lerp(fromPoint.GetQuaternion(fieldName), toPoint.GetQuaternion(fieldName), ratio);
  }

  private void FillInterpolationInfo(
    ref int sectionIndex,
    out BGCurvePointI fromPoint,
    out BGCurvePointI toPoint,
    out float ratio)
  {
    if (sectionIndex == -1)
      sectionIndex = this.CalculateSectionIndex();
    fromPoint = this.Curve[sectionIndex];
    toPoint = sectionIndex == this.Curve.PointsCount - 1 ? this.Curve[0] : this.Curve[sectionIndex + 1];
    BGCurveBaseMath.SectionInfo sectionInfo = this.Math[sectionIndex];
    ratio = (float) (((double) this.Distance - (double) sectionInfo.DistanceFromStartToOrigin) / ((double) sectionInfo.DistanceFromEndToOrigin - (double) sectionInfo.DistanceFromStartToOrigin));
  }

  private void OnDrawGizmosSelected()
  {
    if (Application.isPlaying || (UnityEngine.Object) this.objectToManipulate == (UnityEngine.Object) null)
      return;
    this.Trs();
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
