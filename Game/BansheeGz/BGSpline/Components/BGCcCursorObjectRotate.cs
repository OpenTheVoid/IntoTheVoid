// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcCursorObjectRotate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcCursorObjectRotate")]
[BGCc.CcDescriptor(Description = "Align the object's rotation with curve's tangent or 'rotation' field values at the point, the Cursor provides.", Name = "Rotate Object By Cursor", Icon = "BGCcCursorObjectRotate123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcRotateObject")]
[ExecuteInEditMode]
public class BGCcCursorObjectRotate : BGCcWithCursorObject
{
  [SerializeField]
  [Tooltip("Rotation interpolation mode.")]
  private BGCcCursorObjectRotate.RotationInterpolationEnum rotationInterpolation;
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
  [Tooltip("Up mode for tangent Quaternion.LookRotation. It's used only if rotationField is not assigned.\r\n1) WorldUp - use Vector.up in world coordinates\r\n2) WorldCustom - use custom Vector in world coordinates\r\n3) LocalUp - use Vector.up in local coordinates \r\n4) LocalCustom - use custom Vector in local coordinates\r\n5) TargetParentUp - use Vector.up in target object parent's local coordinates\r\n6) TargetParentUpCustom- use custom Vector in target object parent's local coordinates")]
  private BGCcCursorObjectRotate.RotationUpEnum upMode;
  [SerializeField]
  [Tooltip("Custom Up vector for tangent Quaternion.LookRotation. It's used only if rotationField is not assigned.")]
  private Vector3 upCustom = Vector3.up;
  [SerializeField]
  [Tooltip("Field to store the rotation between each point. It should be a Quaternion field.")]
  private BGCurvePointField rotationField;
  [SerializeField]
  [Tooltip("Additional 360 degree revolutions around tangent. It's used only if rotationField is assigned. It can be overriden with 'int' revolutionsAroundTangentField field.")]
  private int revolutionsAroundTangent;
  [SerializeField]
  [Tooltip("Field to store additional 360 degree revolutions around tangent for each point. It's used only if rotationField is assigned. It should be an int field.")]
  private BGCurvePointField revolutionsAroundTangentField;
  [SerializeField]
  [Tooltip("By default revolutions around tangent is counter-clockwise. Set it to true to reverse direction. It's used only if rotationField is assigned.It can be overriden with bool field")]
  private bool revolutionsClockwise;
  [SerializeField]
  [Tooltip("Field to store direction for revolutions around tangent. It should be an bool field.  It's used only if rotationField is assigned.")]
  private BGCurvePointField revolutionsClockwiseField;
  private Quaternion rotation = Quaternion.identity;

  public event EventHandler ChangedObjectRotation;

