// Decompiled with JetBrains decompiler
// Type: DrawIndicatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPS.RunTime.Tools;

#nullable disable
public class DrawIndicatorComponent : SkillComponentBase
{
  public SkillUnitBase.IndicatorType mIndicatorType;
  public SharedPVector3 mTarget;
  public SharedPVector3 mStart;
  public SharedPFloat mWidthMult;
  public int mSplineID;
  public SharedPFloat mAngle;
  public SharedPFloat mGravity;
  public SharedPFloat mTargetAnchor;
  public SharedPFloat mRotZ;
  public SharedPFloat mXYScale = new SharedPFloat();
  public SharedPFloat mDomeScale;

  public override void OnAwake(int uid)
  {
    this.mTarget?.SafeSetReferenceID(uid);
    this.mStart?.SafeSetReferenceID(uid);
    this.mTargetAnchor?.SafeSetReferenceID(uid);
    this.mRotZ?.SafeSetReferenceID(uid);
    this.mXYScale?.SafeSetReferenceID(uid);
    this.mWidthMult?.SafeSetReferenceID(uid);
    this.mDomeScale?.SafeSetReferenceID(uid);
    this.mAngle?.SafeSetReferenceID(uid);
    this.mGravity?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DrawIndicatorComponent indicatorComponent = ReferencePool.Acquire<DrawIndicatorComponent>();
    indicatorComponent.mIndicatorType = this.mIndicatorType;
    indicatorComponent.mSplineID = this.mSplineID;
    indicatorComponent.mTarget = this.mTarget?.Copy();
    indicatorComponent.mStart = this.mStart?.Copy();
    indicatorComponent.mTargetAnchor = this.mTargetAnchor?.Copy();
    indicatorComponent.mRotZ = this.mRotZ?.Copy();
    indicatorComponent.mXYScale = this.mXYScale?.Copy();
    indicatorComponent.mWidthMult = this.mWidthMult?.Copy();
    indicatorComponent.mDomeScale = this.mDomeScale?.Copy();
    indicatorComponent.mAngle = this.mAngle?.Copy();
    indicatorComponent.mGravity = this.mGravity?.Copy();
    return (IComponent) indicatorComponent;
  }

  public override void Clear()
  {
    SharedPVector3 mTarget = this.mTarget;
    if (mTarget != null)
      ((IReference) mTarget).Release();
    SharedPVector3 mStart = this.mStart;
    if (mStart != null)
      ((IReference) mStart).Release();
    SharedPFloat mTargetAnchor = this.mTargetAnchor;
    if (mTargetAnchor != null)
      ((IReference) mTargetAnchor).Release();
    SharedPFloat mRotZ = this.mRotZ;
    if (mRotZ != null)
      ((IReference) mRotZ).Release();
    SharedPFloat mXyScale = this.mXYScale;
    if (mXyScale != null)
      ((IReference) mXyScale).Release();
    SharedPFloat mWidthMult = this.mWidthMult;
    if (mWidthMult != null)
      ((IReference) mWidthMult).Release();
    SharedPFloat mDomeScale = this.mDomeScale;
    if (mDomeScale != null)
      ((IReference) mDomeScale).Release();
    SharedPFloat mAngle = this.mAngle;
    if (mAngle != null)
      ((IReference) mAngle).Release();
    SharedPFloat mGravity = this.mGravity;
    if (mGravity == null)
      return;
    ((IReference) mGravity).Release();
  }

  public override bool OnEnter()
  {
    if ((this.mIndicatorType & SkillUnitBase.IndicatorType.Parabola) == SkillUnitBase.IndicatorType.Parabola && (this.mIndicatorType & SkillUnitBase.IndicatorType.Curve) == SkillUnitBase.IndicatorType.Curve)
    {
      LogManager.LogError($"技能_{this.m_SkillUnit.ExcelID} 的绘制指示器组件，在同时绘制曲线以及抛物线！");
      return true;
    }
    if ((this.mIndicatorType & SkillUnitBase.IndicatorType.Curve) == SkillUnitBase.IndicatorType.Curve)
      this.m_SkillUnit.UpdateTrajectoryInfo(this.mSplineID, this.mStart.Value, this.mTarget.Value, this.mTargetAnchor.Value, this.mRotZ.Value, this.mXYScale.Value, this.mWidthMult.Value);
    if ((this.mIndicatorType & SkillUnitBase.IndicatorType.Parabola) == SkillUnitBase.IndicatorType.Parabola)
      this.m_SkillUnit.UpdateParabolaInfo(this.mStart.Value, this.mTarget.Value, this.mAngle.Value, this.mGravity.Value, this.mWidthMult.Value);
    if ((this.mIndicatorType & SkillUnitBase.IndicatorType.Dome) == SkillUnitBase.IndicatorType.Dome)
      this.m_SkillUnit.UpdateDomeInfo(this.mStart.Value, this.mTarget.Value, this.mDomeScale.Value);
    return true;
  }

  public override bool OnExit()
  {
    this.m_SkillUnit.Reset();
    return true;
  }
}
