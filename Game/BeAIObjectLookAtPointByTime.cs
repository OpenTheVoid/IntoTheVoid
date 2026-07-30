// Decompiled with JetBrains decompiler
// Type: BeAIObjectLookAtPointByTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Pathfinding;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
public class BeAIObjectLookAtPointByTime : LookAtBase
{
  public SharedPVector3 lookAtPoint;
  public SharedPFloat duration;
  public SharedPBool disableRichAIRotation;
  private Quaternion originalRotation;
  private float startTime;
  private bool isRotating;
  private float totalTime;
  private float rotateTime;
  private Quaternion startRotation;
  private Quaternion targetRotation;
  private BeObject targetBeObject;
  protected RichAI richAI;
  protected bool originalEnableRotation;

  public override void SafeSetReferenceID(int id)
  {
    base.SafeSetReferenceID(id);
    this.lookAtPoint?.SafeSetReferenceID(id);
    this.duration?.SafeSetReferenceID(id);
    this.disableRichAIRotation?.SafeSetReferenceID(id);
  }

  public override ILookAt Copy()
  {
    BeAIObjectLookAtPointByTime lookAtPointByTime = ReferencePool.Acquire<BeAIObjectLookAtPointByTime>();
    lookAtPointByTime.lookAtPoint = this.lookAtPoint?.Copy();
    lookAtPointByTime.angleSpeed = this.angleSpeed?.Copy();
    lookAtPointByTime.OnlyYAxis = this.OnlyYAxis?.Copy();
    lookAtPointByTime.duration = this.duration?.Copy();
    lookAtPointByTime.disableRichAIRotation = this.disableRichAIRotation?.Copy();
    return (ILookAt) lookAtPointByTime;
  }

  public override void Clear()
  {
    SharedPVector3 lookAtPoint = this.lookAtPoint;
    if (lookAtPoint != null)
      ((IReference) lookAtPoint).Release();
    SharedPFloat duration = this.duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPBool disableRichAiRotation = this.disableRichAIRotation;
    if (disableRichAiRotation != null)
      ((IReference) disableRichAiRotation).Release();
    base.Clear();
  }

  public override void Invoke(SkillLookAtComponent com)
  {
    BeObject mCasterObj = com.m_CasterObj;
    SkillUnitBase mSkillUnit = com.m_SkillUnit;
    int excelId = mSkillUnit != null ? mSkillUnit.ExcelID : 0;
    if (this.lookAtPoint == null)
      LogManager.LogError($"[LookAt] @SkillID{excelId} BeAIObjectLookAtPointByTime: Point == null!");
    else if (this.angleSpeed == null)
      LogManager.LogError($"[LookAt] @SkillID{excelId} BeAIObjectLookAtPointByTime: angleSpeed == null!");
    else if (this.duration == null)
    {
      LogManager.LogError($"[LookAt] @SkillID{excelId} BeAIObjectLookAtPointByTime: duration == null!");
    }
    else
    {
      this.targetBeObject = mCasterObj;
      this.originalRotation = mCasterObj.transform.rotation;
      this.startTime = Time.time;
      this.isRotating = true;
      this.totalTime = 0.0f;
      this.rotateTime = this.duration.Value / 1000f;
      Vector3 forward = this.lookAtPoint.Value - mCasterObj.transform.position;
      if (this.OnlyYAxis != null && this.OnlyYAxis.Value)
        forward.y = 0.0f;
      if ((double) forward.sqrMagnitude < 1.0 / 1000.0)
      {
        this.isRotating = false;
      }
      else
      {
        this.startRotation = mCasterObj.transform.rotation;
        this.targetRotation = Quaternion.LookRotation(forward);
        if (this.OnlyYAxis != null && this.OnlyYAxis.Value)
          this.targetRotation = Quaternion.Euler(this.targetRotation.eulerAngles with
          {
            x = this.startRotation.eulerAngles.x,
            z = this.startRotation.eulerAngles.z
          });
        this.DisableRichAIRotation(mCasterObj);
        this.timer = Timing.CallContinuously((float) int.MaxValue, new Action(this.UpdateRotation));
      }
    }
  }

  private void UpdateRotation()
  {
    if ((UnityEngine.Object) this.targetBeObject == (UnityEngine.Object) null || !this.isRotating)
    {
      this.RestoreRichAIRotation();
      Timing.KillCoroutines(this.timer);
    }
    else
    {
      this.totalTime += Time.deltaTime;
      if ((double) this.totalTime < (double) this.rotateTime)
      {
        ((AIBase) this.richAI).rotation = Quaternion.Slerp(this.startRotation, this.targetRotation, this.totalTime / this.rotateTime);
        this.targetBeObject.transform.rotation = ((AIBase) this.richAI).rotation;
      }
      else
      {
        ((AIBase) this.richAI).rotation = this.targetRotation;
        this.targetBeObject.transform.rotation = ((AIBase) this.richAI).rotation;
        this.isRotating = false;
      }
    }
  }

  protected void DisableRichAIRotation(BeObject beObject)
  {
    SharedPBool disableRichAiRotation = this.disableRichAIRotation;
    if ((disableRichAiRotation != null ? (disableRichAiRotation.Value ? 1 : 0) : 0) == 0 || !((UnityEngine.Object) beObject != (UnityEngine.Object) null))
      return;
    this.richAI = beObject.GetComponent<RichAI>();
    if (!((UnityEngine.Object) this.richAI != (UnityEngine.Object) null))
      return;
    this.originalEnableRotation = this.richAI.updateRotation;
    this.richAI.updateRotation = false;
  }

  protected void RestoreRichAIRotation()
  {
    SharedPBool disableRichAiRotation = this.disableRichAIRotation;
    if ((disableRichAiRotation != null ? (disableRichAiRotation.Value ? 1 : 0) : 0) == 0 || !((UnityEngine.Object) this.richAI != (UnityEngine.Object) null))
      return;
    this.richAI.updateRotation = this.originalEnableRotation;
    this.richAI = (RichAI) null;
  }

  public override void OnExit()
  {
    this.RestoreRichAIRotation();
    Timing.KillCoroutines(this.timer);
    base.OnExit();
  }
}
