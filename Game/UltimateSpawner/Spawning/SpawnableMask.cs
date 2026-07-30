// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnableMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[Serializable]
public sealed class SpawnableMask
{
  private SpawnableItems items;
  private SpawnableMask parent;
  [SerializeField]
  private bool noMask = true;
  [SerializeField]
  private List<int> maskedItems = new List<int>();

  public SpawnableItems SpawnableItems
  {
    get => this.items;
    set
    {
      this.items = value;
      if (!((UnityEngine.Object) value == (UnityEngine.Object) null))
        return;
      this.ClearMask();
    }
  }

  public SpawnableMask Parent
  {
    get => this.parent;
    set => this.parent = value;
  }

  public bool NoMask
  {
    get => this.noMask;
    set => this.noMask = value;
  }

  public void MaskItem(int spawnableID)
  {
    if (this.maskedItems.Contains(spawnableID))
      return;
    this.maskedItems.Add(spawnableID);
  }

  public void UnmaskItem(int spawnableID)
  {
    if (!this.maskedItems.Contains(spawnableID))
      return;
    this.maskedItems.Remove(spawnableID);
  }

  public void ClearMask()
  {
    this.noMask = true;
    this.maskedItems.Clear();
  }

  public bool IsMasked(int spawnableID) => this.maskedItems.Contains(spawnableID);

  public SpawnableMask Combine(SpawnableMask other)
  {
    SpawnableMask spawnableMask = new SpawnableMask();
    foreach (int maskedItem in this.maskedItems)
      spawnableMask.MaskItem(maskedItem);
    foreach (int maskedItem in other.maskedItems)
      spawnableMask.MaskItem(maskedItem);
    return spawnableMask;
  }
}
