// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.InitialCheckListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public abstract class InitialCheckListener : DefaultListener
{
  public override void RegisterEvent()
  {
    base.RegisterEvent();
    (int, int, int, int, int) pars;
    if (!this.CheckInitialCondition(out pars))
      return;
    this.ActionEvent(pars.Item1, pars.Item2, pars.Item3, pars.Item4, pars.Item5);
  }

  protected abstract bool CheckInitialCondition(out (int, int, int, int, int) pars);
}
