// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.DestructibleMod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime.Quest;

public class DestructibleMod : StepListenerBase
{
  public override void RegisterEvent()
  {
    string monitorName = this._data.MonitorName;
    DestructibleMod destructibleMod = this;
    // ISSUE: virtual method pointer
    Action<int, int, int, int, int> action = new Action<int, int, int, int, int>(destructibleMod.ActionEvent);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>(monitorName, action);
  }

  public override void UnRegisterEvent()
  {
    string monitorName = this._data.MonitorName;
    DestructibleMod destructibleMod = this;
    // ISSUE: virtual method pointer
    Action<int, int, int, int, int> action = new Action<int, int, int, int, int>(destructibleMod.ActionEvent);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>(monitorName, action);
  }

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5) => true;

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    val1 = val1 == 0 ? 1 : val1;
    this._listenerEvent?.Invoke(val1, 0, 0, 0, 0, 0, 0, 0, 0, 0);
  }
}
