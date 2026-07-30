// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.IStepInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;

#nullable disable
namespace TPS.RunTime.Quest;

public interface IStepInfo
{
  int ExcelID { get; }

  IQuestInfo QuestInfo { get; }

  BattleQuestStepData StateData { get; }
}
