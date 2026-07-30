// Decompiled with JetBrains decompiler
// Type: LookAtPointByTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class LookAtPointByTime : LookAtBase
{
  public SharedPVector3 lookAtPoint;
  public SharedPInt rotateTime;
  private Tweener tween;

  public override void SafeSetReferenceID(int id)
  {
    base.SafeSetReferenceID(id);
    this.lookAtPoint?.SafeSetReferenceID(id);
    this.rotateTime?.SafeSetReferenceID(id);
  }

  public override ILookAt Copy()
  {
    LookAtPointByTime lookAtPointByTime = ReferencePool.Acquire<LookAtPointByTime>();
    lookAtPointByTime.lookAtPoint = this.lookAtPoint?.Copy();
    lookAtPointByTime.rotateTime = this.rotateTime?.Copy();
    lookAtPointByTime.angleSpeed = this.angleSpeed?.Copy();
    lookAtPointByTime.OnlyYAxis = this.OnlyYAxis?.Copy();
    return (ILookAt) lookAtPointByTime;
  }

  public override void Clear()
  {
    SharedPVector3 lookAtPoint = this.lookAtPoint;
    if (lookAtPoint != null)
      ((IReference) lookAtPoint).Release();
    SharedPInt rotateTime = this.rotateTime;
    if (rotateTime != null)
      ((IReference) rotateTime).Release();
    base.Clear();
  }

  public override void OnExit()
  {
    if (this.tween != null && TweenExtensions.IsActive((Tween) this.tween))
      TweenExtensions.Kill((Tween) this.tween);
    this.tween = (Tweener) null;
    base.OnExit();
  }

  public override void Invoke(SkillLookAtComponent com)
  {
    BeObject beObject = com.m_CasterObj;
    SkillUnitBase mSkillUnit = com.m_SkillUnit;
    int skillID = mSkillUnit != null ? mSkillUnit.ExcelID : 0;
    if (this.lookAtPoint == null)
      LogManager.LogError($"[LookAt] @SkillID{skillID} LookAtPointByTime: Pos == null!");
    else if ((Object) beObject == (Object) null)
    {
      LogManager.LogError($"[LookAt] @SkillID{skillID} LookAtPointByTime: beObject == null!");
    }
    else
    {
      Vector3 vector3 = this.lookAtPoint.Value;
      SharedPInt rotateTime = this.rotateTime;
      float duration = (rotateTime != null ? (float) rotateTime.GetValue() : 0.0f) / 1000f;
      float rotateX = beObject.transform.eulerAngles.x;
      float rotateZ = beObject.transform.eulerAngles.z;
      if ((double) duration > 0.0)
      {
        this.tween = TweenSettingsExtensions.OnUpdate<Tweener>(ShortcutExtensions.DOLookAt(beObject.transform, vector3, duration), (TweenCallback) (() =>
        {
          if ((Object) beObject == (Object) null)
            LogManager.LogError($"[LookAt] @SkillID{skillID} LookAtPointByTime: beObject == null!");
          else
            beObject.transform.eulerAngles = new Vector3(rotateX, beObject.transform.eulerAngles.y, rotateZ);
        }));
      }
      else
      {
        Quaternion lookAtEuler = this.GetLookAtEuler(beObject.transform, vector3, true);
        beObject.transform.eulerAngles = new Vector3(rotateX, lookAtEuler.eulerAngles.y, rotateZ);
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
