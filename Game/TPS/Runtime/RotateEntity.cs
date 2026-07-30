// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.RotateEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Battle;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
namespace TPS.RunTime;

public class RotateEntity
{
  public int Uid;
  private EntityUnit _entityUnit;
  private RotateData _rotateData;
  private PositionConstraint _positionConstraint;
  private float _deltaTime;
  private Vector3 originOffset;

  public Vector3 CurOffset => this._positionConstraint.translationOffset;

  public Vector3 startOffset => this._rotateData.startOffset;

  public RotateEntity(int id, RotateData rotateData)
  {
    this.Uid = id;
    this._entityUnit = Singleton<EntityManager>.GetInstance().GetUnit(id);
    this._rotateData = rotateData;
    this._positionConstraint = this._entityUnit.beObject.gameObject.SafeAddComponent<PositionConstraint>();
    this._positionConstraint.translationOffset = Vector3.zero;
  }

  public void Sort(int index, float angel)
  {
    this._entityUnit.beObject.gameObject.name = index.ToString();
    Vector3 startOffset = this._rotateData.startOffset;
    Vector3 vector3 = startOffset;
    this.originOffset = startOffset;
    this._positionConstraint.translationOffset = Quaternion.AngleAxis(angel, this._rotateData.axis) * vector3;
  }

  public void Update() => this.RotateAround(this._rotateData.angle);

  private void RotateAround(float angel)
  {
    if ((Object) this._positionConstraint == (Object) null || this._entityUnit == null)
      return;
    Transform transform = this._rotateData.pointConfig.GetPointObject(this._rotateData.target.beObject)?.transform ?? this._rotateData.target.beObject.transform;
    this._positionConstraint.SetSources(new List<ConstraintSource>()
    {
      new ConstraintSource()
      {
        sourceTransform = transform,
        weight = 1f
      }
    });
    this._positionConstraint.translationAxis = UnityEngine.Animations.Axis.X | UnityEngine.Animations.Axis.Y | UnityEngine.Animations.Axis.Z;
    this._positionConstraint.weight = 1f;
    this._positionConstraint.constraintActive = true;
    this._deltaTime += Time.deltaTime;
    float num = 1f;
    if (this._rotateData.duration != -1 && this._rotateData.duration != 0)
      num = this._rotateData.mControlCurve.Evaluate(this._deltaTime / (float) this._rotateData.duration);
    Quaternion quaternion1 = Quaternion.LookRotation(this._entityUnit.beObject.transform.position - transform.transform.position);
    Vector3 vector3_1 = this._rotateData.startOffset + num * this._rotateData.rangeOffset;
    Vector3 vector3_2 = this._positionConstraint.translationOffset + quaternion1 * (vector3_1 - this.originOffset);
    this.originOffset = vector3_1;
    Quaternion quaternion2 = Quaternion.AngleAxis(angel, this._rotateData.axis);
    this._positionConstraint.translationOffset = quaternion2 * vector3_2;
    this._entityUnit.beObject.transform.rotation *= quaternion2;
  }

  public Vector3 Cal(float targetAngle)
  {
    Quaternion quaternion = Quaternion.LookRotation(this._entityUnit.beObject.transform.position - this._rotateData.target.beObject.transform.position);
    float num = 1f;
    if (this._rotateData.duration != -1 && this._rotateData.duration != 0)
      num = this._rotateData.mControlCurve.Evaluate(this._deltaTime / (float) this._rotateData.duration);
    Vector3 vector3_1 = this._rotateData.startOffset + num * this._rotateData.rangeOffset;
    Vector3 vector3_2 = this._positionConstraint.translationOffset + quaternion * (vector3_1 - this.originOffset);
    this.originOffset = vector3_1;
    return Quaternion.AngleAxis(targetAngle, this._rotateData.axis) * vector3_2;
  }
}
