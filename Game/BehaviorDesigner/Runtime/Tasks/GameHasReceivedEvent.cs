// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GameHasReceivedEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("事件接收")]
[TaskCategory("RORCustom/Event")]
[TaskIcon("{SkinColor}HasReceivedEventIcon.png")]
public class GameHasReceivedEvent : Conditional
{
  public GameHasReceivedEvent.GameEnum eventName;
  private bool eventReceived;
  private bool registered;

  public override void OnStart()
  {
    if (this.registered)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent(this.eventName.ToString(), new System.Action(this.ReceivedEvent));
    this.registered = true;
  }

  public override TaskStatus OnUpdate()
  {
    return !this.eventReceived ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd()
  {
    if (this.eventReceived)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent(this.eventName.ToString(), new System.Action(this.ReceivedEvent));
      this.registered = false;
    }
    this.eventReceived = false;
  }

  private void ReceivedEvent() => this.eventReceived = true;

  private void ReceivedEvent(object arg1) => this.ReceivedEvent();

  private void ReceivedEvent(object arg1, object arg2) => this.ReceivedEvent();

  private void ReceivedEvent(object arg1, object arg2, object arg3) => this.ReceivedEvent();

  public override void OnBehaviorComplete()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent(this.eventName.ToString(), new System.Action(this.ReceivedEvent));
    this.eventReceived = false;
    this.registered = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.eventReceived = false;
    this.registered = false;
  }

  public enum GameEnum
  {
    Null,
    OnEnemyHit,
    OnEnemyHitByCharacter,
  }
}
