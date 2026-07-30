// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.RapidWeaponKillListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Quest;

public class RapidWeaponKillListener : DefaultListener
{
  private Dictionary<int, (float lastKillTime, int pendingKills)> weaponStats = new Dictionary<int, (float, int)>();

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    if (!this.weaponStats.ContainsKey(val1))
      this.weaponStats[val1] = (-1f, 0);
    float time = Time.time;
    (float lastKillTime, int pendingKills) weaponStat = this.weaponStats[val1];
    if ((double) weaponStat.lastKillTime < 0.0 || (double) time - (double) weaponStat.lastKillTime > 2.0)
      weaponStat.pendingKills = 0;
    ++weaponStat.pendingKills;
    weaponStat.lastKillTime = time;
    this.weaponStats[val1] = weaponStat;
    if (weaponStat.pendingKills < 2)
      return;
    foreach (int key in this.weaponStats.Keys.ToArray<int>())
      this.weaponStats[key] = (time, 1);
    this._listenerEvent?.Invoke();
  }

  public override void Clear()
  {
    this.weaponStats.Clear();
    base.Clear();
  }
}
