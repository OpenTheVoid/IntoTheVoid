// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.IQuestInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;

#nullable disable
namespace TPS.RunTime.Quest;

public interface IQuestInfo
{
  int ExcelID { get; }

  InvokeActionHandle questActionHandle { get; }

  QuestType GetQuestType();

  void SendSetQuestStepsRequest(int StepID, RewardStateType type);

  int GetTag(string questTag);

  void SetStepFinish(StepData stepData);
}
