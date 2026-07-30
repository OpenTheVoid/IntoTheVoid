// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.SetAnimationState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("通用设置动画状态")]
public class SetAnimationState : Action
{
  public SetAnimationState.AnimStateType animType;
  public SharedFloat animDuration;
  private AIAnimatorMonitor m_Monitor;
  private BeUnit m_BeUnit;
  protected float StartTime;
  protected float WaitDuration;
  protected float PauseTime;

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
    this.WaitDuration = this.animDuration.Value;
    this.WaitDuration /= 1000f;
    switch (this.animType)
    {
      case SetAnimationState.AnimStateType.Interact1:
        this.m_Monitor.SetInteract(true, 1);
        break;
      case SetAnimationState.AnimStateType.Interact2:
        this.m_Monitor.SetInteract(true, 2);
        break;
      case SetAnimationState.AnimStateType.Interact3:
        this.m_Monitor.SetInteract(true, 3);
        break;
      case SetAnimationState.AnimStateType.Interact4:
        this.m_Monitor.SetInteract(true, 4);
        break;
      case SetAnimationState.AnimStateType.Interact5:
        this.m_Monitor.SetInteract(true, 5);
        break;
      case SetAnimationState.AnimStateType.Interact6:
        this.m_Monitor.SetInteract(true, 6);
        break;
    }
  }

  public override void OnEnd()
  {
    switch (this.animType)
    {
      case SetAnimationState.AnimStateType.Interact1:
        this.m_Monitor.SetInteract(false, 1);
        break;
      case SetAnimationState.AnimStateType.Interact2:
        this.m_Monitor.SetInteract(false, 2);
        break;
      case SetAnimationState.AnimStateType.Interact3:
        this.m_Monitor.SetInteract(false, 3);
        break;
      case SetAnimationState.AnimStateType.Interact4:
        this.m_Monitor.SetInteract(false, 4);
        break;
      case SetAnimationState.AnimStateType.Interact5:
        this.m_Monitor.SetInteract(false, 5);
        break;
      case SetAnimationState.AnimStateType.Interact6:
        this.m_Monitor.SetInteract(false, 6);
        break;
    }
  }

  public override TaskStatus OnUpdate()
  {
    return this.animDuration != null && (double) this.animDuration.Value > 0.0 && (double) this.StartTime + (double) this.WaitDuration < (double) Time.time ? TaskStatus.Success : TaskStatus.Running;
  }

  public override void OnPause(bool paused)
  {
    if (paused)
      this.PauseTime = Time.time;
    else
      this.StartTime += Time.time - this.PauseTime;
  }

  public enum AnimStateType
  {
    Interact1,
    Interact2,
    Interact3,
    Interact4,
    Interact5,
    Interact6,
  }
}
