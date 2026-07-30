// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Wait
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("通用基础等待组件")]
[TaskIcon("{SkinColor}WaitIcon.png")]
public class Wait : Action
{
  [Tooltip("不需要更新动画")]
  public SharedBool DontUpdateAnimator;
  [Tooltip("技能组配置技能序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [Tooltip("更新移动动画方式,0 move 1 run")]
  public SharedInt MoveOrRun;
  [Tooltip("随机范围上限(需要type为Random生效)")]
  public SharedInt randomWaitMax = (SharedInt) 1;
  [Tooltip("随机范围下限(需要type为Random生效)")]
  public SharedInt randomWaitMin = (SharedInt) 1;
  [Tooltip("CD时间配置类型")]
  public Wait.WaitTimeEnum type;
  [Tooltip("等待时间(需要type为Fixed时指定生效)")]
  public SharedInt waitTime = (SharedInt) 1;
  protected float PauseTime;
  protected float StartTime;
  protected float WaitDuration;
  private AIAnimatorMonitor m_Monitor;
  private BeUnit m_BeUnit;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
    this.m_Monitor = this.gameObject.GetComponent<AIAnimatorMonitor>();
    if (!((Object) this.m_Monitor == (Object) null))
      return;
    LogManager.LogError($"单位{this.m_BeUnit.ExcelID} name{this.m_BeUnit.beObject.name} 缺少组件 animatormonitor");
  }

  public override void OnStart()
  {
    this.StartTime = Time.time;
    if (this.type == Wait.WaitTimeEnum.Random)
      this.waitTime = (SharedInt) Random.Range(this.randomWaitMin.Value, this.randomWaitMax.Value);
    this.WaitDuration = (float) this.waitTime.Value;
    this.WaitDuration /= 1000f;
    SharedBool dontUpdateAnimator = this.DontUpdateAnimator;
    bool flag = dontUpdateAnimator != null && dontUpdateAnimator.Value;
    if (this.m_BeUnit == null || flag)
      return;
    this.m_Monitor.SetHorizontalMovementParameter(0.0f);
    this.m_Monitor.SetForwardMovementParameter(0.0f);
    SharedInt moveOrRun = this.MoveOrRun;
    switch (moveOrRun != null ? moveOrRun.Value : 0)
    {
      case 0:
        this.m_Monitor.RemoveAnimatorState(AnimatorMonitor.AnimatorState.InRunning);
        this.m_Monitor.AddAnimatorState(AnimatorMonitor.AnimatorState.InMoving);
        break;
      case 1:
        this.m_Monitor.RemoveAnimatorState(AnimatorMonitor.AnimatorState.InMoving);
        this.m_Monitor.AddAnimatorState(AnimatorMonitor.AnimatorState.InRunning);
        break;
    }
  }

  public override TaskStatus OnUpdate()
  {
    return (double) this.StartTime + (double) this.WaitDuration < (double) Time.time ? TaskStatus.Success : TaskStatus.Running;
  }

  public override void OnPause(bool paused)
  {
    if (paused)
      this.PauseTime = Time.time;
    else
      this.StartTime += Time.time - this.PauseTime;
  }

  public override void OnReset()
  {
    this.waitTime = (SharedInt) 1;
    this.randomWaitMin = (SharedInt) 1;
    this.randomWaitMax = (SharedInt) 1;
  }

  public enum WaitTimeEnum
  {
    Fixed,
    Random,
    Attr,
    IndexedSkill,
  }
}
