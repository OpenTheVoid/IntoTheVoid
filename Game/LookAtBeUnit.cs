// Decompiled with JetBrains decompiler
// Type: LookAtBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class LookAtBeUnit : LookAtBase
{
  public SharedPBeUnit targetBeUnit;
  public SharedPInt keepTimer;

  public override void SafeSetReferenceID(int id)
  {
    base.SafeSetReferenceID(id);
    this.targetBeUnit?.SafeSetReferenceID(id);
    this.keepTimer?.SafeSetReferenceID(id);
  }

  public override ILookAt Copy()
  {
    LookAtBeUnit lookAtBeUnit = ReferencePool.Acquire<LookAtBeUnit>();
    lookAtBeUnit.targetBeUnit = this.targetBeUnit?.Copy();
    lookAtBeUnit.keepTimer = this.keepTimer?.Copy();
    lookAtBeUnit.angleSpeed = this.angleSpeed?.Copy();
    lookAtBeUnit.OnlyYAxis = this.OnlyYAxis?.Copy();
    return (ILookAt) lookAtBeUnit;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.targetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPInt keepTimer = this.keepTimer;
    if (keepTimer != null)
      ((IReference) keepTimer).Release();
    base.Clear();
  }

  public override void Invoke(SkillLookAtComponent com)
  {
    BeObject beObject = com.m_CasterObj;
    SkillUnitBase mSkillUnit = com.m_SkillUnit;
    int excelId = mSkillUnit != null ? mSkillUnit.ExcelID : 0;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject.gameObject == (UnityEngine.Object) null)
    {
      LogManager.LogError($"[LookAt] @SkillID{excelId} LookAtPos: CasterObj == null!");
    }
    else
    {
      if (this.targetBeUnit == null || this.targetBeUnit.Value == null || this.targetBeUnit.Value.Invalid())
        return;
      if (this.angleSpeed == null)
      {
        LogManager.LogError($"[LookAt] @SkillID{excelId} LookAtPos: angleSpeed == null!");
      }
      else
      {
        SharedPBool onlyYaxis = this.OnlyYAxis;
        bool lockY = (onlyYaxis != null ? (onlyYaxis.Value ? 1 : 0) : 0) != 0;
        Quaternion rotation = beObject.transform.rotation;
        Vector3 lookPos = this.targetBeUnit.Value.beObject.transform.position;
        Quaternion lookAtRotation = this.GetLookAtEuler(beObject.transform, lookPos, lockY);
        beObject.transform.rotation = rotation;
        float rotateAngle = Quaternion.Angle(rotation, lookAtRotation);
        float angleSpeedValue = this.angleSpeed.Value;
        float speed = angleSpeedValue / rotateAngle;
        SharedPInt keepTimer = this.keepTimer;
        this.timer = Timing.CallContinuously((keepTimer != null ? (float) keepTimer.Value : 0.0f) / 1000f, new Action(Update));

        void Update()
        {
          if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject.gameObject == (UnityEngine.Object) null || this.targetBeUnit == null || this.targetBeUnit.Value == null || this.targetBeUnit.Value.Invalid())
            return;
          beObject.transform.rotation = Quaternion.Slerp(beObject.transform.rotation, lookAtRotation, speed * Time.deltaTime);
          lookPos = this.targetBeUnit.Value.beObject.transform.position;
          lookAtRotation = this.GetLookAtEuler(beObject.transform, lookPos, lockY);
          rotateAngle = Quaternion.Angle(beObject.transform.rotation, lookAtRotation);
          speed = angleSpeedValue / rotateAngle;
        }
      }
    }
  }

  private Quaternion GetLookAtEuler(Transform originalObj, Vector3 targetPoint, bool lockY)
  {
    Vector3 vector3 = targetPoint - originalObj.position;
    if (lockY)
      vector3 = vector3.WithY(0.0f);
    return Quaternion.LookRotation(vector3);
  }
}
