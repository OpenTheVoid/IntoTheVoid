// Decompiled with JetBrains decompiler
// Type: TaskInteractionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class TaskInteractionComponent : EntityComponentBase
{
  public ITaskInteractionLogic m_TaskTicker;

  public override void OnAwake(int uid) => this.m_TaskTicker?.OnAwake(uid);

  public override IComponent Copy()
  {
    TaskInteractionComponent interactionComponent = ReferencePool.Acquire<TaskInteractionComponent>();
    interactionComponent.m_TaskTicker = this.m_TaskTicker?.Copy();
    return (IComponent) interactionComponent;
  }

  public override void Clear()
  {
    ITaskInteractionLogic taskTicker = this.m_TaskTicker;
    if (taskTicker == null)
      return;
    ((IReference) taskTicker).Release();
  }

  public override bool OnEnter()
  {
    this.m_TaskTicker?.OnEnter(this);
    return true;
  }

  public override bool OnExit()
  {
    this.m_TaskTicker?.OnExit(this);
    return true;
  }
}
