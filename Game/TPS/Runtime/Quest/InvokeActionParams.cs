// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.InvokeActionParams
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public struct InvokeActionParams
{
  public readonly ActionTag tag;
  public readonly int questTagID;
  public readonly int actionID;
  public readonly ValuePars valuePars;
  public int questID;
  public int stepID;
  public ActionConfig actionConfig;

  public InvokeActionParams(ActionTag tag, int questTagID, int actionID, ValuePars valuePars)
    : this()
  {
    this.tag = tag;
    this.questTagID = questTagID;
    this.actionID = actionID;
    this.valuePars = valuePars;
  }
}
