// Decompiled with JetBrains decompiler
// Type: BuffGetBuffEventInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BuffGetBuffEventInfoComponent : BuffComponentBase
{
  public BuffTriggerEventType EventType;
  public SharedPBeUnit R_BuffTarget;
  public SharedPBeUnit R_BuffOriginalCreator;

  public override void EditorInit() => this.EventType = BuffTriggerEventType.AfterAddBuffOther;

  public override void OnAwake(int uid)
  {
    this.R_BuffTarget?.SafeSetReferenceID(uid);
    this.R_BuffOriginalCreator?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGetBuffEventInfoComponent eventInfoComponent = ReferencePool.Acquire<BuffGetBuffEventInfoComponent>();
    eventInfoComponent.EventType = this.EventType;
    eventInfoComponent.R_BuffTarget = this.R_BuffTarget?.Copy();
    eventInfoComponent.R_BuffOriginalCreator = this.R_BuffOriginalCreator?.Copy();
    return (IComponent) eventInfoComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit rBuffTarget = this.R_BuffTarget;
    if (rBuffTarget != null)
      ((IReference) rBuffTarget).Release();
    SharedPBeUnit buffOriginalCreator = this.R_BuffOriginalCreator;
    if (buffOriginalCreator == null)
      return;
    ((IReference) buffOriginalCreator).Release();
  }

  public override bool OnEnter()
  {
    EventParams.BuffUnitCache buffUnitCache;
    if (!this.m_Buff.TryGetEventArg<EventParams.BuffUnitCache>(this.EventType, out buffUnitCache))
    {
      LogManager.LogError($"{this.m_Buff.ExcelID}:Buff有关的条件判定(Buff限定) 触发 {this.EventType} 时并没有 Buff 数据保存");
      return false;
    }
    this.R_BuffTarget?.SetValue(buffUnitCache.Buff?.Target as BeUnit);
    this.R_BuffOriginalCreator?.SetValue(buffUnitCache.Buff?.OriginalCreator);
    return true;
  }

  public override bool OnExit() => true;
}
