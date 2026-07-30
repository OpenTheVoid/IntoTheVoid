// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.DestroyAnyInteraction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime.Quest;

public class DestroyAnyInteraction : StepListenerBase
{
  public override void RegisterEvent()
  {
    string monitorName = this._data.MonitorName;
    DestroyAnyInteraction destroyAnyInteraction = this;
    // ISSUE: virtual method pointer
    Action<int, int, int, int, int> action = new Action<int, int, int, int, int>(destroyAnyInteraction.ActionEvent);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>(monitorName, action);
  }

  public override void UnRegisterEvent()
  {
    string monitorName = this._data.MonitorName;
    DestroyAnyInteraction destroyAnyInteraction = this;
    // ISSUE: virtual method pointer
    Action<int, int, int, int, int> action = new Action<int, int, int, int, int>(destroyAnyInteraction.ActionEvent);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>(monitorName, action);
  }

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5)
  {
    return this._data.Val1 != 0 && this._data.Val1 == val1 || this._data.Val2 != 0 && this._data.Val2 == val1 || this._data.Val3 != 0 && this._data.Val3 == val1 || this._data.Val4 != 0 && this._data.Val4 == val1 || this._data.Val5 != 0 && this._data.Val5 == val1;
  }

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    this._listenerEvent?.Invoke();
  }
}