  public BGCcCursorObjectRotate.RotationInterpolationEnum RotationInterpolation
  {
    get => this.rotationInterpolation;
    set
    {
      this.ParamChanged<BGCcCursorObjectRotate.RotationInterpolationEnum>(ref this.rotationInterpolation, value);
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

  public Vector3 UpCustom
  {
    get => this.upCustom;
    set => this.ParamChanged<Vector3>(ref this.upCustom, value);
  }

  public BGCcCursorObjectRotate.RotationUpEnum UpMode
  {
    get => this.upMode;
    set => this.ParamChanged<BGCcCursorObjectRotate.RotationUpEnum>(ref this.upMode, value);
  }

  public BGCurvePointField RotationField
  {
    get => this.rotationField;
    set => this.ParamChanged<BGCurvePointField>(ref this.rotationField, value);
  }

  public BGCurvePointField RevolutionsAroundTangentField
  {
    get => this.revolutionsAroundTangentField;
    set => this.ParamChanged<BGCurvePointField>(ref this.revolutionsAroundTangentField, value);
  }

  public int RevolutionsAroundTangent
  {
    get => this.revolutionsAroundTangent;
    set => this.ParamChanged<int>(ref this.revolutionsAroundTangent, value);
  }

  public BGCurvePointField RevolutionsClockwiseField
  {
    get => this.revolutionsClockwiseField;
    set => this.ParamChanged<BGCurvePointField>(ref this.revolutionsClockwiseField, value);
  }

  public bool RevolutionsClockwise
  {
    get => this.revolutionsClockwise;
    set => this.ParamChanged<bool>(ref this.revolutionsClockwise, value);
  }

  public Vector3 OffsetAngle
  {
    get => this.offsetAngle;
    set => this.ParamChanged<Vector3>(ref this.offsetAngle, value);
  }

  public override string Error
  {
    get
    {
      return this.ChoseMessage(base.Error, (Func<string>) (() =>
      {
        if (!this.Cursor.Math.IsCalculated(BGCurveBaseMath.Field.Tangent))
        {
          if ((UnityEngine.Object) this.rotationField == (UnityEngine.Object) null)
            return "Math should calculate tangents if rotation field is null.";
          if (this.RevolutionsAroundTangent != 0 || (UnityEngine.Object) this.RevolutionsAroundTangentField != (UnityEngine.Object) null)
            return "Math should calculate tangents if revolutions are used.";
        }
        return (string) null;
      }));
    }
  }

  public override string Warning
  {
    get
    {
      return !((UnityEngine.Object) this.rotationField == (UnityEngine.Object) null) || this.upMode != BGCcCursorObjectRotate.RotationUpEnum.TargetParentUp && this.upMode != BGCcCursorObjectRotate.RotationUpEnum.TargetParentUpCustom || !((UnityEngine.Object) this.ObjectToManipulate != (UnityEngine.Object) null) || !((UnityEngine.Object) this.ObjectToManipulate.parent == (UnityEngine.Object) null) ? (string) null : $"Up Mode is set to {this.upMode.ToString()}, however object's parent is null";
    }
  }

  public override bool SupportHandles => true;

  public override bool SupportHandlesSettings => true;

  public Quaternion Rotation => this.rotation;

  private void Update()
  {
    if (this.Curve.PointsCount == 0)
      return;
    Transform objectToManipulate = this.ObjectToManipulate;
    if ((UnityEngine.Object) objectToManipulate == (UnityEngine.Object) null || !this.TryToCalculateRotation(ref this.rotation))
      return;
    objectToManipulate.rotation = this.rotation;
    if (this.ChangedObjectRotation == null)
      return;
    this.ChangedObjectRotation((object) this, (EventArgs) null);
  }

  public bool TryToCalculateRotation(ref Quaternion result)
  {
    int pointsCount = this.Curve.PointsCount;
    if (pointsCount == 0)
      return false;
    BGCcCursor cursor = this.Cursor;
    BGCcMath math = cursor.Math;
    if ((UnityEngine.Object) this.rotationField == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) math == (UnityEngine.Object) null || !math.IsCalculated(BGCurveBaseMath.Field.Tangent))
        return false;
      if (pointsCount == 1)
      {
        result = Quaternion.identity;
      }
      else
      {
        Vector3 tangent = cursor.CalculateTangent();
        if ((double) Vector3.SqrMagnitude(tangent) < 0.01)
          return false;
        Vector3 upwards;
        switch (this.upMode)
        {
          case BGCcCursorObjectRotate.RotationUpEnum.WorldUp:
            upwards = Vector3.up;
            break;
          case BGCcCursorObjectRotate.RotationUpEnum.WorldCustom:
            upwards = this.upCustom;
            break;
          case BGCcCursorObjectRotate.RotationUpEnum.LocalUp:
            upwards = this.transform.InverseTransformDirection(Vector3.up);
            break;
          case BGCcCursorObjectRotate.RotationUpEnum.LocalCustom:
            upwards = this.transform.InverseTransformDirection(this.upCustom);
            break;
          case BGCcCursorObjectRotate.RotationUpEnum.TargetParentUp:
          case BGCcCursorObjectRotate.RotationUpEnum.TargetParentUpCustom:
            Transform objectToManipulate = this.ObjectToManipulate;
            upwards = !((UnityEngine.Object) objectToManipulate.parent != (UnityEngine.Object) null) ? (this.upMode == BGCcCursorObjectRotate.RotationUpEnum.TargetParentUp ? Vector3.up : this.upCustom) : objectToManipulate.parent.InverseTransformDirection(this.upMode == BGCcCursorObjectRotate.RotationUpEnum.TargetParentUp ? Vector3.up : this.upCustom);
            break;
          default:
            throw new Exception("Unsupported upMode:" + this.upMode.ToString());
        }
        result = Quaternion.LookRotation(tangent, upwards);
      }
    }
    else if (pointsCount == 1)
      result = this.Curve[0].GetQuaternion(this.rotationField.FieldName);
    else if ((UnityEngine.Object) this.revolutionsAroundTangentField == (UnityEngine.Object) null && this.revolutionsAroundTangent == 0)
    {
      result = this.LerpQuaternion(this.rotationField.FieldName);
    }
    else
    {
      int num1 = (UnityEngine.Object) this.revolutionsAroundTangentField != (UnityEngine.Object) null || (UnityEngine.Object) this.revolutionsClockwiseField != (UnityEngine.Object) null ? cursor.CalculateSectionIndex() : -1;
      result = this.LerpQuaternion(this.rotationField.FieldName, num1);
      int num2 = Mathf.Clamp((UnityEngine.Object) this.revolutionsAroundTangentField != (UnityEngine.Object) null ? this.Curve[num1].GetInt(this.revolutionsAroundTangentField.FieldName) : this.revolutionsAroundTangent, 0, int.MaxValue);
      if (num2 > 0 && math.IsCalculated(BGCurveBaseMath.Field.Tangent))
      {
        Vector3 tangent = cursor.CalculateTangent();
        if ((double) Vector3.SqrMagnitude(tangent) > 0.01)
        {
          int b = 360 * num2;
          if (((UnityEngine.Object) this.revolutionsClockwiseField != (UnityEngine.Object) null ? (this.Curve[num1].GetBool(this.revolutionsClockwiseField.FieldName) ? 1 : 0) : (this.revolutionsClockwise ? 1 : 0)) != 0)
            b = -b;
          float t = this.GetT(out int _, out int _, num1);
          float angle = Mathf.Lerp(0.0f, (float) b, t);
          result *= Quaternion.AngleAxis(angle, tangent);
        }
      }
    }
    result *= Quaternion.Euler(this.offsetAngle);
    switch (this.rotationInterpolation)
    {
      case BGCcCursorObjectRotate.RotationInterpolationEnum.Lerp:
        result = Quaternion.Lerp(this.ObjectToManipulate.rotation, this.rotation, this.lerpSpeed * Time.deltaTime);
        break;
      case BGCcCursorObjectRotate.RotationInterpolationEnum.Slerp:
        result = Quaternion.Slerp(this.ObjectToManipulate.rotation, this.rotation, this.slerpSpeed * Time.deltaTime);
        break;
    }
    return true;
  }

  public enum RotationInterpolationEnum
  {
    None,
    Lerp,
    Slerp,
  }

  public enum RotationUpEnum
  {
    WorldUp,
    WorldCustom,
    LocalUp,
    LocalCustom,
    TargetParentUp,
    TargetParentUpCustom,
  }
}
