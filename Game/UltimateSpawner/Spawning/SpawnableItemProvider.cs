// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.SpawnableItemProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

[Serializable]
public abstract class SpawnableItemProvider : ScriptableObject
{
  public int _points;

  public abstract bool IsAssigned { get; }

  public abstract string ItemName { get; }

  public virtual string ItemTag => (string) null;

  public bool HasEnoughPoints(int points) => this._points <= points;

  public abstract UnityEngine.Object CreateSpawnableInstance(
    SpawnLocation spawnLocation,
    SpawnRotationApplyMode applyRotation);

  public abstract void DestroySpawnableInstance(UnityEngine.Object spawnableInstance);
}
