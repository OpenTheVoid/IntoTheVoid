// Decompiled with JetBrains decompiler
// Type: UpgradeData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class UpgradeData : MonoBehaviour
{
  [Tooltip("Place your object upgrades in this list, with 0 being the first upgrade")]
  [SerializeField]
  private List<GameObject> upgradePrefabs;
  [SerializeField]
  private List<int> upgradeTimes;
  [Min(1f)]
  [SerializeField]
  private int currentUpgradeLevel = 1;

  public List<GameObject> UpgradePrefabs
  {
    get => this.upgradePrefabs;
    set => this.upgradePrefabs = value;
  }

  public List<int> UpgradeTimes
  {
    get => this.upgradeTimes;
    set => this.upgradeTimes = value;
  }

  public int CurrentUpgradeLevel
  {
    get => this.currentUpgradeLevel;
    set => this.currentUpgradeLevel = value;
  }
}
