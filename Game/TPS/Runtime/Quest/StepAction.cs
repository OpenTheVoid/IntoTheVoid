// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class StepAction : IReference
{
  private InvokeAction _stepEvent;

  public int ExcelID { get; private set; }

  public StepActionSht _shtData { get; private set; }

  public void Init(int excelID, InvokeAction stepEvent)
  {
    this.ExcelID = excelID;
    this._shtData = Singleton<ExcelDataLoader>.GetInstance().Get<StepActionSht>(excelID);
    if (this._shtData == null)
      LogManager.LogError($"StepActionSht没有找到ID:{excelID}");
    this._stepEvent = stepEvent;
  }

  public void Clear()
  {
    this.ExcelID = 0;
    this._shtData = (StepActionSht) null;
    this._stepEvent = (InvokeAction) null;
  }

  public void Invoke()
  {
    if (this._shtData == null)
    {
      LogManager.LogError($"@策划 StepActionSht找不到id: {this.ExcelID}");
    }
    else
    {
      ValuePars valuePars = new ValuePars(this._shtData.Val1, this._shtData.Val2, this._shtData.Val3, this._shtData.Val4, this._shtData.Val5, this._shtData.Val6);
      InvokeAction stepEvent = this._stepEvent;
      if (stepEvent == null)
        return;
      stepEvent(new InvokeActionParams(this._shtData.ActionTag, this._shtData.QuestTagID, this.ExcelID, valuePars));
    }
  }

  public void Invoke(
    int val1,
    int val2,
    int val3,
    int val4,
    int val5,
    int val6,
    int val7,
    int val8,
    int val9,
    int val10)
  {
    if (this._shtData == null)
      LogManager.LogError($"@策划 StepActionSht找不到id: {this.ExcelID}");
    else if (this._shtData.ActionTag == ActionTag.AddScore)
    {
      ValuePars valuePars = new ValuePars(this._shtData.Val1 * val1 + this._shtData.Val2 * val2 + this._shtData.Val3 * val3 + this._shtData.Val4 * val4 + this._shtData.Val5 * val5);
      InvokeAction stepEvent = this._stepEvent;
      if (stepEvent == null)
        return;
      stepEvent(new InvokeActionParams(this._shtData.ActionTag, this._shtData.QuestTagID, this.ExcelID, valuePars));
    }
    else if (this._shtData.ActionTag == ActionTag.Add || this._shtData.ActionTag == ActionTag.AddSynchronizeTag)
    {
      ValuePars valuePars = new ValuePars(val1);
      InvokeAction stepEvent = this._stepEvent;
      if (stepEvent == null)
        return;
      stepEvent(new InvokeActionParams(this._shtData.ActionTag, this._shtData.QuestTagID, this.ExcelID, valuePars));
    }
    else
    {
      ValuePars valuePars = new ValuePars(this._shtData.Val1, this._shtData.Val2, this._shtData.Val3, this._shtData.Val4, this._shtData.Val5, this._shtData.Val6);
      InvokeAction stepEvent = this._stepEvent;
      if (stepEvent == null)
        return;
      stepEvent(new InvokeActionParams(this._shtData.ActionTag, this._shtData.QuestTagID, this.ExcelID, valuePars));
    }
  }

  public void Invoke(string MonitorName, int value)
  {
    if (this._shtData == null)
    {
      LogManager.LogError($"@策划 StepActionSht找不到id: {this.ExcelID}");
    }
    else
    {
      switch (MonitorName)
      {
        case "CaptureCompletePercentage":
        case "QuestBuffTierChange":
        case "QuestBuffLayerChange":
          ValuePars valuePars1 = new ValuePars(value);
          InvokeAction stepEvent1 = this._stepEvent;
          if (stepEvent1 == null)
            break;
          stepEvent1(new InvokeActionParams(ActionTag.Update, this._shtData.QuestTagID, this.ExcelID, valuePars1));
          break;
        case "TagThresholdAnalyzer":
          ValuePars valuePars2 = new ValuePars(this._shtData.Val1, value);
          InvokeAction stepEvent2 = this._stepEvent;
          if (stepEvent2 == null)
            break;
          stepEvent2(new InvokeActionParams(this._shtData.ActionTag, this._shtData.QuestTagID, this.ExcelID, valuePars2));
          break;
      }
    }
  }
}
