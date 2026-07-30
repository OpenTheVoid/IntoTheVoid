// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.QuestTimerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public class QuestTimerData
{
  public int _monitorID;

  public int _questTimerValue { get; private set; }

  public void SetQuestTimerValue(int monitorID, int value)
  {
    if (monitorID == 0 || this._monitorID != monitorID)
      return;
    this._questTimerValue = value;
  }

  public void SetMonitorID(int id) => this._monitorID = id;

  public int GetQuestTimerValue() => this._questTimerValue;

  public void Dispose()
  {
    this._questTimerValue = 0;
    this._monitorID = 0;
  }
}
