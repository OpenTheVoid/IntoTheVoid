// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.RapidKillListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Quest;

public class RapidKillListener : DefaultListener
{
  private float _lastKillTime = -1f;
  private int _pendingKills;

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    float time = Time.time;
    if ((double) this._lastKillTime < 0.0 || (double) time - (double) this._lastKillTime > 2.0)
      this._pendingKills = 0;
    ++this._pendingKills;
    this._lastKillTime = time;
    if (this._pendingKills < 2)
      return;
    this._pendingKills = 1;
    this._listenerEvent?.Invoke();
  }

  public override void Clear()
  {
    this._lastKillTime = -1f;
    this._pendingKills = 0;
    base.Clear();
  }
}
