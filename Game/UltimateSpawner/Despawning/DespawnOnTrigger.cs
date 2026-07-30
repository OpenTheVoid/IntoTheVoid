// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Despawning.DespawnOnTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UltimateSpawner.Despawning;

public class DespawnOnTrigger : Despawner
{
  public bool is2DSpawner;
  public LayerMask triggerLayer = (LayerMask) 0;
  [TagCollection]
  public string[] triggerTags;
  public DespawnTarget despawnTarget;

  public void OnTriggerEnter(Collider other)
  {
    if (this.is2DSpawner)
      return;
    this.OnTriggerEvent(other.gameObject);
  }

  public void OnTriggerEnter2D(Collider2D other)
  {
    if (!this.is2DSpawner)
      return;
    this.OnTriggerEvent(other.gameObject);
  }

  public void OnTriggerEvent(GameObject other)
  {
    if (!this.ShouldAllowDespawn || other.layer != (int) this.triggerLayer || !UltimateSpawner.IsTagged(other, this.triggerTags))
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
    DespawnOnTrigger despawnOnTrigger = cloneFrom as DespawnOnTrigger;
    if (!((Object) despawnOnTrigger != (Object) null))
      return;
    this.triggerLayer = despawnOnTrigger.triggerLayer;
    if (despawnOnTrigger.triggerTags != null)
      this.triggerTags = (string[]) despawnOnTrigger.triggerTags.Clone();
    this.despawnTarget = despawnOnTrigger.despawnTarget;
  }
}
