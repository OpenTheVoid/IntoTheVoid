// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.ActionConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public readonly struct ActionConfig
{
  public readonly QuestActionDelegate Handler;
  public readonly ActionExecuteType ExecuteType;

  public ActionConfig(QuestActionDelegate handler, ActionExecuteType type)
  {
    this.Handler = handler;
    this.ExecuteType = type;
  }

  public ActionConfig(QuestActionDelegate handler)
  {
    this.Handler = handler;
    this.ExecuteType = ActionExecuteType.Immediate;
  }

  public QuestActionResult Execute(ValuePars pars) => this.Handler(pars);
}
