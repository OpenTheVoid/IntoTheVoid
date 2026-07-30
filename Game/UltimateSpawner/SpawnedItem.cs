// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.SpawnedItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace UltimateSpawner;

public struct SpawnedItem
{
  public Transform spawnedTransform;
  public Spawner spawnedOwner;

  public bool IsAlive()
  {
    if ((Object) this.spawnedTransform == (Object) null)
      return false;
    SpawnableIdentity component = this.spawnedTransform.GetComponent<SpawnableIdentity>();
    return !((Object) component == (Object) null) && !component.IsDestroyed;
  }
}
