// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Despawning.DespawnOnCollision
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UltimateSpawner.Despawning;

public class DespawnOnCollision : Despawner
{
  public bool is2DDespawner;
  public LayerMask collisionLayer = (LayerMask) 0;
  [TagCollection]
  public string[] collisionTags;
  public DespawnTarget despawnTarget;

  public void Reset() => this.is2DDespawner = UltimateSpawner.IsEditorIn2DMode();

  public void OnCollisionEnter(Collision collision)
  {
    if (this.is2DDespawner)
      return;
    this.OnCollisionEvent(collision.gameObject);
  }

  public void OnCollisionEnter2D(Collision2D collision)
  {
    if (!this.is2DDespawner)
      return;
    this.OnCollisionEvent(collision.gameObject);
  }

  public void OnCollisionEvent(GameObject other)
  {
    if (!this.ShouldAllowDespawn || other.layer != (int) this.collisionLayer || !UltimateSpawner.IsTagged(other, this.collisionTags))
      return;
    this.MarkDespawnConditionAsMet();
    if (this.despawnTarget == DespawnTarget.ThisObject)
    {
      this.Despawn();
    }
    else
    {
      if (this.despawnTarget != DespawnTarget.OtherObject)
        return;
      UltimateSpawner.Despawn((Object) other);
    }
  }

  public override void CloneFrom(Despawner cloneFrom)
  {
    DespawnOnCollision despawnOnCollision = cloneFrom as DespawnOnCollision;
    if (!((Object) despawnOnCollision != (Object) null))
      return;
    this.collisionLayer = despawnOnCollision.collisionLayer;
    if (despawnOnCollision.collisionTags != null)
      this.collisionTags = (string[]) despawnOnCollision.collisionTags.Clone();
    this.despawnTarget = despawnOnCollision.despawnTarget;
  }
}
