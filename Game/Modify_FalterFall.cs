// Decompiled with JetBrains decompiler
// Type: Modify_FalterFall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Modify_FalterFall : OnStateChangeTrigger
{
  protected BeUnit beUnit;

  public virtual void Init(BeUnit beUnit) => this.beUnit = beUnit;

  protected override bool CurState => this.beUnit.HasState(StateFlag.FalterFall);

  public override void OnChange(bool curState)
  {
    AnimatorMonitor animatorMonitor = this.beUnit.beObject.AnimatorMonitor;
    if (!(bool) (Object) animatorMonitor)
      return;
    if (curState)
    {
      AnimStateController component = this.beUnit.beObject.GetComponent<AnimStateController>();
      if ((bool) (Object) component)
      {
        component.Pause();
        animatorMonitor.TimeScale = 0.0f;
      }
      if (!animatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InJump))
        return;
      animatorMonitor.SetFall(true);
    }
    else
    {
      AnimStateController component = this.beUnit.beObject.GetComponent<AnimStateController>();
      if ((bool) (Object) component)
        component.Resume();
      animatorMonitor.TimeScale = 1f;
    }
  }

  public override void Clear()
  {
    base.Clear();
    this.beUnit = (BeUnit) null;
  }
}
