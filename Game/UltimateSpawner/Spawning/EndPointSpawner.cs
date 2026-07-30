// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Spawning.EndPointSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.Spawning;

public abstract class EndPointSpawner : Spawner
{
  internal static readonly Color availableColor = new Color(0.0f, 1f, 0.0f, 0.2f);
  internal static readonly Color unavailableColor = new Color(1f, 0.0f, 0.0f, 0.2f);
  internal static readonly Color highlightColor = new Color(0.0f, 1f, 0.6f, 0.4f);
  internal static readonly Color selectedColor = new Color(1f, 0.4f, 0.0f);
  protected const int sharedBufferSize = 256 /*0x0100*/;
  protected static Collider[] sharedColliderBuffer = new Collider[256 /*0x0100*/];
  protected static Collider2D[] sharedCollider2DBuffer = new Collider2D[256 /*0x0100*/];
  [SerializeField]
  [Tooltip("Is the spawner setup in 2D mode. When enabled, the spawner will use the appropriate 2D physics equivilent to perform necessary checks such as occupied checks")]
  protected bool is2DSpawner;

  public virtual bool Is2DSpawner
  {
    get => this.is2DSpawner;
    set => this.is2DSpawner = value;
  }

  public override IEnumerator<Spawner> GetEnumerator()
  {
    yield break;
  }
}
