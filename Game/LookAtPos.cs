// Decompiled with JetBrains decompiler
// Type: LookAtPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class LookAtPos : LookAtBase
{
  public SharedPVector3 lookAtDir;

  public override void SafeSetReferenceID(int id)
  {
    base.SafeSetReferenceID(id);
    this.lookAtDir?.SafeSetReferenceID(id);
  }

  public override ILookAt Copy()
  {
    LookAtPos lookAtPos = ReferencePool.Acquire<LookAtPos>();
    lookAtPos.lookAtDir = this.lookAtDir?.Copy();
    lookAtPos.angleSpeed = this.angleSpeed?.Copy();
    lookAtPos.OnlyYAxis = this.OnlyYAxis?.Copy();
    return (ILookAt) lookAtPos;
  }

  public override void Clear()
  {
    SharedPVector3 lookAtDir = this.lookAtDir;
    if (lookAtDir != null)
      ((IReference) lookAtDir).Release();
    base.Clear();
  }

  public override void Invoke(SkillLookAtComponent com)
  {
    BeObject beObject = com.m_CasterObj;
    SkillUnitBase mSkillUnit = com.m_SkillUnit;
    int excelId = mSkillUnit != null ? mSkillUnit.ExcelID : 0;
    if (this.lookAtDir == null)
      LogManager.LogError($"[LookAt] @SkillID{excelId} LookAtPos: Pos == null!");
    else if (this.angleSpeed == null)
    {
      LogManager.LogError($"[LookAt] @SkillID{excelId}  LookAtPos: angleSpeed == null!");
    }
    else
    {
      Vector3 vector3 = beObject.transform.position + this.lookAtDir.Value * 10f;
      float duration = Vector3.Angle(vector3, beObject.transform.forward) / this.angleSpeed.Value;
      float rotateX = beObject.transform.eulerAngles.x;
      float rotateZ = beObject.transform.eulerAngles.z;
      TweenSettingsExtensions.OnUpdate<Tweener>(ShortcutExtensions.DOLookAt(beObject.transform, vector3, duration), (TweenCallback) (() => beObject.transform.eulerAngles = new Vector3(rotateX, beObject.transform.eulerAngles.y, rotateZ)));
    }
  }
}
