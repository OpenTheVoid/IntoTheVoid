// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestFinishCheatItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestFinishCheatItem : QuestCheatItem
{
  public void Init(int questID)
  {
    this.StepView.CustomActive(false);
    this._shtData = Singleton<ExcelDataLoader>.GetInstance().Get<QuestSht>(questID);
    this.QuestName.text = $"ID:{this._shtData.ID} - {this._shtData.ShowName}";
  }

  protected override void RefreshUI() => this.StepView.CustomActive(false);
}
