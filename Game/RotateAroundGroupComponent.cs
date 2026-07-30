// Decompiled with JetBrains decompiler
// Type: RotateAroundGroupComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public class RotateAroundGroupComponent : EntityComponentBase
{
  public SharedPBeUnit target;
  public PointConfig pointConfig;
  public SharedPBool UseEntityOffset;
  public SharedPVector3 centerOffset;
  public SharedPVector3 RangeOffset;
  public AnimationCurve mControlCurve;
  [Tooltip("旋转轴")]
  public SharedPVector3 axis;
  [Tooltip("旋转角度")]
  public SharedPFloat angle;
  public SharedPInt timeR;

  public override void EditorInit()
  {
    base.EditorInit();
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  }

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.centerOffset?.SafeSetReferenceID(uid);
    this.RangeOffset?.SafeSetReferenceID(uid);
    this.axis?.SafeSetReferenceID(uid);
    this.angle?.SafeSetReferenceID(uid);
    this.timeR?.SafeSetReferenceID(uid);
    this.UseEntityOffset?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RotateAroundGroupComponent aroundGroupComponent = ReferencePool.Acquire<RotateAroundGroupComponent>();
    aroundGroupComponent.target = this.target?.Copy();
    aroundGroupComponent.pointConfig = this.pointConfig;
    aroundGroupComponent.centerOffset = this.centerOffset?.Copy();
    aroundGroupComponent.RangeOffset = this.RangeOffset?.Copy();
    aroundGroupComponent.mControlCurve = this.mControlCurve;
    aroundGroupComponent.axis = this.axis?.Copy();
    aroundGroupComponent.angle = this.angle?.Copy();
    aroundGroupComponent.timeR = this.timeR?.Copy();
    aroundGroupComponent.UseEntityOffset = this.UseEntityOffset?.Copy();
    return (IComponent) aroundGroupComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPVector3 centerOffset = this.centerOffset;
    if (centerOffset != null)
      ((IReference) centerOffset).Release();
    SharedPVector3 rangeOffset = this.RangeOffset;
    if (rangeOffset != null)
      ((IReference) rangeOffset).Release();
    SharedPVector3 axis = this.axis;
    if (axis != null)
      ((IReference) axis).Release();
    SharedPFloat angle = this.angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPInt timeR = this.timeR;
    if (timeR != null)
      ((IReference) timeR).Release();
    SharedPBool useEntityOffset = this.UseEntityOffset;
    if (useEntityOffset == null)
      return;
    ((IReference) useEntityOffset).Release();
  }

  public override bool OnEnter()
  {
    if (this.target.Value == null)
      return false;
    this.m_EntityGO.SafeAddComponent<PositionConstraint>().translationOffset = Vector3.zero;
    SharedPInt timeR = this.timeR;
    int num1 = timeR != null ? timeR.Value : 0;
    int num2 = num1;
    if (num1 > 0)
      num2 = num1 / 1000;
    SharedPVector3 rangeOffset = this.RangeOffset;
    Vector3 vector3_1 = rangeOffset != null ? rangeOffset.Value : Vector3.zero;
    SharedPVector3 centerOffset = this.centerOffset;
    Vector3 vector3_2 = centerOffset != null ? centerOffset.Value : Vector3.zero;
    SharedPBool useEntityOffset = this.UseEntityOffset;
    if ((useEntityOffset != null ? (useEntityOffset.Value ? 1 : 0) : 0) != 0)
      vector3_2 = this.m_EntityObj.transform.position - (this.pointConfig.GetPointObject(this.target.Value.beObject)?.transform ?? this.target.Value.beObject.transform).transform.position;
    if (num2 == -1)
      num2 = int.MaxValue;
    RotateData data = new RotateData()
    {
      pointConfig = this.pointConfig,
      target = this.target?.Value,
      duration = num2,
      mControlCurve = this.mControlCurve,
      startOffset = vector3_2,
      rangeOffset = vector3_1,
      axis = this.axis.Value,
      angle = this.angle.Value
    };
    Singleton<EntityRotateAroundGroup>.GetInstance().Register(this.OwnerExcelID, this.UID, data);
    return true;
  }

  public override bool OnExit()
  {
    Singleton<EntityRotateAroundGroup>.GetInstance().UnRegister(this.OwnerExcelID, this.UID);
    return true;
  }
}
