// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestCheatDetailEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

internal static class QuestCheatDetailEX
{
  public static StepBaseShtInfo QuestInfo = new StepBaseShtInfo();
  public static StepBaseShtInfo StepInfo = new StepBaseShtInfo();

  public static void SetBaseShtInfo(QuestSht data, QuestData _data, bool bShowFinish)
  {
    QuestCheatDetailEX.QuestInfo.ID = data.ID;
    QuestCheatDetailEX.QuestInfo.Name = data.Name;
    QuestCheatDetailEX.QuestInfo.ShowName = data.ShowName;
    QuestCheatDetailEX.QuestInfo.Describe = data.Describe;
    QuestCheatDetailEX.QuestInfo.StartCondition = data.StartCondition;
    QuestCheatDetailEX.QuestInfo.FinishCondition = data.FinishCondition;
    QuestCheatDetailEX.QuestInfo.showFinish = bShowFinish;
  }

  public static void SetBaseShtInfo(StepSht data, StepData _data)
  {
    QuestCheatDetailEX.StepInfo.ID = data.ID;
    QuestCheatDetailEX.StepInfo.Name = data.Name;
    QuestCheatDetailEX.StepInfo.ShowName = data.ShowName;
    QuestCheatDetailEX.StepInfo.Describe = data.Describe;
    QuestCheatDetailEX.StepInfo.StartCondition = data.StartCondition;
    QuestCheatDetailEX.StepInfo.FinishCondition = data.FinishCondition;
    QuestCheatDetailEX.StepInfo.showFinish = _data.GetState() == RewardStateType.Unfinished;
  }
}
