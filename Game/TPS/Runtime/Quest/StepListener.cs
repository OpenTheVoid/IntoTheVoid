// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class StepListener : IReference
{
  private StepMonitorSht _data;
  private StepTimerEvent _stepTimerEvent;
  private IStepListenerInterface _stepListenerInterface;

  public int ExcelID { get; private set; }

  public void Init(int excelID, IStepInfo stepInfo, StepAction listenerEvent)
  {
    this.ExcelID = excelID;
    this._data = Singleton<ExcelDataLoader>.GetInstance().Get<StepMonitorSht>(excelID);
    if (this._data == null)
      LogManager.LogError($"StepMonitorSht没有找到ID:{excelID}");
    this._stepListenerInterface = StepListenerEX.CreateListener(stepInfo, this._data, listenerEvent);
    this.RegisterEvent();
  }

  public void Clear()
  {
    this.ExcelID = 0;
    this.UnregisterEvent();
    IStepListenerInterface listenerInterface = this._stepListenerInterface;
    this._stepListenerInterface = (IStepListenerInterface) null;
    Timing.CallDelayed(0.2f, new Action((listenerInterface).Release));
  }

  public void EndStep() => Timing.CallDelayed(0.0f, new Action(this.UnregisterEvent));

  private void RegisterEvent() => this._stepListenerInterface?.RegisterEvent();

  private void UnregisterEvent() => this._stepListenerInterface?.UnRegisterEvent();

  private void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    this._stepListenerInterface?.ActionEvent(val1, val2, val3, val4, val5);
  }
}
