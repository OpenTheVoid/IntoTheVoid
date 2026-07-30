// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeAIModifyTargetStateCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class BeAIModifyTargetStateCtrl : ModifyTargetStateBaseCtrl
{
  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    Modify_AIBInvisible modifyAibInvisible = ReferencePool.Acquire<Modify_AIBInvisible>();
    modifyAibInvisible.Init(beUnit);
    this.modifyList.Add((IModifyState) modifyAibInvisible);
    Modify_FalterFall modifyFalterFall = ReferencePool.Acquire<Modify_FalterFall>();
    modifyFalterFall.Init(beUnit);
    this.modifyList.Add((IModifyState) modifyFalterFall);
  }

  public override void ModifyState()
  {
    bool enable = !this.beUnit.HasState(StateFlag.StopAITree);
    if (this.beUnit.beObject is BeAIObject beObject)
      beObject.ChangeBehaviorTreeState(enable);
    base.ModifyState();
  }
}
