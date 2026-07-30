// Decompiled with JetBrains decompiler
// Type: BoomerangComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPS.RunTime.Spline;

#nullable disable
public class BoomerangComponent : EntityComponentBase
{
  public SplineMoveComponent MoveTo;
  public SharedPFloat m_HoverMilliSec;
  public CommonGetPosAndRotationComponent UpdatePos;
  public SplineMoveComponent MoveBack;
  public SharedPFloat R_Duration;
  private CoroutineHandle moveToHandle;
  private CoroutineHandle moveBackHandle;
  private float timer2;
  private float timer3;

  public override void OnAwake(int uid)
  {
    if (this.MoveTo != null)
    {
      this.MoveTo.UID = uid;
      this.MoveTo.OwnerExcelID = this.OwnerExcelID;
      this.MoveTo?.OnAwake(uid);
    }
    this.m_HoverMilliSec?.SafeSetReferenceID(uid);
    if (this.MoveBack != null)
    {
      this.MoveBack.UID = uid;
      this.MoveBack.OwnerExcelID = this.OwnerExcelID;
      this.MoveBack.Type = this.Type;
      this.MoveBack?.OnAwake(uid);
    }
    this.R_Duration?.SafeSetReferenceID(uid);
    if (this.UpdatePos == null)
      return;
    this.UpdatePos.UID = uid;
    this.UpdatePos.OwnerExcelID = this.OwnerExcelID;
    this.UpdatePos.Type = this.Type;
    this.UpdatePos.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    BoomerangComponent boomerangComponent = ReferencePool.Acquire<BoomerangComponent>();
    boomerangComponent.MoveTo = (SplineMoveComponent) this.MoveTo?.Copy();
    boomerangComponent.m_HoverMilliSec = this.m_HoverMilliSec?.Copy();
    boomerangComponent.MoveBack = (SplineMoveComponent) this.MoveBack?.Copy();
    boomerangComponent.R_Duration = this.R_Duration?.Copy();
    boomerangComponent.UpdatePos = (CommonGetPosAndRotationComponent) this.UpdatePos?.Copy();
    return (IComponent) boomerangComponent;
  }

  public override void Clear()
  {
    SplineMoveComponent moveTo = this.MoveTo;
    if (moveTo != null)
      ((IReference) moveTo).Release();
    SplineMoveComponent moveBack = this.MoveBack;
    if (moveBack != null)
      ((IReference) moveBack).Release();
    SharedPFloat hoverMilliSec = this.m_HoverMilliSec;
    if (hoverMilliSec != null)
      ((IReference) hoverMilliSec).Release();
    SharedPFloat rDuration = this.R_Duration;
    if (rDuration != null)
      ((IReference) rDuration).Release();
    this.UpdatePos?.Release();
  }

  public override bool OnEnter()
  {
    this.MoveTo?.OnEnter();
    SplineMoveComponent moveTo = this.MoveTo;
    float num = moveTo != null ? moveTo.CalDuration() : 0.0f;
    SharedPFloat hoverMilliSec = this.m_HoverMilliSec;
    this.timer2 = hoverMilliSec != null ? hoverMilliSec.Value : 0.0f;
    SplineMoveComponent moveBack = this.MoveBack;
    this.timer3 = moveBack != null ? moveBack.CalDuration() : 0.0f;
    this.R_Duration?.SetValue(num + this.timer2 + this.timer3);
    this.moveToHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.MoveToUpdate), MEC.Segment.FixedUpdate);
    return true;
  }

  private void MoveToUpdate()
  {
    if (this.m_Entity == null)
      return;
    JobSplineData? jobSplineData1 = Singleton<SplineManager>.GetInstance().GetJobSplineData(this.UID);
    if (!jobSplineData1.HasValue)
      return;
    JobSplineData jobSplineData2 = jobSplineData1.Value;
    if (jobSplineData2.reachTarget == (byte) 1)
      this.timer2 -= Timing.DeltaTime * 1000f;
    jobSplineData2 = jobSplineData1.Value;
    if (jobSplineData2.reachTarget != (byte) 1 || (double) this.timer2 > 0.0)
      return;
    Timing.KillCoroutines(this.moveToHandle);
    this.moveBackHandle = Timing.CallContinuously((float) int.MaxValue, new Action(this.MoveBackUpdate), MEC.Segment.FixedUpdate);
  }

  private void MoveBackUpdate()
  {
    if (this.m_Entity == null)
      return;
    this.UpdatePos?.OnEnter();
    JobSplineData? jobSplineData = Singleton<SplineManager>.GetInstance().GetJobSplineData(this.UID);
    if (!jobSplineData.HasValue)
      return;
    if ((double) this.timer3 <= 0.0 && jobSplineData.Value.reachTarget == (byte) 1)
    {
      Timing.KillCoroutines(this.moveBackHandle);
      this.m_Entity.SetDestroyed();
    }
    else
      this.MoveBack?.OnEnter();
    this.timer3 -= Timing.DeltaTime * 1000f;
  }

  public override bool OnExit()
  {
    Singleton<SplineManager>.GetInstance().CloseSpline(this.UID);
    Timing.KillCoroutines(this.moveToHandle);
    Timing.KillCoroutines(this.moveBackHandle);
    return true;
  }
}
