// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StepListenerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public abstract class StepListenerBase : IStepListenerInterface, IReference
{
  protected IStepInfo _stepInfo;

  protected StepMonitorSht _data { get; private set; }

  protected StepAction _listenerEvent { get; private set; }

  protected int _stepID => this._stepInfo.ExcelID;

  public void Init(IStepInfo stepInfo, StepMonitorSht data, StepAction listenerEvent)
  {
    this._stepInfo = stepInfo;
    this._data = data;
    this._listenerEvent = listenerEvent;
  }

  public abstract void RegisterEvent();

  public abstract void UnRegisterEvent();

  public abstract bool CheckParams(int val1, int val2, int val3, int val4, int val5);

  public abstract void ActionEvent(int val1, int val2, int val3, int val4, int val5);

  public virtual void Clear() => this._listenerEvent = (StepAction) null;
}
