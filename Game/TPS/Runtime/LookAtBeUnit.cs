// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LookAtBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class LookAtBeUnit : LookAtBase
{
  public SkillDynamicBeUnit targetBeUnit;
  public int keepTimer;
  private BeObject _beObject;
  private Quaternion lookAtRotation;
  private float speed;
  private Vector3 lookPos;
  private float rotateAngle;
  private float angleSpeedValue;
  private BeUnit _targetBeUnit;
  private RichAI _richAI;
  private bool _enableRotation;

  public override void StartFrame(SkillUnitBase skillUnit)
  {
    this.SkillUnit = skillUnit;
    this._targetBeUnit = this.targetBeUnit.GetValue(skillUnit.ExcelID, skillUnit.UID);
    this._beObject = skillUnit.OriginalCreator.beObject;
    this._richAI = this._beObject.GetComponent<RichAI>();
    if ((Object) this._richAI != (Object) null)
    {
      this._enableRotation = this._richAI.enableRotation;
      this._richAI.enableRotation = false;
    }
    int excelId = skillUnit != null ? skillUnit.ExcelID : 0;
    if ((Object) this._beObject == (Object) null || (Object) this._beObject.gameObject == (Object) null)
    {
      LogManager.LogError($"[LookAt] @SkillID{excelId} LookAtPos: CasterObj == null!");
    }
    else
    {
      if (this._targetBeUnit == null || this._targetBeUnit == null || this._targetBeUnit.Invalid())
        return;
      Quaternion rotation = this._beObject.transform.rotation;
      this.lookPos = this._targetBeUnit.beObject.transform.position;
      this.lookAtRotation = this.GetLookAtEuler(this._beObject.transform, this.lookPos, this.OnlyYAxis);
      this._beObject.transform.rotation = rotation;
      this.rotateAngle = Quaternion.Angle(rotation, this.lookAtRotation);
      this.angleSpeedValue = this.angleSpeed;
      this.speed = this.angleSpeedValue / this.rotateAngle;
      double num = (double) this.keepTimer / 1000.0;
    }
  }

  public override void Update()
  {
    if ((Object) this._beObject == (Object) null || (Object) this._beObject.gameObject == (Object) null || this._targetBeUnit == null || this._targetBeUnit == null || this._targetBeUnit.Invalid())
      return;
    this.lookPos = this._targetBeUnit.beObject.transform.position;
    this.lookAtRotation = this.GetLookAtEuler(this._beObject.transform, this.lookPos, this.OnlyYAxis);
    this.rotateAngle = Quaternion.Angle(this._beObject.transform.rotation, this.lookAtRotation);
    this.speed = this.angleSpeedValue / this.rotateAngle;
    this._beObject.transform.rotation = Quaternion.Slerp(this._beObject.transform.rotation, this.lookAtRotation, this.speed * Time.deltaTime);
  }

  private Quaternion GetLookAtEuler(Transform originalObj, Vector3 targetPoint, bool lockY)
  {
    Vector3 vector3 = targetPoint - originalObj.position;
    if (lockY)
      vector3 = vector3.WithY(0.0f);
    return Quaternion.LookRotation(vector3);
  }

  public override void EndFrame()
  {
    if (!((Object) this._richAI != (Object) null))
      return;
    this._richAI.enableRotation = this._enableRotation;
  }
}
