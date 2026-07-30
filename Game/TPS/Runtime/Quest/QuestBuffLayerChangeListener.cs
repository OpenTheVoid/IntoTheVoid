// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.QuestBuffLayerChangeListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public class QuestBuffLayerChangeListener : DefaultListener
{
  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    this._listenerEvent?.Invoke(this._data.MonitorName, val2);
  }
}
