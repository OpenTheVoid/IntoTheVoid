// Decompiled with JetBrains decompiler
// Type: StepActionBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Quest;
using TPSData;
using UnityEngine.Playables;

#nullable disable
public class StepActionBehaviour : PlayableBehaviour
{
  public ActionTag Tag;
  public int Val1;
  public int Val2;
  public int Val3;
  public int Val4;
  public int Val5;
  public int Val6;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    ActionConfig actionConfig;
    if (this.Tag == ActionTag.Null || !QuestEventTool.ACITIONMAPPING.TryGetValue(this.Tag, out actionConfig))
      return;
    ValuePars pars = new ValuePars(this.Val1, this.Val2, this.Val3, this.Val4, this.Val5, this.Val6);
    actionConfig.Execute(pars);
  }
}
