// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Curve.CurvePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Curve;

public struct CurvePoint
{
  private TPS.RunTime.Curve.Curve curve;
  private Vector3 positionLocal;
  private Vector3 controlFirstLocal;
  private Vector3 controlSecondLocal;
  private ControlTypeEnum controlType;
  private Quaternion rotationField;
  private Vector3 scaleField;
  private float speedField;

  public TPS.RunTime.Curve.Curve Curve => this.curve;

  public Quaternion RotationField
  {
    get => this.rotationField;
    set => this.rotationField = value;
  }

  public Vector3 ScaleField
  {
    get => this.scaleField;
    set => this.scaleField = value;
  }

  public float SpeedField
  {
    get => this.speedField;
    set => this.speedField = value;
  }

  public Vector3 PositionLocal
  {
    get => this.positionLocal;
    set => this.SetPosition(value);
  }

  public Vector3 PositionLocalTransformed
  {
    get => this.curve.TransformPoint(this.positionLocal) - this.curve.position;
    set => this.SetPosition(value + this.curve.position, (byte) 1);
  }

  public Vector3 PositionWorld
  {
    get => this.curve.TransformPoint(this.positionLocal);
    set => this.SetPosition(value, (byte) 1);
  }

  public Vector3 ControlFirstLocal
  {
    get => this.controlFirstLocal;
    set => this.SetControlFirstLocal(value);
  }

  public Vector3 ControlFirstLocalTransformed
  {
    get => this.curve.TransformVector(this.controlFirstLocal);
    set => this.SetControlFirstLocal(this.curve.InverseTransformVector(value));
  }

  public Vector3 ControlFirstWorld
  {
    get
    {
      return this.curve.TransformPoint(new Vector3(this.positionLocal.x + this.controlFirstLocal.x, this.positionLocal.y + this.controlFirstLocal.y, this.positionLocal.z + this.controlFirstLocal.z));
    }
    set => this.SetControlFirstLocal(this.curve.InverseTransformPoint(value) - this.positionLocal);
  }

  public Vector3 ControlSecondLocal
  {
    get => this.controlSecondLocal;
    set => this.SetControlSecondLocal(value);
  }

  public Vector3 ControlSecondLocalTransformed
  {
    get => this.curve.TransformVector(this.controlSecondLocal);
    set => this.SetControlSecondLocal(this.curve.InverseTransformVector(value));
  }

  public Vector3 ControlSecondWorld
  {
    get
    {
      return this.curve.TransformPoint(new Vector3(this.positionLocal.x + this.controlSecondLocal.x, this.positionLocal.y + this.controlSecondLocal.y, this.positionLocal.z + this.controlSecondLocal.z));
    }
    set => this.SetControlSecondLocal(this.curve.InverseTransformPoint(value) - this.positionLocal);
  }

  public ControlTypeEnum ControlType
  {
    get => this.controlType;
    set
    {
      if (this.controlType == value)
        return;
      this.controlType = value;
      if (this.controlType == ControlTypeEnum.BezierSymmetrical)
        this.controlSecondLocal = -this.controlFirstLocal;
      this.curve.FireChange(ChangeTypeEnum.Point);
    }
  }

  public void Init(TPS.RunTime.Curve.Curve curve, Vector3 position, byte useWorldCoordinates = 0)
  {
    this.Init(curve, position, ControlTypeEnum.Absent, Vector3.zero, Vector3.zero, useWorldCoordinates);
  }

  public void Init(
    TPS.RunTime.Curve.Curve curve,
    Vector3 position,
    ControlTypeEnum controlType,
    byte useWorldCoordinates = 0)
  {
    this.Init(curve, position, controlType, Vector3.zero, Vector3.zero, useWorldCoordinates);
  }

  public void Init(
    TPS.RunTime.Curve.Curve curve,
    Vector3 position,
    ControlTypeEnum controlType,
    Vector3 controlFirst,
    Vector3 controlSecond,
    byte useWorldCoordinates = 0)
  {
    this.curve = curve;
    this.controlType = controlType;
    if (useWorldCoordinates == (byte) 1)
    {
      this.positionLocal = curve.InverseTransformPoint(position);
      this.controlFirstLocal = curve.InverseTransformDirection(controlFirst - position);
      this.controlSecondLocal = curve.InverseTransformDirection(controlSecond - position);
    }
    else
    {
      this.positionLocal = position;
      this.controlFirstLocal = controlFirst;
      this.controlSecondLocal = controlSecond;
    }
  }

  public Vector3 Get(FieldEnum field)
  {
    Vector3 vector3;
    switch (field)
    {
      case FieldEnum.PositionWorld:
        vector3 = this.PositionWorld;
        break;
      case FieldEnum.PositionLocal:
        vector3 = this.positionLocal;
        break;
      case FieldEnum.ControlFirstWorld:
        vector3 = this.ControlFirstWorld;
        break;
      case FieldEnum.ControlFirstLocal:
        vector3 = this.controlFirstLocal;
        break;
      case FieldEnum.ControlSecondWorld:
        vector3 = this.ControlSecondWorld;
        break;
      case FieldEnum.ControlSecondLocal:
        vector3 = this.controlSecondLocal;
        break;
      default:
        vector3 = this.controlSecondLocal;
        break;
    }
    return vector3;
  }

  private void SetPosition(Vector3 value, byte worldSpaceIsUsed = 0)
  {
    this.positionLocal = worldSpaceIsUsed != (byte) 1 ? value : this.curve.InverseTransformPoint(value);
    this.curve.FireChange(ChangeTypeEnum.Point);
  }

  private void SetControlFirstLocal(Vector3 value)
  {
    if (this.controlType == ControlTypeEnum.BezierSymmetrical)
      this.controlSecondLocal = -value;
    this.controlFirstLocal = value;
    this.curve.FireChange(ChangeTypeEnum.Point);
  }

  private void SetControlSecondLocal(Vector3 value)
  {
    if (this.controlType == ControlTypeEnum.BezierSymmetrical)
      this.controlFirstLocal = -value;
    this.controlSecondLocal = value;
    this.curve.FireChange(ChangeTypeEnum.Point);
  }
}
