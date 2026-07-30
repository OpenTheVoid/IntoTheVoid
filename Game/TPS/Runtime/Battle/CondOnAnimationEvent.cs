// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnAnimationEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnAnimationEvent : ConditionBase
{
  public int AnimationType;
  public int EventIndex;

  public override void OnAwake(int uid)
  {
  }

  public override void Clear()
  {
  }

  public override IConditionComponent Copy()
  {
    CondOnAnimationEvent onAnimationEvent = ReferencePool.Acquire<CondOnAnimationEvent>();
    onAnimationEvent.AnimationType = this.AnimationType;
    onAnimationEvent.EventIndex = this.EventIndex;
    return (IConditionComponent) onAnimationEvent;
  }

  public override bool OnCondition()
  {
    if (this.beUnit is BuffUnit beUnit1)
    {
      EventParams.AnimationEventArg animationEventArg;
      if (beUnit1.TryGetEventArg<EventParams.AnimationEventArg>(BuffTriggerEventType.BuffAnimationEvent, out animationEventArg))
        return animationEventArg.AnimationType == this.AnimationType && animationEventArg.EventIndex == this.EventIndex;
      LogManager.LogError("BuffUnit CondOnAttrValueChange 未获取到数据！！" + beUnit1.ExcelID.ToString());
    }
    if (this.beUnit is EntityUnit beUnit2)
      LogManager.LogError("entityUnit 不支持 未获取到数据！！ CondOnAnimationEvent" + beUnit2.ExcelID.ToString());
    LogManager.LogError("CondOnAttrValueChange 只支持buff组件！！" + this.beUnit.ExcelID.ToString());
    return false;
  }
}
