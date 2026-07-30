// Decompiled with JetBrains decompiler
// Type: LookAtPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class LookAtPoint : LookAtBase
{
  public SharedPVector3 lookAtPoint;

  public override void SafeSetReferenceID(int id)
  {
    base.SafeSetReferenceID(id);
    this.lookAtPoint?.SafeSetReferenceID(id);
  }

  public override ILookAt Copy()
  {
    LookAtPoint lookAtPoint = ReferencePool.Acquire<LookAtPoint>();
    lookAtPoint.lookAtPoint = this.lookAtPoint?.Copy();
    lookAtPoint.angleSpeed = this.angleSpeed?.Copy();
    lookAtPoint.OnlyYAxis = this.OnlyYAxis?.Copy();
    return (ILookAt) lookAtPoint;
  }

  public override void Clear()
  {
    SharedPVector3 lookAtPoint = this.lookAtPoint;
    if (lookAtPoint != null)
      ((IReference) lookAtPoint).Release();
    base.Clear();
  }

  public override void Invoke(SkillLookAtComponent com)
  {
    BeObject beObject = com.m_CasterObj;
    SkillUnitBase mSkillUnit = com.m_SkillUnit;
    int skillID = mSkillUnit != null ? mSkillUnit.ExcelID : 0;
    if (this.lookAtPoint == null)
      LogManager.LogError($"[LookAt] @SkillID{skillID} LookAtPos: Pos == null!");
    else if (this.angleSpeed == null)
      LogManager.LogError($"[LookAt] @SkillID{skillID}  LookAtPos: angleSpeed == null!");
    else if ((Object) beObject == (Object) null)
    {
      LogManager.LogError($"[LookAt] @SkillID{skillID} LookAtPos: beObject == null!");
    }
    else
    {
      Vector3 vector3 = this.lookAtPoint.Value;
      float duration = Vector3.Angle(vector3, beObject.transform.forward) / this.angleSpeed.Value;
      float rotateX = beObject.transform.eulerAngles.x;
      float rotateZ = beObject.transform.eulerAngles.z;
      TweenSettingsExtensions.OnUpdate<Tweener>(ShortcutExtensions.DOLookAt(beObject.transform, vector3, duration), (TweenCallback) (() =>
      {
        if ((Object) beObject == (Object) null)
          LogManager.LogError($"[LookAt] @SkillID{skillID} LookAtPos: beObject == null!");
        else
          beObject.transform.eulerAngles = new Vector3(rotateX, beObject.transform.eulerAngles.y, rotateZ);
      }));
    }
  }
}
