// Decompiled with JetBrains decompiler
// Type: SkillFixedPositionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class SkillFixedPositionComponent : SkillComponentBase
{
  public SharedPInt LifeTime;
  public SharedPBool LookAtTarget;
  private CoroutineHandle _timer;
  private CampType _camp;

  public override void OnAwake(int uid)
  {
    this.LifeTime?.SafeSetReferenceID(uid);
    this.LookAtTarget?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    return (IComponent) new SkillFixedPositionComponent()
    {
      LifeTime = this.LifeTime?.Copy(),
      LookAtTarget = this.LookAtTarget?.Copy()
    };
  }

  public override void Clear()
  {
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPBool lookAtTarget = this.LookAtTarget;
    if (lookAtTarget == null)
      return;
    ((IReference) lookAtTarget).Release();
  }

  public override bool OnEnter()
  {
    Action action = (Action) null;
    if (this.LookAtTarget != null && this.LookAtTarget.Value)
      action = (Action) (() =>
      {
        BeUnit attackTarget = this.m_CasterObj.GetAttackTarget();
        if (attackTarget == null || attackTarget.Invalid())
          return;
        this.m_CasterObj.transform.LookAt(attackTarget.beObject.transform);
      });
    this._camp = this.m_Caster.Camp;
    switch (this._camp)
    {
      case CampType.Char:
        if (this.m_CasterObj is CharacterObject mCasterObj1)
        {
          UltimateCharacterLocomotion characterLocomotion = mCasterObj1.CharacterLocomotion;
          characterLocomotion.UseGravity = false;
          characterLocomotion.GravityAmount = 0.0f;
          mCasterObj1.beUnit.AddState(StateFlag.BlockSkill | StateFlag.BlockInputMove | StateFlag.BlockInputJump);
          this._timer = action == null ? Timing.CallDelayed((float) this.LifeTime.Value / 1000f, new Action(this.Complete)) : Timing.CallPeriodically((float) this.LifeTime.Value / 1000f, 0.0f, action, MEC.Segment.Update, new Action(this.Complete));
        }
        return false;
      case CampType.Enemy:
        RichAI ai = this.m_CasterObj is EnemyObject mCasterObj2 ? mCasterObj2.AI : (RichAI) null;
        if (ai == null)
          return false;
        ai.StopMove();
        this._timer = action == null ? Timing.CallDelayed((float) this.LifeTime.Value / 1000f, new Action(this.Complete)) : Timing.CallPeriodically((float) this.LifeTime.Value / 1000f, 0.0f, action, MEC.Segment.Update, new Action(this.Complete));
        return false;
      default:
        return base.OnEnter();
    }
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    this.Complete();
    return base.OnExit();
  }

  private void Complete()
  {
    if (this._camp == CampType.Char)
    {
      if (!(this.m_CasterObj is CharacterObject mCasterObj))
        return;
      UltimateCharacterLocomotion characterLocomotion = mCasterObj.CharacterLocomotion;
      mCasterObj.beUnit.RemoveState(StateFlag.BlockSkill | StateFlag.BlockInputMove | StateFlag.BlockInputJump);
      characterLocomotion.UseGravity = true;
    }
    else
    {
      RichAI ai = this.m_CasterObj is EnemyObject mCasterObj ? mCasterObj.AI : (RichAI) null;
      if (ai == null)
        return;
      ai.canMove = true;
    }
  }
}
